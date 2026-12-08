/*
* ==============================================================================
*
* FileName: PaymentLabsTtransPreorderDto.cs
* Created: 2026/11/30 10:53:12
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Enums;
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
    /// 拉卡拉聚合主扫
    /// </summary>
    public class PayLabsTtransPreorderDto : PayBaseDto
    {
        public override PayChannel Channel => PayChannel.拉卡拉聚合正扫;


        public AccountType AccountType { get; set; } = LakalaOpen.Enums.AccountType.WECHAT;
        public TransType TransType { get; set; } = LakalaOpen.Enums.TransType.WECHATOPEN;

        public string Ip { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        [Display(Name = "订单标题", Order = 0)]
        public string OrderTitle { get; set; }
        public string Openid { get; set; }
        public string Appid { get; set; }
        public override bool Check()
        {
            return true;
        }
    }
}
