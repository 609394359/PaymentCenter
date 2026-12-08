/*
* ==============================================================================
*
* FileName: LabsTtransPreorder.cs
* Created: 2024/7/13 16:14:51
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Converters;
using Payment.LakalaOpen.Enums;
using Newtonsoft.Json;

namespace Payment.LakalaOpen.Request.Models
{
    public class LabsTtransPreorder
    {
        /// <summary>
        /// 商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 终端号  拉卡拉分配的业务终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// 商户交易流水号  商户系统唯一，对应数据库表中外部请求流水号。
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 钱包类型  微信：WECHAT 支付宝：ALIPAY 银联：UQRCODEPAY 翼支付: BESTPAY 苏宁易付宝: SUNING 拉卡拉支付账户：LKLACC 网 联小钱包：NUCSPAY
        /// </summary>
        [JsonProperty(PropertyName = "account_type")]
        [JsonConverter(typeof(EnumStringConverter))]
        public AccountType AccountType { get; set; }

        /// <summary>
        /// 接入方式  41:NATIVE（（ALIPAY，云闪付支持） 51:JSAPI（微信公众号支付，支付宝服务窗支付，银联JS支付，翼支付JS支付、拉卡拉钱包支付） 71:微信小程序支付
        /// </summary>
        [JsonProperty(PropertyName = "trans_type")]
        public TransType TransType { get; set; }

        /// <summary>
        /// 金额  单位分，整数型字符
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long TotalAmount { get; set; }

        /// <summary>
        /// 地址位置信息  地址位置信息，风控要求必送
        /// </summary>
        [JsonProperty(PropertyName = "location_info")]
        public LocationInfo LocationInfo { get; set; }

        /// <summary>
        /// 业务模式  业务模式： ACQ-收单 不填，默认为“ACQ-收单”
        /// </summary>
        [JsonProperty(PropertyName = "busi_mode")]
        public string BusiMode { get; set; }

        /// <summary>
        /// 订单标题  标题，用于简单描述订单或商品主题，会传递给账户端 （账户端控制，实际最多42个字符），微信支付必送。
        /// </summary>
        [JsonProperty(PropertyName = "subject")]
        public string Subject { get; set; }

        /// <summary>
        /// 支付业务订单号  拉卡拉订单系统订单号，以拉卡拉支付业务订单号为驱动的支付行为，需上传该字段。
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// 商户通知地址  商户通知地址，如果上传，且 pay_order_no 不存在情况下，则按此地址通知商户(详见“[交易通知]”接口)
        /// </summary>
        [JsonProperty(PropertyName = "notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 结算类型  “0”或者空，常规结算方式，如需接拉卡拉分账通需传“1”，商户未开通分账之前切记不用上送此参数。；
        /// </summary>
        [JsonProperty(PropertyName = "settle_type")]
        public string SettleType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [JsonProperty(PropertyName = "remark")]
        public string Remark { get; set; }

        /// <summary>
        /// 账户端业务信息域  参见以下acc_busi_fields字段详细说明,不同的account_type和trans_type，需要传入的参数不一样
        /// </summary>
        [JsonProperty(PropertyName = "acc_busi_fields")]
        public AccBusiFields AccBusiFields { get; set; }
    }
}
