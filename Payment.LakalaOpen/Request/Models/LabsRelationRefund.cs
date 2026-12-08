/*
* ==============================================================================
*
* FileName: LabsRelationRefund.cs
* Created: 2024/7/13 17:11:11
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
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundRequest ")]
    public class LabsRelationRefund
    {
        /// <summary>
        /// M  商户号  拉卡拉分配的银联商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  终端号  拉卡拉分配的业务终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// M  商户交易流水号  商户系统唯一
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// M  退款金额  单位分，整数数字型字符
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long RefundAmount { get; set; }

        /// <summary>
        /// C  退款原因  退款原因描述
        /// </summary>
        [JsonProperty(PropertyName = "refund_reason")]
        public string RefundReason { get; set; }

        /// <summary>
        /// C  原商户交易流水号  下单时的商户请求流水号（退款时origin_out_trade_no，origin_trade_no，origin_log_no必送其一）
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// C  原拉卡拉交易流水号  下单成功时，返回的拉卡拉交易流水。 origin_out_trade_no、origin_log_no、origin_trade_no至少一 个必填，（调用收银台下单接口拉起交易后发起退款时至少要传两个），同时存在时优先级顺序如下： origin_trade_no、origin_log_no、origin_out_trade_no。
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// C  原对账单流水号  对账单中的交易流水。 origin_out_trade_no、origin_log_no、origin_trade_no至少一个必填，（调用收银 台下单接口拉起交易后发起退款时至少要传两个），同时存在时优先级顺序如下： origin_trade_no、origin_log_no、origin_out_trade_no。
        /// </summary>
        [JsonProperty(PropertyName = "origin_log_no")]
        public string OriginLogNo { get; set; }

        /// <summary>
        /// M  地址位置信息  地址位置信息，风控要求必送
        /// </summary>
        [JsonProperty(PropertyName = "location_info")]
        public LocationInfo LocationInfo { get; set; }
    }
}
