/*
* ==============================================================================
*
* FileName: PayQueryDto.cs
* Created: 2026/11/30 11:12:55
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

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 支付查询参数
    /// </summary>
    public class PayQueryDto
    {
        /// <summary>
        /// 业务单据类型
        /// </summary>
        public BizType BizType { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public long BizId { get; set; }
    }
}
