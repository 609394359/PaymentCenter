/*
* ==============================================================================
*
* FileName: PayRefundCapEvent.cs
* Created: 2026/12/1 14:32:03
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Cap
{
    /// <summary>
    /// 支付退款CAP参数
    /// </summary>
    public class PayRefundCapEvent
    {
        /// <summary>
        /// 退款记录id
        /// </summary>
        public long RefundId { get; set; }

        /// <summary>
        /// 退款记录状态
        /// </summary>
        public RefundStatus Status { get; set; }

        /// <summary>
        /// 业务单据类型;1配件订单
        /// </summary>
        public int BizType { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public long BizId { get; set; }

        /// <summary>
        /// 业务单据号
        /// </summary>
        public string BizNo { get; set; }

        /// <summary>
        /// 退款流水号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 渠道退款状态
        /// </summary>
        public string TradeStatus { get; set; }

        /// <summary>
        /// 渠道退款状态描述
        /// </summary>
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 支付记录id
        /// </summary>
        public long PayId { get; set; }

        /// <summary>
        /// 支付流水号
        /// </summary>
        public string PayNo { get; set; }

    }
}
