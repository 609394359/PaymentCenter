/*
* ==============================================================================
*
* FileName: PayCloseDto.cs
* Created: 2026/11/30 13:37:40
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 支付关闭
    /// </summary>
    public class PayCloseDto
    {
        /// <summary>
        /// 支付记录Id
        /// </summary>
        public long? PayId { get; set; }

        /// <summary>
        /// 业务单据类型
        /// </summary>
        public int? BizType { get; set; }

        /// <summary>
        /// 业务单据Id
        /// </summary>
        public long? BizId { get; set; }
    }
}
