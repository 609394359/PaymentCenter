/*
* ==============================================================================
*
* FileName: LabsRelationClose.cs
* Created: 2024/7/13 17:55:48
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request.Models
{
    public class LabsRelationClose
    {
        /// <summary>
        /// M  商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  终端号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// C  原商户交易流水号  下单时商户请求流水号 origin_out_trade_no、origin_trade_no、origin_out_order_source+origin_out_order_no必有其一， 前两者为交易关单，后者为商户订单关单
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// C  原交易拉卡拉交易流水号  下单成功时，返回的SAAS生成的交易流水
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// M  地址位置信息  地址位置信息，风控要求必送
        /// </summary>
        [JsonProperty(PropertyName = "location_info")]
        public LocationInfo LocationInfo { get; set; }
    }
}
