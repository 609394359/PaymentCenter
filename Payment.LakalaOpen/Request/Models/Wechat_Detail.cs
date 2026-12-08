/*
* ==============================================================================
*
* FileName: Wechat_Detail.cs
* Created: 2024/7/13 16:11:06
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;

namespace Payment.LakalaOpen.Request.Models
{
    public class Wechat_Detail
    {
        /// <summary>
        ///   1.商户侧一张小票订单可能被分多次支付，订单原 价用于记录整张小票的交易金额。 2.当订单原价与支付金额不相等，则不享受优惠。 3.该字段主要用于防止同一张小票分多次支付，以 享受多次优惠的情况，正常支付订单不必上传此参 数。 如：608800
        /// </summary>
        [JsonProperty(PropertyName = "cost_price")]
        public long CostPrice { get; set; }

        /// <summary>
        ///   商家小票 ID
        /// </summary>
        [JsonProperty(PropertyName = "receipt_id")]
        public long ReceiptId { get; set; }

        /// <summary>
        ///   单品信息，使用Json数组格式提交，见示例
        /// </summary>
        [JsonProperty(PropertyName = "goods_detail")]
        public GoodsDetail GoodsDetail { get; set; }
    }
}
