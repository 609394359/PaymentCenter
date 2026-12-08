/*
* ==============================================================================
*
* FileName: PayVerifyDto.cs
* Created: 2026/11/30 11:11:37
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

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 支付验证参数
    /// </summary>
    public class PayVerifyDto
    {
        /// <summary>
        /// 支付记录id;与支付流水号二选一
        /// </summary>
        [Display(Name = "支付记录id", Order = 0)]
        public long? PayId { get; set; }

        /// <summary>
        /// 支付流水号;与支付记录id二选一
        /// </summary>
        [Display(Name = "支付流水号", Order = 0)]
        public string PayNo { get; set; }
    }
}
