/*
* ==============================================================================
*
* FileName: PayLabsTtransPreorderHandler.cs
* Created: 2026/11/30 14:48:14
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Microsoft.Extensions.Logging;
using Payment.LakalaOpen;
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Request;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen.Service;
using Payment.Services.Dtos;
using Payment.Services.Entitys;
using Payment.Services.Enum;
using Payment.Services.Interfaces;
using Payment.Services.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using System.Reflection;
using Newtonsoft.Json;
using Azure;

namespace Payment.Services.Services
{
    /// <summary>
    /// 拉卡拉聚合正扫
    /// </summary>
    public class PayLabsTtransPreorderHandler : IPayChannelHandler
    {
        private readonly ILogger<PayLabsTtransPreorderHandler> _logger;

        /// <summary>
        /// 拉卡拉接口
        /// </summary>
        private readonly ILakalaApiService _lakalaApiService;

        /// <summary>
        /// 拉卡拉配置
        /// </summary>
        private readonly LakalaOption _lakalaOption;

        public PayLabsTtransPreorderHandler(ILogger<PayLabsTtransPreorderHandler> logger, ILakalaApiService lakalaApiService, LakalaOption lakalaOption)
        {
            _logger = logger;
            _lakalaApiService = lakalaApiService;
            _lakalaOption = lakalaOption;
        }

        public PayChannel Channel => PayChannel.拉卡拉聚合正扫;

        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="parm"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<PayResult> Pay(PayBaseDto dto, PayPayment record)
        {
            if (dto is not PayLabsTtransPreorderDto)
                return new PayResult(false, $"支付参数类型错误");

            var parm = (PayLabsTtransPreorderDto)dto;

            //商户号必须在支付渠道配置中注册
            LakalaOptionItem optionItem;
            try
            {
                optionItem = _lakalaOption.GetItem(parm.MerchantNo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"拉卡拉支付商户号[{parm.MerchantNo}]未配置");

                return new PayResult(false, $"支付商户号[{parm.MerchantNo}]未配置");
            }

            LabsTtransPreorderRequest request = LabsTtransPreorderRequest.Create();
            request.Data.OutTradeNo = record.PayNo;
            request.Data.AccountType = parm.AccountType;
            request.Data.TransType = parm.TransType;
            request.Data.TotalAmount = Convert.ToInt64(parm.Amount * 100);
            request.Data.LocationInfo = new LocationInfo()
            {
                RequestIp = parm.Ip,
            };
            request.Data.Subject = parm.OrderTitle;
            request.Data.AccBusiFields = new AccBusiFields()
            {
                TimeoutExpress = Convert.ToInt32((record.ExpireTime.Value - DateTime.Now).TotalMinutes),
                UserId = parm.Openid,
                SubAppid = parm.Appid,
            };
            request.Data.NotifyUrl = GetPayNotifyUrl(optionItem.MerchantNo);

            LabsTtransPreorderResponse response;
            try
            {
                response = await _lakalaApiService.Request<LabsTtransPreorder, LabsTtransPreorderResponse>(request, optionItem);
            }
            catch (LakalaException ex)
            {
                return new PayResult(false, $"发起支付失败[{ex.Message}");
            }


            //参数完善
            record.NotifyUrl = request.Data.NotifyUrl;
            record.MerchantNo = optionItem.MerchantNo;
            record.TermNo = optionItem.TermNo;
            record.TradeNo = response.TradeNo;
            record.LogNo = response.LogNo;
            record.ReqParamsJson = JsonConvert.SerializeObject(request.Data);
            record.RespParamsJson = JsonConvert.SerializeObject(response);

            return new PayResult(true, null)
            {
                Data = response.AccRespFields,
            };

        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public PayResult GetPayResult(PayPayment record)
        {
            if (record.Channel != (int)this.Channel)
                return new PayResult(false, $"支付渠道错误");

            var response = JsonConvert.DeserializeObject<LabsTtransPreorderResponse>(record.RespParamsJson);

            return new PayResult(true, null)
            {
                Data = response.AccRespFields,
            };
        }

        /// <summary>
        /// 关闭支付
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<PayCloseResult> Close(PayPayment record, string ip)
        {
            if (record.Channel != (int)this.Channel)
                return new PayCloseResult(false, $"支付渠道错误");

            var request = LabsRelationCloseRequest.Create();
            request.Data.OriginOutTradeNo = record.PayNo;
            request.Data.OriginTradeNo = record.TradeNo;
            request.Data.LocationInfo = new LocationInfo() { RequestIp = ip };

            try
            {
                var result = await _lakalaApiService.Request<LabsRelationClose, LabsRelationCloseResponse>(request,
                    record.MerchantNo);

                return new PayCloseResult(true, null)
                {
                    PaymentStatus = PaymentStatus.已关闭,
                    TradeStatus = "CLOSE",
                    TradeStatusDesc = "订单关闭",
                };
            }
            catch (LakalaException)
            {
                throw;
            }
        }

        /// <summary>
        /// 支付查询
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<PayQueryResult> PayQuery(PayPayment record)
        {
            if (record.Channel != (int)this.Channel)
                return new PayQueryResult(false, $"支付渠道错误");

            var request = LabsQueryRequest.Create();
            request.Data.OutTradeNo = record.PayNo;

            LabsQueryResponse response;
            try
            {
                response = await _lakalaApiService.Request<LabsQuery, LabsQueryResponse>(request, record.MerchantNo);

                return new PayQueryResult(true, null)
                {
                    OutTradeNo = response.OutTradeNo,
                    TradeNo = response.TradeNo,
                    LogNo = response.LogNo,
                    TradeStatus = response.TradeState,
                    TradeStatusDesc = ConvertStatusDesc(response.TradeState),
                    PaymentStatus = ConvertStatus(response.TradeState),
                    AccountType = response.AccountType,
                    AccountTypeName = ConvertAccountTypeName(response.AccountType),
                    TotalAmount = response.TotalAmount,
                    TradeTime = response.TradeTime,
                };

            }
            catch (LakalaException ex)
            {
                return new PayQueryResult(false, ex.Message);
            }
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<RefundResult> Refund(PayRefund refund)
        {
            if (refund.Channel != (int)this.Channel)
                return new RefundResult(false, $"支付渠道错误");

            //请求渠道退款
            var request = RfdRefundFrontRefundRequest.Create();
            request.Data.OutTradeNo = refund.RefundNo;
            request.Data.RefundAmount = (long)Math.Round(refund.Amount * 100, 0);
            request.Data.RefundReason = refund.Reason;
            request.Data.OriginOutTradeNo = refund.PayNo;
            request.Data.OriginTradeNo = refund.PayTradeNo;
            request.Data.OriginLogNo = refund.PayLogNo;
            request.Data.NotifyUrl = GetRefundNotifyUrl(refund.MerchantNo);
            request.Data.LocationInfo = new LocationInfo() { RequestIp = refund.ReqIp };

            RfdRefundFrontRefundResponse result = null;
            try
            {
                result = await _lakalaApiService.Request<RfdRefundFrontRefund, RfdRefundFrontRefundResponse>(request, refund.MerchantNo);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"退款请求渠道结果未知，退款流水号：{refund.RefundNo}，异常：{ex.Message}");

                return new RefundResult(false, $"退款请求渠道结果未知，退款流水号：{refund.RefundNo}，异常：{ex.Message}");
            }

            return new RefundResult(true, null)
            {
                RefundStatus = ConvertRefundStatus(result.TradeState),
                AccountType = result.AccountType,
                AccountTypeName = ConvertAccountTypeName(result.AccountType),
                RfTradeNo = result.TradeNo,
                RfLogNo = result.LogNo,
                TradeStatus = result.TradeState,
                TradeStatusDesc = ConvertRefundTradeStatusDesc(result.TradeState),
                NotifyUrl = request.Data.NotifyUrl,
            };
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<RefundQueryResult> RefundQuery(PayRefund refund)
        {
            if (refund.Channel != (int)this.Channel)
                return new RefundQueryResult(false, $"支付渠道错误");

            var request = RfdRefundFrontRefundQueryRequest.Create();
            request.Data.OutTradeNo = refund.RefundNo;
            request.Data.TradeNo = refund.RfTradeNo;

            var response = await _lakalaApiService
                .Request<RfdRefundFrontRefundQuery, RfdRefundFrontRefundQueryResponse>(request,
                    refund.MerchantNo);

            return new RefundQueryResult(true, null)
            {
                OutTradeNo = response.OutTradeNo,
                RefundStatus = ConvertRefundStatus(response.TradeState),
                AccountType = response.AccountType,
                AccountTypeName = ConvertAccountTypeName(response.AccountType),
                RfTradeNo = response.TradeNo,
                RfLogNo = response.LogNo,
                TradeStatus = response.TradeState,
                TradeStatusDesc = ConvertRefundTradeStatusDesc(response.TradeState),
                RefundAmount = response.RefundAmount ?? Convert.ToInt64(refund.Amount * 100),
                TradeTime = response.TradeTime,
                ChannelRetDesc = response.ChannelRetDesc,
            };
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayNotifyResult> PayNotify(PayNotifyDto dto)
        {
            try
            {
                var result = await _lakalaApiService.NotifyLabsTtrans(dto.HttpRequest, dto.MerchantNo);
                return new PayNotifyResult(true, null)
                {
                    PayProcessDto = new PayProcessDto
                    {
                        OutTradeNo = result.OutTradeNo,
                        TradeNo = result.TradeNo,
                        LogNo = result.LogNo,
                        TradeStatus = result.TradeStatus,
                        TradeStatusDesc = ConvertStatusDesc(result.TradeStatus),
                        PaymentStatus = ConvertStatus(result.TradeStatus),
                        AccountType = result.AccountType,
                        AccountTypeName = ConvertAccountTypeName(result.AccountType),
                        TotalAmount = result.TotalAmount,
                        TradeTime = result.TradeTime,
                    }
                };
            }
            catch (LakalaException ex)
            {
                return new PayNotifyResult(false, ex.Message);
            }
        }

        /// <summary>
        /// 退款通知
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayNotifyResult> RefundNotify(PayNotifyDto dto)
        {
            try
            {
                var result = await _lakalaApiService.NotifyRfdRefundFrontRefund(dto.HttpRequest, dto.MerchantNo);
                return new PayNotifyResult(true, null)
                {
                    RefundProcessDto = new RefundProcessDto
                    {
                        OutTradeNo = result.OutTradeNo,
                        RefundStatus = ConvertRefundStatus(result.TradeState),
                        AccountType = result.AccountType,
                        AccountTypeName = ConvertAccountTypeName(result.AccountType),
                        RfTradeNo = result.TradeNo,
                        RfLogNo = result.LogNo,
                        TradeStatus = result.TradeState,
                        TradeStatusDesc = ConvertRefundTradeStatusDesc(result.TradeState),
                        TradeTime = result.TradeTime,
                    }
                };
            }
            catch (LakalaException ex)
            {
                return new PayNotifyResult(false, ex.Message);
            }
        }

        /// <summary>
        /// 获取异步通知接口返回数据内容
        /// </summary>
        /// <param name="isOk"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public object GetNotifyResponse(bool isOk = true, string message = "执行成功")
        {
            return _lakalaApiService.GetNotifyResponse(isOk, message);
        }

        #region 私钥方法

        /// <summary>
        /// 支付渠道交易状态转换为支付状态
        /// </summary>
        /// <param name="tradeStatus">渠道交易状态</param>
        /// <returns>为空表示未知状态，不更新支付状态</returns>
        private static PaymentStatus? ConvertStatus(string tradeStatus)
        {
            switch (tradeStatus?.ToUpper())
            {
                case "SUCCESS":
                    return PaymentStatus.已支付;
                case "FAIL":
                case "REVOKED":
                    return PaymentStatus.支付失败;
                case "CLOSE":
                    return PaymentStatus.已关闭;
                case "PART_REFUND":
                    return PaymentStatus.部分退款;
                case "REFUND":
                    return PaymentStatus.已退款;
                case "DEAL":
                    return PaymentStatus.支付中;
                case "INIT":
                case "CREATE":
                    return PaymentStatus.待支付;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 支付渠道交易状态转换为支付状态
        /// (拉卡拉聚合正扫) 交易状态;INIT 初始化；CREATE 下单成功；SUCCESS 交易成功；FAIL 交易失败；
        /// DEAL 交易处理中；UNKNOWN 未知状态；CLOSE 订单关闭；PART_REFUND 部分退款；REFUND 全部退款；REVOKED 订单撤销
        /// </summary>
        /// <param name="tradeStatus">渠道交易状态</param>
        /// <returns>为空表示未知状态，不更新支付状态</returns>
        private static string ConvertStatusDesc(string tradeStatus)
        {
            switch (tradeStatus?.ToUpper())
            {
                case "SUCCESS":
                    return "交易成功";
                case "FAIL":
                    return "交易失败";
                case "REVOKED":
                    return "订单撤销";
                case "CLOSE":
                    return "订单关闭";
                case "PART_REFUND":
                    return "部分退款";
                case "REFUND":
                    return "全部退款";
                case "DEAL":
                    return "交易处理中";
                case "INIT":
                    return "初始化";
                case "CREATE":
                    return "下单成功";
                default:
                    return null;
            }
        }

        /// <summary>
        /// 支付渠道交易状态转换为支付状态
        /// </summary>
        /// <param name="tradeStatus">渠道交易状态</param>
        /// <returns>为空表示未知状态，不更新支付状态</returns>
        private static RefundStatus? ConvertRefundStatus(string tradeStatus)
        {
            switch (tradeStatus?.ToUpper())
            {
                case "INIT":
                case "DEAL":
                case "PROCESSING":
                case "TIMEOUT":
                    return RefundStatus.退款中;
                case "SUCCESS":
                    return RefundStatus.退款成功;
                case "FAIL":
                case "EXCEPTION":
                    return RefundStatus.退款失败;
                default:
                    return RefundStatus.退款中;
            }
        }

        /// <summary>
        /// 获取退款状态描述
        /// </summary>
        /// <param name="tradeStatus"></param>
        /// <returns></returns>
        private static string ConvertRefundTradeStatusDesc(string tradeStatus)
        {
            switch (tradeStatus?.ToUpper())
            {
                case "INIT":
                    return "初始化";
                case "DEAL":
                    return "交易处理中/未知";
                case "PROCESSING":
                    return "交易已受理";
                case "TIMEOUT":
                    return "超时未知";
                case "SUCCESS":
                    return "交易成功";
                case "FAIL":
                    return "交易失败";
                case "EXCEPTION":
                    return "异常（失败）";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// 支付钱包类型名称
        /// 钱包类型;WECHAT 微信；ALIPAY 支付宝；UQRCODEPAY 银联 
        /// </summary>
        /// <param name="tradeStatus"></param>
        /// <returns></returns>
        private static string ConvertAccountTypeName(string accountType)
        {
            switch (accountType?.ToUpper())
            {
                case "WECHAT":
                    return "微信";
                case "ALIPAY":
                    return "支付宝";
                case "UQRCODEPAY":
                    return "银联";
                default:
                    return string.Empty;
            }
        }

        #endregion

        #region 回调地址设置

        /// <summary>
        /// 获取支付回调地址
        private string GetPayNotifyUrl(string merchantNo)
        {
            return $"";
        }

        /// <summary>
        /// 获取退款回调地址
        private string GetRefundNotifyUrl(string merchantNo)
        {
            return $"";
        }

        #endregion
    }
}
