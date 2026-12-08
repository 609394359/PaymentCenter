/*
* ==============================================================================
*
* FileName: GoodsDetail.cs
* Created: 2024/7/13 16:10:01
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
    public class GoodsDetail
    {
        /// <summary>
        ///   商品的编号
        /// </summary>
        [JsonProperty(PropertyName = "goods_id")]
        public string GoodsId { get; set; }

        /// <summary>
        ///   支付宝定义的统一商品编号
        /// </summary>
        [JsonProperty(PropertyName = "alipay_goods_id")]
        public string AlipayGoodsId { get; set; }

        /// <summary>
        ///   微信支付定义的统一商品编号
        /// </summary>
        [JsonProperty(PropertyName = "wxpay_goods_id")]
        public string WxpayGoodsId { get; set; }

        /// <summary>
        ///   商品名称
        /// </summary>
        [JsonProperty(PropertyName = "goods_name")]
        public string GoodsName { get; set; }

        /// <summary>
        ///   商品数量
        /// </summary>
        [JsonProperty(PropertyName = "quantity")]
        public long Quantity { get; set; }

        /// <summary>
        ///   商品价格 单位元
        /// </summary>
        [JsonProperty(PropertyName = "price")]
        public decimal Price { get; set; }

        /// <summary>
        ///   商品类目
        /// </summary>
        [JsonProperty(PropertyName = "goods_category")]
        public string GoodsCategory { get; set; }

        /// <summary>
        ///   商品类目树，从商品类目根节点到叶子节点的类目 id 组成，类目 id 值使用|分 割
        /// </summary>
        [JsonProperty(PropertyName = "categories_tree")]
        public string CategoriesTree { get; set; }

        /// <summary>
        ///   商品描述信息
        /// </summary>
        [JsonProperty(PropertyName = "body")]
        public string Body { get; set; }

        /// <summary>
        ///   商品的展示地址
        /// </summary>
        [JsonProperty(PropertyName = "show_url")]
        public string ShowUrl { get; set; }
    }
}
