/*
* ==============================================================================
*
* FileName: GoodsField.cs
* Created: 2024/7/13 17:17:20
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
    public class GoodsField
    {
        /// <summary>
        /// M  商品单价  单位：分
        /// </summary>
        [JsonProperty(PropertyName = "goods_amt")]
        public string GoodsAmt { get; set; }

        /// <summary>
        /// M  商品数量
        /// </summary>
        [JsonProperty(PropertyName = "goods_num")]
        public string GoodsNum { get; set; }

        /// <summary>
        /// M  商品计价单位  1-箱 2-件 3-瓶 4-个
        /// </summary>
        [JsonProperty(PropertyName = "goods_pricing_unit")]
        public string GoodsPricingUnit { get; set; }

        /// <summary>
        /// M  商品名称
        /// </summary>
        [JsonProperty(PropertyName = "goods_name")]
        public string GoodsName { get; set; }

        /// <summary>
        /// M  交易电商平台类型  1-境内平台 2-境外平台
        /// </summary>
        [JsonProperty(PropertyName = "te_platform_type")]
        public int TePlatformType { get; set; }

        /// <summary>
        /// M  交易电商平台名称
        /// </summary>
        [JsonProperty(PropertyName = "te_platform_name")]
        public string TePlatformName { get; set; }

        /// <summary>
        /// M  交易商品类型  1:服饰箱包；2:食品药品；3:化妆品；4:电子产品；5:日用家居；7:航空机票；8:酒店住宿；9:留学教育；10:旅游票务；11:国际物流；12:国际租车；13:国际会议；14:软件服务；15:医疗服务；16:通讯；17:休闲娱乐
        /// </summary>
        [JsonProperty(PropertyName = "goods_type")]
        public string GoodsType { get; set; }
    }
}
