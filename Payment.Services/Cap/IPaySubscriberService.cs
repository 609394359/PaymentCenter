/*
* ==============================================================================
*
* FileName: IPaySubscriberService.cs
* Created: 2026/12/1 15:25:33
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using DotNetCore.CAP;
using Payment.Services.Dtos;
using Payment.Services.Entitys;
using Payment.Services.Enum;
using Payment.Services.Helper;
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
    public interface IPaySubscriberService
    {
        /// <summary>
        /// 支付查询
        /// </summary>
        /// <param name="parm">支付成功事件</param>
        /// <returns></returns>
        Task PayQuery(long id);

        /// <summary>
        /// 支付成功;推进业务单据并通知，处理失败抛异常由 CAP 重试
        /// </summary>
        /// <param name="parm">支付成功事件</param>
        /// <returns></returns>
        Task PaySuccess(PaySuccessEvent parm);

        /// <summary>
        /// 退款成功事件
        /// </summary>
        /// <param name="parm">退款成功事件</param>
        /// <returns></returns>
        Task PayRefundSuccess(PayRefundCapEvent parm);

        /// <summary>
        /// 退款失败事件
        /// </summary>
        /// <param name="parm">退款成功事件</param>
        /// <returns></returns>
        Task PayRefundFall(PayRefundCapEvent parm);
    }
}
