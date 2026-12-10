/*
* ==============================================================================
*
* FileName: PayService.cs
* Created: 2026/11/30 11:00:38
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Azure;
using Azure.Core;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Request;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen;
using Payment.Services.Dtos;
using Payment.Services.Entitys;
using Payment.Services.Enum;
using Payment.Services.Interfaces;
using Payment.Services.Views;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Formats.Asn1;
using DotNetCore.CAP;
using Payment.Services.Extensions;
using Payment.Services.Helper;
using Payment.Services.Cap;

namespace Payment.Services.Services
{
    /// <summary>
    /// 支付服务
    /// </summary>
    public class PayService : IPayService
    {
        private ISqlSugarClient _db;

        /// <summary>
        /// 业务处理器
        /// </summary>
        private readonly IEnumerable<IPayHandler> _handlers;
        /// <summary>
        /// 支付渠道处理器
        /// </summary>
        private readonly IEnumerable<IPayChannelHandler> _channels;

        private readonly ICapPublisher _publisher;

        public PayService(ISqlSugarClient db, IEnumerable<IPayHandler> handlers, IEnumerable<IPayChannelHandler> channels, ICapPublisher publisher)
        {
            _db = db;
            _handlers = handlers;
            _channels = channels;
            _publisher = publisher;
        }

        #region 支付

        /// <summary>
        /// 发起支付
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public async Task<PayResult> Pay(PayBaseDto dto, PayOptionDto option)
        {
            using var locker = await AsyncKeyedLocker.LockAsync($"Pay_{dto.BizId.ToString()}");

            var bizHandler = GetPayHandler(dto.BizType);
            if (bizHandler == null)
                return new PayResult(false, $"业务类型[{dto.BizType.ToString()}]未注册");

            var channel = GetChannelHandler(dto.Channel);
            if (channel == null)
                return new PayResult(false, $"支付渠道[{dto.Channel.ToString()}]未注册");

            //重复发起支付;先确认上一次支付状态，未支付则关闭渠道交易，避免用户扫旧码支付
            var lastRecord = _db.Queryable<PayPayment>().Where(x => x.BizType == (int)dto.BizType && x.BizId == dto.BizId).OrderByDescending(m => m.CreateTime).First();
            if (lastRecord != null)
            {
                //过期时间超过2分钟，直接返回上次的付款信息
                if (lastRecord.Amount == dto.Amount && lastRecord.ExpireTime != null && (lastRecord.Status == (int)PaymentStatus.支付中 || lastRecord.Status == (int)PaymentStatus.待支付)
                    && lastRecord.ExpireTime > DateTime.Now.AddMinutes(2))
                {
                    return channel.GetPayResult(lastRecord);
                }

                //处于支付中的进行关闭处理
                if (lastRecord.Status == (int)PaymentStatus.支付中 || lastRecord.Status == (int)PaymentStatus.待支付)
                {
                    try
                    {
                        await PayClose(lastRecord);

                        lastRecord = _db.Queryable<PayPayment>().Where(x => x.Id == lastRecord.Id).First();
                    }
                    catch
                    {
                        //关单失败不阻断重新发起支付，旧交易由渠道超时自动关闭
                    }
                }

                if (lastRecord.Status == (int)PaymentStatus.已支付)
                {
                    if (lastRecord.HandleStatus == (int)PayHandleStatus.待处理)
                        await PublishPaySuccess(lastRecord);

                    return new PayResult(false, $"单据已支付成功，不能重复支付");
                }
            }

            var record = new PayPayment()
            {
                Id = SnowFlakeSingle.Instance.NextId(),
                BizType = (int)dto.BizType,
                BizId = dto.BizId,
                BizNo = dto.BizNo,
                Channel = (int)dto.Channel,
                MerchantNo = dto.MerchantNo,
                Amount = dto.Amount,
                Status = (int)PaymentStatus.待支付,
                TradeStatus = "INIT",
                HandleStatus = (int)PayHandleStatus.待处理,
                ExpireTime = DateTime.Now.AddMinutes(15),

                ReqIp = option.Ip,
                CreateId = option.UserId,
                CreateName = option.UserName,
                CreateTime = DateTime.Now,
            };

            var result = await channel.Pay(dto, record);
            if (result.IsOk == false)
                return result;

            //更新数据
            record.UpdateTime = DateTime.Now;
            record.Status = (int)PaymentStatus.支付中;

            //保存支付记录
            _db.Insertable(record).ExecuteCommand();

            //发送CAP延迟消息

            return result;
        }

        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayQueryResult> PayQuery(PayQueryDto dto)
        {
            //重复发起支付;先确认上一次支付状态，未支付则关闭渠道交易，避免用户扫旧码支付
            var lastRecord = _db.Queryable<PayPayment>().Where(x => x.BizType == (int)dto.BizType && x.BizId == dto.BizId).OrderByDescending(m => m.CreateTime).First();
            if (lastRecord == null)
                return new PayQueryResult(false, "未找到支付记录");

            var bizHandler = GetPayHandler(lastRecord.BizType);
            if (bizHandler == null)
                return new PayQueryResult(false, $"业务类型[{lastRecord.BizType}]未注册");

            var channel = GetChannelHandler(lastRecord.Channel);
            if (channel == null)
                return new PayQueryResult(false, $"支付渠道[{lastRecord.Channel}]未注册");

            //查询渠道支付结果
            var result = await channel.PayQuery(lastRecord);

            //处理渠道支付结果
            await PayProcess(new PayProcessDto()
            {
                OutTradeNo = result.OutTradeNo,
                TradeNo = result.TradeNo,
                LogNo = result.LogNo,
                TradeStatus = result.TradeStatus,
                TradeStatusDesc = result.TradeStatusDesc,
                PaymentStatus = result.PaymentStatus,
                AccountType = result.AccountType,
                AccountTypeName = result.AccountTypeName,
                TotalAmount = result.TotalAmount,
                TradeTime = result.TradeTime,
            });

            return result;
        }

        /// <summary>
        /// 验证支付结果
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayQueryResult> PayVerify(PayVerifyDto dto)
        {
            PayPayment record;
            if (dto.PayId.HasValue)
                record = _db.Queryable<PayPayment>().Where(x => x.Id == dto.PayId.Value).First();
            else if (!string.IsNullOrWhiteSpace(dto.PayNo))
                record = _db.Queryable<PayPayment>().Where(x => x.PayNo == dto.PayNo).First();
            else
                return new PayQueryResult(false, "支付记录id与支付流水号不能全部为空");

            if (record == null)
                return new PayQueryResult(false, "未找到支付记录");

            var bizHandler = GetPayHandler(record.BizType);
            if (bizHandler == null)
                return new PayQueryResult(false, $"业务类型[{record.BizType}]未注册");

            var channel = GetChannelHandler(record.Channel);
            if (channel == null)
                return new PayQueryResult(false, $"支付渠道[{record.Channel}]未注册");

            //查询渠道支付结果
            var result = await channel.PayQuery(record);

            //处理渠道支付结果
            await PayProcess(new PayProcessDto()
            {
                OutTradeNo = result.OutTradeNo,
                TradeNo = result.TradeNo,
                LogNo = result.LogNo,
                TradeStatus = result.TradeStatus,
                TradeStatusDesc = result.TradeStatusDesc,
                PaymentStatus = result.PaymentStatus,
                AccountType = result.AccountType,
                AccountTypeName = result.AccountTypeName,
                TotalAmount = result.TotalAmount,
                TradeTime = result.TradeTime,
            });

            return result;
        }

        #endregion 支付

        /// <summary>
        /// 关单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayCloseResult> PayClose(PayCloseDto dto)
        {
            PayPayment record;
            if (dto.PayId.HasValue)
                record = _db.Queryable<PayPayment>().Where(x => x.Id == dto.PayId.Value).First();
            else if (dto.BizType.HasValue && dto.BizId.HasValue)
                record = _db.Queryable<PayPayment>().Where(x => x.BizType == dto.BizType.Value && x.BizId == dto.BizId).OrderByDescending(m => m.CreateTime).First();
            else
                return new PayCloseResult(false, "参数不能全部为空");

            if (record == null)
                return new PayCloseResult(false, "未找到支付记录");

            return await PayClose(record);
        }

        #region 退款

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public async Task<RefundResult> Refund(RefundDto dto, PayOptionDto option)
        {
            using var locker = await AsyncKeyedLocker.LockAsync($"Pay_{dto.PayId.ToString()}");

            var bizHandler = GetPayHandler(dto.BizType);
            if (bizHandler == null)
                return new RefundResult(false, $"业务类型[{dto.BizType.ToString()}]未注册");

            var payRecord = _db.Queryable<PayPayment>().Where(x => x.Id == dto.PayId).First();
            if (payRecord == null)
                return new RefundResult(false, "未找到支付记录");
            if (payRecord.Status != (int)PaymentStatus.已支付 && payRecord.Status != (int)PaymentStatus.部分退款)
                return new RefundResult(false, "原支付记录支付状态不允许退款");

            //判断支付记录可退款金额
            var refundable = payRecord.Amount - payRecord.RefundAmount;
            if (refundable <= 0)
                return new RefundResult(false, "原支付记录已全额退款");
            //判断支付记录可退款金额
            if (Math.Round(dto.Amount, 2) > Math.Round(refundable, 2))
                return new RefundResult(false, $"原支付记录最大可退款金额不足{refundable}");

            var channel = GetChannelHandler(payRecord.Channel);
            if (channel == null)
                return new RefundResult(false, $"支付渠道[{payRecord.Channel}]未注册");

            //获取或者构建退款记录
            PayRefund refund = null;
            //根据业务单据id查询最后一次的退款记录
            var lastRefundRecord = _db.Queryable<PayRefund>().Where(x => x.BizType == (int)dto.BizType && x.BizId == dto.BizId).OrderByDescending(m => m.CreateTime).First();
            if (lastRefundRecord != null && lastRefundRecord.Status != (int)RefundStatus.退款失败)
            {
                refund = lastRefundRecord;
            }
            else
            {
                //生成退款记录
                refund = new PayRefund()
                {
                    Id = SnowFlakeSingle.Instance.NextId(),
                    RefundNo = "",
                    PayId = payRecord.Id,
                    PayNo = payRecord.PayNo,
                    BizType = payRecord.BizType,
                    BizId = dto.BizId,
                    BizNo = dto.BizNo,
                    MerchantNo = payRecord.MerchantNo,
                    TermNo = payRecord.TermNo,
                    PayTradeNo = payRecord.TradeNo,
                    PayLogNo = payRecord.LogNo,
                    Amount = dto.Amount,
                    Status = (int)RefundStatus.待提交,
                    RefundTime = DateTime.Now,
                    Reason = dto.Reason,

                    ReqIp = option.Ip,

                    CreateId = option.UserId,
                    CreateName = option.UserName,
                    CreateTime = DateTime.Now,
                };

                _db.Insertable(refund).ExecuteCommand();
            }

            if (refund.Status == (int)RefundStatus.退款中)
            {
                return new RefundResult(true, null) { RefundStatus = RefundStatus.退款中 };
            }

            if (refund.Status == (int)RefundStatus.退款成功)
            {
                //发送退款成功消息
                await PublishPayRefund(refund, true);
                return new RefundResult(true, null) { RefundStatus = RefundStatus.退款成功 };
            }

            //发起退款
            var result = await channel.Refund(refund);
            if (!result.IsOk)
                return result;

            //回填退款记录信息
            if (result.RefundStatus != null)
                refund.Status = (int)result.RefundStatus;
            refund.AccountType = result.AccountType;
            refund.AccountTypeName = result.AccountTypeName;
            refund.RfTradeNo = result.RfTradeNo;
            refund.RfLogNo = result.RfLogNo;
            refund.TradeStatus = result.TradeStatus;
            refund.TradeStatusDesc = result.TradeStatusDesc;
            refund.NotifyUrl = result.NotifyUrl;
            refund.UpdateTime = DateTime.Now;

            //更新数据
            _db.Updateable<PayRefund>().Where(x => x.Id == refund.Id).SetColumns(x => new PayRefund
            {
                Status = refund.Status,
                AccountType = refund.AccountType,
                AccountTypeName = refund.AccountTypeName,
                RfTradeNo = refund.RfTradeNo,
                RfLogNo = refund.RfLogNo,
                TradeStatus = refund.TradeStatus,
                TradeStatusDesc = refund.TradeStatusDesc,
                NotifyUrl = refund.NotifyUrl,
                UpdateTime = refund.UpdateTime,
            }).ExecuteCommand();

            return result;
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<RefundQueryResult> RefundQuery(RefundQueryDto dto)
        {
            //重复发起支付;先确认上一次支付状态
            var refund = _db.Queryable<PayRefund>().Where(x => x.BizType == (int)dto.BizType && x.BizId == dto.BizId).OrderByDescending(m => m.CreateTime).First();
            if (refund == null)
                return new RefundQueryResult(false, "未找到支付记录");

            var bizHandler = GetPayHandler(refund.BizType);
            if (bizHandler == null)
                return new RefundQueryResult(false, $"业务类型[{refund.BizType}]未注册");

            var channel = GetChannelHandler(refund.Channel);
            if (channel == null)
                return new RefundQueryResult(false, $"支付渠道[{refund.Channel}]未注册");

            //查询渠道支付结果
            var result = await channel.RefundQuery(refund);
            if (!result.IsOk) return result;

            //处理渠道支付结果
            var proResult = await RefundProcess(new RefundProcessDto()
            {
                OutTradeNo = result.OutTradeNo,
                RefundStatus = result.RefundStatus,
                AccountType = result.AccountType,
                AccountTypeName = result.AccountTypeName,
                RfTradeNo = result.RfTradeNo,
                RfLogNo = result.RfLogNo,
                TradeStatus = result.TradeStatus,
                TradeStatusDesc = result.TradeStatusDesc,
                RefundAmount = result.RefundAmount,
                TradeTime = result.TradeTime,
                ChannelRetDesc = result.ChannelRetDesc,
            });

            if (!proResult.IsOk)
            {
                result.IsOk = false;
                result.Message = proResult.Message;
            }

            return result;
        }

        /// <summary>
        /// 退款验证
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<RefundQueryResult> RefundVerify(RefundVerifyDto dto)
        {
            PayRefund refund;
            if (dto.RefundId.HasValue)
                refund = _db.Queryable<PayRefund>().Where(x => x.Id == dto.RefundId.Value).First();
            else if (!string.IsNullOrWhiteSpace(dto.RefundNo))
                refund = _db.Queryable<PayRefund>().Where(x => x.RefundNo == dto.RefundNo).First();
            else
                return new RefundQueryResult(false, "退款记录id与退款流水号不能全部为空");

            if (refund == null)
                return new RefundQueryResult(false, "未找到支付记录");

            var bizHandler = GetPayHandler(refund.BizType);
            if (bizHandler == null)
                return new RefundQueryResult(false, $"业务类型[{refund.BizType}]未注册");

            var channel = GetChannelHandler(refund.Channel);
            if (channel == null)
                return new RefundQueryResult(false, $"支付渠道[{refund.Channel}]未注册");

            //查询渠道支付结果
            var result = await channel.RefundQuery(refund);
            if (!result.IsOk) return result;

            //处理渠道支付结果
            var proResult = await RefundProcess(new RefundProcessDto()
            {
                OutTradeNo = result.OutTradeNo,
                RefundStatus = result.RefundStatus,
                AccountType = result.AccountType,
                AccountTypeName = result.AccountTypeName,
                RfTradeNo = result.RfTradeNo,
                RfLogNo = result.RfLogNo,
                TradeStatus = result.TradeStatus,
                TradeStatusDesc = result.TradeStatusDesc,
                RefundAmount = result.RefundAmount,
                TradeTime = result.TradeTime,
                ChannelRetDesc = result.ChannelRetDesc,
            });
            if (!proResult.IsOk)
            {
                result.IsOk = false;
                result.Message = proResult.Message;
            }

            return result;
        }

        #endregion 退款

        /// <summary>
        /// 异步通知
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayNotifyResult> Notify(PayNotifyDto dto)
        {
            var channel = GetChannelHandler(dto.Channel);
            if (channel == null)
                return new PayNotifyResult(false, $"支付渠道[{dto.Channel.ToString()}]未注册");

            if (dto.IsPay)
            {
                //支付结果通知
                var result = await channel.PayNotify(dto);
                if (result.IsOk)
                {
                    var proResult = await PayProcess(result.PayProcessDto);
                    if (!proResult.IsOk)
                    {
                        result.IsOk = false;
                        result.Message = proResult.Message;
                    }
                }

                result.Data = channel.GetNotifyResponse(result.IsOk, result.Message);

                return result;
            }
            else
            {
                //退款结果通知
                var result = await channel.RefundNotify(dto);
                if (result.IsOk)
                {
                    var proResult = await RefundProcess(result.RefundProcessDto);
                    if (!proResult.IsOk)
                    {
                        result.IsOk = false;
                        result.Message = proResult.Message;
                    }
                }
                result.Data = channel.GetNotifyResponse(result.IsOk, result.Message);

                return result;
            }
        }


        #region 私有方法

        /// <summary>
        /// 关闭支付
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        private async Task<PayCloseResult> PayClose(PayPayment record)
        {
            if (record.Status == (int)PaymentStatus.已关闭)
                return new PayCloseResult(true, null);

            var channel = GetChannelHandler(record.Channel);
            if (channel == null)
                return new PayCloseResult(false, $"支付渠道[{record.Channel}]未注册");

            var result = await channel.Close(record, record.ReqIp);

            record.Status = (int)result.PaymentStatus;
            record.TradeStatus = result.TradeStatus;
            record.TradeStatusDesc = result.TradeStatusDesc;
            record.UpdateTime = DateTime.Now;

            _db.Updateable<PayPayment>().Where(x => x.Id == record.Id).SetColumns(x => new PayPayment
            {
                Status = record.Status,
                TradeStatus = record.TradeStatus,
                TradeStatusDesc = record.TradeStatusDesc,
                UpdateTime = record.UpdateTime,
            }).ExecuteCommand();

            return new PayCloseResult(true, null);
        }

        /// <summary>
        /// 支付处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<PayProcessResult> PayProcess(PayProcessDto dto)
        {
            var record = _db.Queryable<PayPayment>().Where(x => x.PayNo == dto.OutTradeNo).First();
            if (record == null)
                return new PayProcessResult(false, $"支付记录不存在[{dto.OutTradeNo}]");

            //已支付且业务处理成功，重复通知直接返回，保证幂等
            if (record.Status == (int)PaymentStatus.已支付 && record.HandleStatus == (int)PayHandleStatus.处理成功)
                return new PayProcessResult(true, null);

            //金额校验;单位为分
            if (dto.TotalAmount > 0 && Math.Round(dto.TotalAmount / 100m, 2) != Math.Round(record.Amount, 2))
                return new PayProcessResult(false, $"支付金额与单据金额不一致[{dto.OutTradeNo}]");

            //状态无变化时不做任何数据库处理
            if (dto.PaymentStatus != null && record.Status == (int)dto.PaymentStatus)
                return new PayProcessResult(true, null);

            var payTime = dto.TradeTime ?? record.PayTime;

            var db = _db;
            using var trans = await db.BeginCapTransactionAsync(_publisher, autoCommit: false);
            try
            {
                //开启事务

                if (dto.PaymentStatus == PaymentStatus.已支付)
                {
                    //支付成功;业务处理状态置为待处理，由订阅者异步处理
                    _db.Updateable<PayPayment>().Where(x => x.Id == record.Id).SetColumns(x => new PayPayment
                    {
                        Status = (int)dto.PaymentStatus.Value,
                        TradeStatus = dto.TradeStatus,
                        TradeStatusDesc = dto.TradeStatusDesc,
                        TradeNo = dto.TradeNo,
                        LogNo = dto.LogNo,
                        AccountType = dto.AccountType,
                        AccountTypeName = dto.AccountTypeName,
                        PayTime = payTime,
                        NotifyTime = DateTime.Now,
                        HandleStatus = (int)PayHandleStatus.待处理,
                        HandleTime = null,
                        UpdateId = record.CreateId,
                        UpdateName = record.CreateName,
                        UpdateTime = DateTime.Now,
                    }).ExecuteCommand();
                }
                else if (dto.PaymentStatus.HasValue)
                {
                    _db.Updateable<PayPayment>().Where(x => x.Id == record.Id).SetColumns(x => new PayPayment
                    {
                        Status = (int)dto.PaymentStatus.Value,
                        TradeStatus = dto.TradeStatus,
                        TradeStatusDesc = dto.TradeStatusDesc,
                        TradeNo = dto.TradeNo,
                        LogNo = dto.LogNo,
                        AccountType = dto.AccountType,
                        AccountTypeName = dto.AccountTypeName,
                        PayTime = payTime,
                        NotifyTime = DateTime.Now,
                        UpdateId = record.CreateId,
                        UpdateName = record.CreateName,
                        UpdateTime = DateTime.Now,
                    }).ExecuteCommand();
                }
                else
                {
                    //未知状态只记录原文，不改变支付状态
                    _db.Updateable<PayPayment>().Where(x => x.Id == record.Id).SetColumns(x => new PayPayment
                    {
                        TradeStatus = dto.TradeStatus,
                        TradeStatusDesc = dto.TradeStatusDesc,
                        TradeNo = dto.TradeNo,
                        LogNo = dto.LogNo,
                        AccountType = dto.AccountType,
                        AccountTypeName = dto.AccountTypeName,
                        NotifyTime = DateTime.Now,
                        UpdateId = record.CreateId,
                        UpdateName = record.CreateName,
                        UpdateTime = DateTime.Now,
                    }).ExecuteCommand();
                }

                var data = _db.Queryable<PayPayment>().Where(x => x.Id == record.Id).First();

                //支付成功发布事件，业务处理异步执行;业务处理成功前重复通知会重新发布，由订阅者保证幂等
                if (data.Status == (int)PaymentStatus.已支付 && data.HandleStatus != (int)PayHandleStatus.处理成功)
                {
                    await PublishPaySuccess(data);
                }

                //提交事务
                await trans.CommitAsync();

                return new PayProcessResult(true, null);
            }
            catch
            {
                //回滚事务
                await trans.RollbackAsync();
                throw;
            }

        }

        /// <summary>
        /// 退款处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private async Task<RefundProcessResult> RefundProcess(RefundProcessDto dto)
        {
            var refund = _db.Queryable<PayRefund>().Where(x => x.PayNo == dto.OutTradeNo).First();
            if (refund == null)
                return new RefundProcessResult(false, $"退款记录不存在[{dto.OutTradeNo}]");

            if (refund.Status == (int)RefundStatus.退款成功)
                return new RefundProcessResult(true, null) { RefundStatus = RefundStatus.退款成功 };

            if (refund.Status == (int)RefundStatus.退款失败)
                return new RefundProcessResult(true, null) { RefundStatus = RefundStatus.退款失败 };

            //状态无变化时不做任何数据库处理
            if (dto.RefundStatus != null && refund.Status == (int)dto.RefundStatus)
                return new RefundProcessResult(true, null) { RefundStatus = dto.RefundStatus };

            //金额校验;单位为分,退款通知取申请退款金额
            if (dto.RefundAmount > 0 && Math.Round(dto.RefundAmount / 100m, 2) != Math.Round(refund.Amount, 2))
                return new RefundProcessResult(false, "退款金额与单据金额不一致");

            var refundTime = dto.RefundStatus == RefundStatus.退款成功 ? dto.TradeTime ?? DateTime.Now : (DateTime?)null;

            if (dto.RefundStatus != null)
                refund.Status = (int)dto.RefundStatus;
            refund.UpdateTime = refundTime ?? DateTime.Now;

            refund.AccountType = dto.AccountType;
            refund.AccountTypeName = dto.AccountTypeName;
            refund.RfTradeNo = dto.RfTradeNo;
            refund.RfLogNo = dto.RfLogNo;
            refund.TradeStatus = dto.TradeStatus;
            refund.TradeStatusDesc = dto.TradeStatusDesc;
            refund.ChannelRetDesc = dto.ChannelRetDesc;


            var db = _db;
            using var trans = await db.BeginCapTransactionAsync(_publisher, autoCommit: false);
            try
            {
                //开启事务

                //数据更新
                _db.Updateable<PayRefund>().Where(x => x.Id == refund.Id).SetColumns(x => new PayRefund
                {
                    Status = refund.Status,
                    UpdateTime = refund.UpdateTime,
                    AccountType = refund.AccountType,
                    AccountTypeName = refund.AccountTypeName,
                    RfTradeNo = refund.RfTradeNo,
                    RfLogNo = refund.RfLogNo,
                    TradeStatus = refund.TradeStatus,
                    TradeStatusDesc = refund.TradeStatusDesc,
                    ChannelRetDesc = refund.ChannelRetDesc,
                }).ExecuteCommand();


                if (refund.Status == (int)RefundStatus.退款成功)
                {
                    //发送成功事件
                    await PublishPayRefund(refund, true);
                }

                if (refund.Status == (int)RefundStatus.退款失败)
                {
                    //发送失败事件
                    await PublishPayRefund(refund, false);
                }

                //提交事务
                await trans.CommitAsync();

                return new RefundProcessResult(true, null) { RefundStatus = dto.RefundStatus };
            }
            catch
            {
                //回滚事务
                await trans.RollbackAsync();
                throw;
            }
        }

        private IPayHandler GetPayHandler(BizType bizType)
        {
            return _handlers.FirstOrDefault(x => x.BizType == bizType);
        }
        private IPayHandler GetPayHandler(int bizType)
        {
            return _handlers.FirstOrDefault(x => (int)x.BizType == bizType);
        }

        private IPayChannelHandler GetChannelHandler(PayChannel channel)
        {
            return _channels.FirstOrDefault(x => x.Channel == channel);
        }
        private IPayChannelHandler GetChannelHandler(int channel)
        {
            return _channels.FirstOrDefault(x => (int)x.Channel == channel);
        }

        #endregion


        #region 支付、退款最终结果CAP消息发送

        /// <summary>
        /// 发布支付成功事件;业务处理由订阅者异步执行
        /// </summary>
        /// <param name="record">支付记录</param>
        /// <returns></returns>
        private async Task PublishPaySuccess(PayPayment record)
        {
            //发生CAP PayRecordSuccess
            await _publisher.PublishAsync(ConstantCap.PayRecordSuccess, new PaySuccessEvent()
            {
                PayId = record.Id,
                BizType = record.BizType,
                BizId = record.BizId,
                BizNo = record.BizNo,
                PayNo = record.PayNo,
                Amount = record.Amount,
                PayTime = record.PayTime,
            });
        }


        /// <summary>
        /// 退款最终状态消息发布;业务处理由订阅者异步执行
        /// </summary>
        /// <param name="record">支付记录</param>
        /// <returns></returns>
        private async Task PublishPayRefund(PayRefund record, bool isSuccess)
        {
            var status = isSuccess ? RefundStatus.退款成功 : RefundStatus.退款失败;
            var capEvent = new PayRefundCapEvent()
            {
                BizType = record.BizType,
                BizId = record.BizId,
                BizNo = record.BizNo,
                RefundId = record.Id,
                RefundNo = record.RefundNo,
                TradeStatus = record.TradeStatus,
                TradeStatusDesc = record.TradeStatusDesc,
                PayId = record.PayId,
                PayNo = record.PayNo,
                Status = status,
            };

            if (isSuccess)
            {
                await _publisher.PublishAsync(ConstantCap.PayRefundSuccess, capEvent);
            }
            else
            {
                await _publisher.PublishAsync(ConstantCap.PayRefundFall, capEvent);
            }

            await Task.CompletedTask;
        }

        #endregion
    }
}
