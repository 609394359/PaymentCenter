/*
* ==============================================================================
*
* FileName: PaySuccessEvent.cs
* Created: 2026/12/1 14:26:38
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Cap
{

    /// <summary>
    /// 支付成功事件;支付结果落库后发布，业务处理由订阅者异步执行
    /// </summary>
    public class PaySuccessEvent
    {
        /// <summary>
        /// 支付记录id
        /// </summary>
        [Display(Name = "支付记录id", Order = 0)]
        public long PayId { get; set; }

        /// <summary>
        /// 业务单据类型;1配件订单
        /// </summary>
        [Display(Name = "业务单据类型", Order = 0)]
        public int BizType { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        [Display(Name = "业务单据id", Order = 0)]
        public long BizId { get; set; }

        /// <summary>
        /// 业务单据号
        /// </summary>
        [Display(Name = "业务单据号", Order = 0)]
        public string BizNo { get; set; }

        /// <summary>
        /// 支付流水号
        /// </summary>
        [Display(Name = "支付流水号", Order = 0)]
        public string PayNo { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        [Display(Name = "支付金额", Order = 0)]
        public decimal Amount { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [Display(Name = "支付时间", Order = 0)]
        public DateTime? PayTime { get; set; }
    }
}
