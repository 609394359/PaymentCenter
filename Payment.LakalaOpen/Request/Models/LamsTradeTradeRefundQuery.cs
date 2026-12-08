/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefundQuery.cs
* Created: 2024/7/15 10:50:58
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request.Models
{
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundQuery ")]
    public class LamsTradeTradeRefundQuery
    {
        /// <summary>
        /// 是  商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 是  终端号  拉卡拉分配的终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// 是  商户请求流水号  商户系统唯一
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 是  原交易日期  原退货交易日期：yyyyMMdd 20200326，posp接口必填
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_date")]
        [JsonConverter(typeof(CustomDateTimeConverter), "yyyyMMdd")]
        public DateTime OriginTradeDate { get; set; }

        /// <summary>
        /// 是  原业务类型  原交易类型:1 银行卡，2 外卡，3 扫码，4 线上
        /// </summary>
        [JsonProperty(PropertyName = "origin_biz_type")]
        public int OriginBizType { get; set; }

        /// <summary>
        /// 否  原交易拉卡拉交易订单号  小票订单号、微信/支付宝商家订单号
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// 否  系统参考号  小票参考号
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_ref_no")]
        public string OriginTradeRefNo { get; set; }

        /// <summary>
        /// 否  退款请求流水号  原退款交易商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// 否  拉卡拉订单系统订单号  拉卡拉订单系统生成的订单号
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }
    }
}
