/*
* ==============================================================================
*
* FileName: RefundResult.cs
* Created: 2026/11/30 11:29:48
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
    /// 退款结果
    /// </summary>
    public class RefundResult
    {
        public RefundResult() { }
        public RefundResult(bool isOk, string message)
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
        /// 退款状态
        /// </summary>
        public RefundStatus? RefundStatus { get; set; }

        /// <summary>
        /// 账户类型
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// 账户类型名称
        /// </summary>
        public string AccountTypeName { get; set; }

        /// <summary>
        /// 退款交易流水号
        /// </summary>
        public string RfTradeNo { get; set; }

        /// <summary>
        /// 退款对账流水号
        /// </summary>
        public string RfLogNo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeStatus { get; set; }

        /// <summary>
        /// 交易状态名称
        /// </summary>
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 通知地址
        /// </summary>
        public string NotifyUrl { get; set; }
    }
}
