using Payment.Services.Dtos;
using Payment.Services.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Interfaces
{
    /// <summary>
    /// 支付接口
    /// </summary>
    public interface IPayService
    {
        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayResult> Pay(PayBaseDto dto, PayOptionDto option);

        /// <summary>
        /// 支付查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayQueryResult> PayQuery(PayQueryDto dto);

        /// <summary>
        /// 支付验证
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayQueryResult> PayVerify(PayVerifyDto dto);

        /// <summary>
        /// 支付关闭
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayCloseResult> PayClose(PayCloseDto dto);

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<RefundResult> Refund(RefundDto dto, PayOptionDto option);

        /// <summary>
        /// 退款验证
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<RefundQueryResult> RefundVerify(RefundVerifyDto dto);

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<RefundQueryResult> RefundQuery(RefundQueryDto dto);


        /// <summary>
        /// 异步通知
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<PayNotifyResult> Notify(PayNotifyDto dto);
    }
}
