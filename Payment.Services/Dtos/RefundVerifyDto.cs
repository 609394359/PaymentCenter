/*
* ==============================================================================
*
* FileName: RefundVerifyDto.cs
* Created: 2026/11/30 11:32:04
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
    /// 退款验证
    /// </summary>
    public class RefundVerifyDto
    {
        /// <summary>
        /// 退款记录id;与退款流水号二选一
        /// </summary>
        [Display(Name = "退款记录id", Order = 0)]
        public long? RefundId { get; set; }

        /// <summary>
        /// 退款流水号;与退款记录id二选一
        /// </summary>
        [Display(Name = "退款流水号", Order = 0)]
        public string RefundNo { get; set; }
    }
}
