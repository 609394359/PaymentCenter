/*
* ==============================================================================
*
* FileName: PaymentBaseDto.cs
* Created: 2026/11/30 10:49:03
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
    /// 支付参数
    /// </summary>
    public abstract class PayBaseDto
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public abstract PayChannel Channel { get; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 业务单据类型
        /// </summary>
        public BizType BizType { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public long BizId { get; set; }

        /// <summary>
        /// 业务单据编码
        /// </summary>
        public string BizNo { get; set; }

        /// <summary>
        /// 支付金额（元）
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 验证参数
        /// </summary>
        public abstract bool Check();
    }
}
