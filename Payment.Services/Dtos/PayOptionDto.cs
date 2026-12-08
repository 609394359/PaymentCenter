/*
* ==============================================================================
*
* FileName: PayOptionDto.cs
* Created: 2026/11/30 17:19:32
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
    /// 操作人参数
    /// </summary>
    public class PayOptionDto
    {
        /// <summary>
        /// 请求方ip;支付渠道风控要求必送
        /// </summary>
        [Display(Name = "请求方ip", Order = 0)]
        public string Ip { get; set; }

        /// <summary>
        /// 操作人id
        /// </summary>
        [Display(Name = "操作人id", Order = 0)]
        public long UserId { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        [Display(Name = "操作人名称", Order = 0)]
        public string UserName { get; set; }
    }
}
