/*
* ==============================================================================
*
* FileName: RefundDto.cs
* Created: 2026/11/30 10:58:46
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

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 退款参数
    /// </summary>
    public class RefundDto
    {
        /// <summary>
        /// 业务单据类型
        /// </summary>
        public BizType BizType { get; set; }

        /// <summary>
        /// 支付记录id
        /// </summary>
        public long PayId { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public long BizId { get; set; }

        /// <summary>
        /// 业务单据编码
        /// </summary>
        public string BizNo { get; set; }

        /// <summary>
        /// 退款金额（元）
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason { get; set; }
    }
}
