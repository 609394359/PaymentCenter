/*
* ==============================================================================
*
* FileName: PayCloseResult.cs
* Created: 2026/11/30 13:37:54
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Views
{
    /// <summary>
    /// 支付关闭
    /// </summary>
    public class PayCloseResult
    {
        public PayCloseResult() { }
        public PayCloseResult(bool isOk, string message)
        {
            IsOk = isOk;
            Message = message;
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsOk { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PaymentStatus? PaymentStatus { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeStatus { get; set; }

        /// <summary>
        /// 交易状态描述
        /// </summary>
        public string TradeStatusDesc { get; set; }
    }
}
