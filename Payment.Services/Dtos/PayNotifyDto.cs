/*
* ==============================================================================
*
* FileName: PayNotifyDto.cs
* Created: 2026/12/1 10:10:02
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Microsoft.AspNetCore.Http;
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 异步通知参数
    /// </summary>
    public class PayNotifyDto
    {
        public HttpRequest HttpRequest { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayChannel Channel { get; set; }

        /// <summary>
        /// 业务单据id
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 是否支付，true-支付通知,false- 退款通知
        /// </summary>
        public bool IsPay { get; set; }
    }
}
