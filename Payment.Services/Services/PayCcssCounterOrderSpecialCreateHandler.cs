/*
* ==============================================================================
*
* FileName: PayCcssCounterOrderSpecialCreateHandler.cs
* Created: 2026/11/30 13:44:14
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen;
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Request;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen.Service;
using Payment.Services.Dtos;
using Payment.Services.Enum;
using Payment.Services.Interfaces;
using Payment.Services.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Payment.Services.Entitys;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Newtonsoft.Json;
using Dm.filter;
using Payment.LakalaOpen.Enums;

namespace Payment.Services.Services
{
    public class PayCcssCounterOrderSpecialCreateHandler : IPayChannelHandler
    {
        private readonly ILogger<PayCcssCounterOrderSpecialCreateHandler> _logger;

        /// <summary>
        /// 拉卡拉接口
        /// </summary>
        private readonly ILakalaApiService _lakalaApiService;
        /// <summary>
        /// 拉卡拉配置
        /// </summary>
        private readonly LakalaOption _lakalaOption;

        public PayCcssCounterOrderSpecialCreateHandler(ILogger<PayCcssCounterOrderSpecialCreateHandler> logger, ILakalaApiService lakalaApiService, LakalaOption lakalaOption)
        {
            _logger = logger;
            _lakalaApiService = lakalaApiService;
            _lakalaOption = lakalaOption;
        }

        public PayChannel Channel => PayChannel.拉卡拉收银台;

        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="parm"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<PayResult> Pay(PayBaseDto dto, PayPayment record)
        {
            if (dto is not PayCcssCounterOrderSpecialCreateDto)
                return new PayResult(false, $"支付参数类型错误");

            var parm = (PayCcssCounterOrderSpecialCreateDto)dto;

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

            CcssCounterOrderSpecialCreateRequest request = CcssCounterOrderSpecialCreateRequest.Create();

            request.Data.OutOrderNo = record.PayNo;
            request.Data.TotalAmount = (long)Math.Round(parm.Amount * 100, 0);
            request.Data.OrderEfficientTime = record.ExpireTime.Value;
            request.Data.OrderInfo = parm.OrderTitle;
            request.Data.NotifyUrl = GetPayNotifyUrl(optionItem.MerchantNo);
            request.Data.SupportCancel = 1;
            request.Data.SupportRefund = 1;
            request.Data.CallbackUrl = parm.CallbackUrl;

            if (!string.IsNullOrWhiteSpace(request.Data.CallbackUrl))
            {
                if (request.Data.CallbackUrl.Contains("?")) request.Data.CallbackUrl = request.Data.CallbackUrl + "&id=" + record.Id;
                else request.Data.CallbackUrl = request.Data.CallbackUrl + "?id=" + record.Id;
            }

            request.Data.SupportRepeatPay = 1;
            request.Data.RepeatPayAutoRefund = 1;
            request.Data.RepeatPayNotify = 0;


            CcssCounterOrderSpecialCreateResponse response;
            try
            {
                response = await _lakalaApiService.Request<CcssCounterOrderSpecialCreate, CcssCounterOrderSpecialCreateResponse>(request, optionItem);
            }
            catch (LakalaException ex)
            {
                return new PayResult(false, $"发起支付失败[{ex.Message}");
            }

            //参数完善
            record.NotifyUrl = request.Data.NotifyUrl;
            record.MerchantNo = optionItem.MerchantNo;
            record.TermNo = optionItem.TermNo;
            record.PayOrderNo = response.PayOrderNo;
            record.ExpireTime = response.OrderEfficientTime;
            record.ReqParamsJson = JsonConvert.SerializeObject(request.Data);
            record.RespParamsJson = JsonConvert.SerializeObject(response);

            return new PayResult(true, null)
            {
                Data = response.CounterUrl,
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

            var response = JsonConvert.DeserializeObject<CcssCounterOrderSpecialCreateResponse>(record.RespParamsJson);

            return new PayResult(true, null)
            {
                Data = response.CounterUrl,
            };
        }

        /// <summary>
        /// 支付关闭
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<PayCloseResult> Close(PayPayment record, string ip)
        {
            if (record.Channel != (int)this.Channel)
                return new PayCloseResult(false, $"支付渠道错误");

            var request = CcssCounterOrderCloseRequest.Create();
            request.Data.OutOrderNo = record.PayNo;
            request.Data.PayOrderNo = record.PayOrderNo;

            try
            {
                var result = await _lakalaApiService.Request<CcssCounterOrderClose, CcssCounterOrderCloseResponse>(request,
                    record.MerchantNo);

                return new PayCloseResult(true, null)
                {
                    PaymentStatus = ConvertStatus(result.OrderStatus),
                    TradeStatus = result.OrderStatus.ToString(),
                    TradeStatusDesc = ConvertStatusDesc(result.OrderStatus),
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

            var request = CcssCounterOrderQueryRequest.Create();
            request.Data.OutOrderNo = record.PayNo;
            request.Data.PayOrderNo = record.PayOrderNo;

            CcssCounterOrderQueryResponse response;
            try
            {
                response = await _lakalaApiService.Request<CcssCounterOrderQuery, CcssCounterOrderQueryResponse>(request, record.MerchantNo);
            }
            catch (LakalaException ex)
            {
                return new PayQueryResult(false, ex.Message);
            }

            var tradeInfo = response.OrderTradeInfoList?.FirstOrDefault(m => m.TradeType == "PAY");

            return new PayQueryResult(true, null)
            {
                OutTradeNo = response.OutOrderNo,
                TradeNo = tradeInfo?.TradeNo,
                LogNo = tradeInfo?.LogNo,
                TradeStatus = response.OrderStatus.ToString(),
                TradeStatusDesc = ConvertStatusDesc(response.OrderStatus),
                PaymentStatus = ConvertStatus(response.OrderStatus),
                AccountType = tradeInfo?.PayMode,
                AccountTypeName = ConvertAccountTypeName(tradeInfo?.PayMode),
                TotalAmount = tradeInfo?.TradeAmount ?? Convert.ToInt64(record.Amount * 100),
                TradeTime = tradeInfo?.TradeTime,
            };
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
                var result = await _lakalaApiService.NotifyCcssCounterOrder(dto.HttpRequest, dto.MerchantNo);
                return new PayNotifyResult(true, null)
                {
                    PayProcessDto = new PayProcessDto
                    {
                        OutTradeNo = result.OutOrderNo,
                        TradeNo = result.OrderTradeInfo.TradeNo,
                        LogNo = result.OrderTradeInfo.LogNo,
                        TradeStatus = result.OrderStatus.ToString(),
                        TradeStatusDesc = ConvertStatusDesc(result.OrderStatus),
                        PaymentStatus = ConvertStatus(result.OrderStatus),
                        AccountType = result.OrderTradeInfo.PayMode,
                        AccountTypeName = ConvertAccountTypeName(result.OrderTradeInfo.PayMode),
                        TotalAmount = result.TotalAmount,
                        TradeTime = result.OrderTradeInfo.TradeTime,
                    }
                };
            }
            catch (LakalaException ex)
            {
                return new PayNotifyResult(false, ex.Message) { };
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
                        TradeTime = result.TradeTime
                    }
                };
            }
            catch (LakalaException ex)
            {
                return new PayNotifyResult(false, ex.Message) { };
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


        /// <summary>
        /// 支付渠道交易状态转换为支付状态
        /// 0:待支付 1:支付中 2:支付成功 3:支付失败 4:已过期 5:已取消 6：部分退款或者全部退款
        /// 0:待支付 1:支付中 2:支付成功 3:支付失败 4:已过期 5:已取消 6:部分退款或者全部退款 7:订单已关闭枚举
        /// </summary>
        /// <param name="tradeStatus">渠道交易状态</param>
        /// <returns>为空表示未知状态，不更新支付状态</returns>
        private static PaymentStatus? ConvertStatus(int? orderStatus)
        {
            switch (orderStatus)
            {
                case 2:
                    return PaymentStatus.已支付;
                case 4:
                case 3:
                    return PaymentStatus.支付失败;
                case 5:
                case 7:
                    return PaymentStatus.已关闭;
                case 6:
                    return PaymentStatus.部分退款;
                case 1:
                    return PaymentStatus.支付中;
                case 0:
                    return PaymentStatus.待支付;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 支付渠道交易状态转换为支付状态
        /// 0:待支付 1:支付中 2:支付成功 3:支付失败 4:已过期 5:已取消 6：部分退款或者全部退款
        /// </summary>
        /// <param name="tradeStatus">渠道交易状态</param>
        /// <returns>为空表示未知状态，不更新支付状态</returns>
        private static string ConvertStatusDesc(int? orderStatus)
        {
            switch (orderStatus)
            {
                case 2:
                    return "支付成功";
                case 4:
                    return "已过期";
                case 3:
                    return "支付失败";
                case 5:
                    return "已取消";
                case 7:
                    return "订单已关闭";
                case 6:
                    return "部分退款或者全部退款";
                case 1:
                    return "支付中";
                case 0:
                    return "待支付";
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
    }
}
