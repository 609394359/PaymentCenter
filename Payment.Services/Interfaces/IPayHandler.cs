using Npgsql.TypeHandlers.GeometricHandlers;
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
    /// 支付业务处理接口
    /// </summary>
    public interface IPayHandler
    {
        /// <summary>
        /// 业务处理
        /// </summary>
        BizType BizType { get; }

        /// <summary>
        /// 支付成功
        /// </summary>
        Task<PayHandlerResult> PaySuccess(PayPayment dto);

        /// <summary>
        /// 退款成功
        /// </summary>
        Task<PayHandlerResult> RefundSuccess(PayRefund dto);

        /// <summary>
        /// 退款失败
        /// </summary>
        Task<PayHandlerResult> RefundFail(PayRefund dto);
    }
}
