/*
* ==============================================================================
*
* FileName: CcssCounterOrderCloseResponse.cs
* Created: 2024/7/13 18:05:37
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Response
{
    public class CcssCounterOrderCloseResponse
    {
        /// <summary>
        /// M  商户号  822100041120005
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  商户订单号  12345678
        /// </summary>
        [JsonProperty(PropertyName = "out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// M  支付订单号  21070211012001970631000383039
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// M  渠道号  10
        /// </summary>
        [JsonProperty(PropertyName = "channel_id")]
        public string ChannelId { get; set; }

        /// <summary>
        /// M  订单状态  0:待支付 1:支付中 2:支付成功 3:支付失败 4:已过期 5:已取消 6：部分退款或者全部退款 7:已关单
        /// </summary>
        [JsonProperty(PropertyName = "order_status")]
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatusEnum => (OrderStatus)OrderStatus;
    }
}
