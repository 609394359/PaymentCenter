/*
* ==============================================================================
*
* FileName: PaySubscriberService.cs
* Created: 2026/12/1 15:25:39
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using DotNetCore.CAP;
using Microsoft.Extensions.Logging;
using Payment.Services.Dtos;
using Payment.Services.Entitys;
using Payment.Services.Enum;
using Payment.Services.Helper;
using Payment.Services.Interfaces;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Cap
{
    /// <summary>
    /// 支付订阅服务
    /// </summary>
    public class PaySubscriberService : IPaySubscriberService, ICapSubscribe
    {
        private readonly ILogger<PaySubscriberService> _logger;

        private ISqlSugarClient _db;

        private readonly IPayService _payService;
        /// <summary>
        /// 业务处理器
        /// </summary>
        private readonly IEnumerable<IPayHandler> _handlers;

        public PaySubscriberService(ILogger<PaySubscriberService> logger, ISqlSugarClient db, IPayService payService, IEnumerable<IPayHandler> handlers)
        {
            _logger = logger;
            _db = db;
            _payService = payService;
            _handlers = handlers;
        }

        /// <summary>
        /// 支付查询
        /// </summary>
        /// <param name="parm">支付成功事件</param>
        /// <returns></returns>
        [CapSubscribe(ConstantCap.PayRecordQuery, Group = ConstantCap.GroupName_Pay)]
        public async Task PayQuery(long id)
        {
            var record = _db.Queryable<PayPayment>().Where(m=>m.Id == id).First();
            if (record == null)
            {
                return;
            }

            //添加锁
            using var locker = await AsyncKeyedLocker.LockAsync(record.BizId.ToString());

            await _payService.PayVerify(new PayVerifyDto { PayId = record.Id });

        }

        /// <summary>
        /// 支付成功;推进业务单据并通知，处理失败抛异常由 CAP 重试
        /// </summary>
        /// <param name="parm">支付成功事件</param>
        /// <returns></returns>
        [CapSubscribe(ConstantCap.PayRecordSuccess, Group = ConstantCap.GroupName_Pay)]
        public async Task PaySuccess(PaySuccessEvent parm)
        {
            var record = _db.Queryable<PayPayment>().Where(m => m.Id == parm.PayId).First();
            if (record == null)
            {
                return;
            }

            //添加锁
            using var locker = await AsyncKeyedLocker.LockAsync(record.BizId.ToString());

            //幂等;重复通知与消息重投时已处理成功不再执行
            if (record.HandleStatus == (int)PayHandleStatus.处理成功)
                return;

            var handler = _handlers?.FirstOrDefault(e => (int)e.BizType== record.BizType);
            if (handler == null)
            {
                UpdateHandleStatus(record, PayHandleStatus.处理失败);
                return;
            }

            var result = await handler.PaySuccess(record);
            if (!result.IsOk)
            {
                _logger.LogError($"支付成功业务处理失败：{result.Message}，支付流水号[{record.PayNo}]");
                UpdateHandleStatus(record, PayHandleStatus.处理失败);

                //抛出异常触发 CAP 重试
                throw new Exception($"支付成功业务处理失败：{result.Message}，支付流水号[{record.PayNo}]");
            }

            UpdateHandleStatus(record, PayHandleStatus.处理成功);

        }

        /// <summary>
        /// 退款成功事件
        /// </summary>
        /// <param name="parm">退款成功事件</param>
        /// <returns></returns>
        [CapSubscribe(ConstantCap.PayRefundSuccess, Group = ConstantCap.GroupName_Pay)]
        public async Task PayRefundSuccess(PayRefundCapEvent parm)
        {
            //添加锁
            using var locker = await AsyncKeyedLocker.LockAsync(parm.RefundId.ToString());

            var record = _db.Queryable<PayRefund>().Where(m => m.Id == parm.RefundId).First();
            if (record == null)
            {
                _logger.LogError($"退款成功业务处理失败：退款记录不存在[{parm.RefundId}]");
                return;
            }

            //幂等;重复通知与消息重投时已处理成功不再执行
            if (record.Status != (int)RefundStatus.退款成功)
                return;

            //幂等;重复通知与消息重投时已处理成功不再执行
            if (record.HandleStatus == (int)PayHandleStatus.处理成功)
                return;

            var handler = _handlers?.FirstOrDefault(e => (int)e.BizType == record.BizType);
            if (handler == null)
            {
                _logger.LogError(
                    $"退款成功业务处理失败：不支持的业务单据类型[{record.BizType}]，退款流水号[{record.RefundNo}]");
                return;
            }

            var result = await handler.RefundSuccess(record);
            if (!result.IsOk)
            {
                _logger.LogError($"退款成功业务处理失败：{result.Message}，退款流水号[{record.PayNo}]");
                UpdateHandleStatus(record, PayHandleStatus.处理失败);

                //抛出异常触发 CAP 重试
                throw new Exception($"退款成功业务处理失败：{result.Message}，退款流水号[{record.PayNo}]");
            }
            UpdateHandleStatus(record, PayHandleStatus.处理成功);
        }

        /// <summary>
        /// 退款失败事件
        /// </summary>
        /// <param name="parm">退款成功事件</param>
        /// <returns></returns>
        [CapSubscribe(ConstantCap.PayRefundFall, Group = ConstantCap.GroupName_Pay)]
        public async Task PayRefundFall(PayRefundCapEvent parm)
        {
            //添加锁
            using var locker = await AsyncKeyedLocker.LockAsync(parm.RefundId.ToString());

            var record = _db.Queryable<PayRefund>().Where(m => m.Id == parm.RefundId).First();
            if (record == null)
            {
                _logger.LogError($"退款成功业务处理失败：退款记录不存在[{parm.RefundId}]");
                return;
            }

            //幂等;重复通知与消息重投时已处理成功不再执行
            if (record.Status != (int)RefundStatus.退款失败)
                return;

            //幂等;重复通知与消息重投时已处理成功不再执行
            if (record.HandleStatus == (int)PayHandleStatus.处理成功)
                return;

            var handler = _handlers?.FirstOrDefault(e => (int)e.BizType == record.BizType);
            if (handler == null)
            {
                _logger.LogError(
                    $"退款成功业务处理失败：不支持的业务单据类型[{record.BizType}]，退款流水号[{record.RefundNo}]");
                return;
            }

            var result = await handler.RefundFail(record);
            if (!result.IsOk)
            {
                _logger.LogError($"退款成功业务处理失败：{result.Message}，退款流水号[{record.PayNo}]");
                UpdateHandleStatus(record, PayHandleStatus.处理失败);

                //抛出异常触发 CAP 重试
                throw new Exception($"退款成功业务处理失败：{result.Message}，退款流水号[{record.PayNo}]");
            }
            UpdateHandleStatus(record, PayHandleStatus.处理成功);
        }

        /// <summary>
        /// 更新支付记录业务处理状态
        /// </summary>
        /// <param name="record">支付记录</param>
        /// <param name="status">业务处理状态</param>
        private void UpdateHandleStatus(PayPayment record, PayHandleStatus status)
        {
            _db.Updateable<PayPayment>().Where(x => x.Id == record.Id).SetColumns(x => new PayPayment
            {
                HandleStatus = (int)status,
                HandleTime = DateTime.Now,
                UpdateTime = DateTime.Now,
            }).ExecuteCommand();

        }

        /// <summary>
        /// 更新支付记录业务处理状态
        /// </summary>
        /// <param name="record">支付记录</param>
        /// <param name="status">业务处理状态</param>
        private void UpdateHandleStatus(PayRefund refund, PayHandleStatus status)
        {
            _db.Updateable<PayRefund>().Where(x => x.Id == refund.Id).SetColumns(x => new PayRefund
            {
                HandleStatus = (int)status,
                HandleTime = DateTime.Now,
                UpdateTime = DateTime.Now,
            }).ExecuteCommand();
        }
    }
}
