/*
* ==============================================================================
*
* FileName: PayDto.cs
* Created: 2026/11/30 10:03:09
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
    /// 拉卡拉支付参数
    /// </summary>
    public class PayCcssCounterOrderSpecialCreateDto : PayBaseDto
    {
        public override PayChannel Channel => PayChannel.拉卡拉收银台;

        /// <summary>
        /// 订单标题
        /// </summary>
        [Display(Name = "订单标题", Order = 0)]
        public string OrderTitle { get; set; }

        /// <summary>
        /// 前端页面跳转地址
        /// </summary>
        [Display(Name = "前端页面跳转地址", Order = 0)]
        public string CallbackUrl { get; set; }

        public override bool Check()
        {
            return true;
        }
    }
}
