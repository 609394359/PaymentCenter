using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Request;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen;
using Payment.Services.Dtos;
using Payment.Services.Entitys;
using Payment.Services.Enum;
using Payment.Services.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Interfaces
{
    /// <summary>
    /// 支付渠道处理
    /// </summary>
    public interface IPayChannelHandler
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        PayChannel Channel { get; }

        /// <summary>
        /// 发起支付
        /// </summary>
        /// <param name="parm"></param>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<PayResult> Pay(PayBaseDto dto, PayPayment record);

        /// <summary>
        /// 解析支付参数
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        PayResult GetPayResult(PayPayment record);

        /// <summary>
        /// 关闭支付
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<PayCloseResult> Close(PayPayment record, string ip);

        /// <summary>
        /// 支付查询
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<PayQueryResult> PayQuery(PayPayment record);

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<RefundResult> Refund(PayRefund refund);

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<RefundQueryResult> RefundQuery(PayRefund refund);


        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayNotifyResult> PayNotify(PayNotifyDto dto);

        /// <summary>
        /// 退款通知
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayNotifyResult> RefundNotify(PayNotifyDto dto);


        /// <summary>
        /// 获取异步通知接口返回数据内容
        /// </summary>
        /// <param name="isOk"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        object GetNotifyResponse(bool isOk = true, string message = "执行成功");
    }
}
