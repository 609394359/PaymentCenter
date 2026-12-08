/*
* ==============================================================================
*
* FileName: CcssCounterOrderSpecialCreate.cs
* Created: 2024/7/13 17:15:27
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
    public class CcssCounterOrderSpecialCreate
    {
        /// <summary>
        /// M  商户订单号  12345678
        /// </summary>
        [JsonProperty(PropertyName = "out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// M  银联商户号  822100041120005
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// C  交易设备标识，进件返回接口中的termId字段，非API接口进件请联系业务员。  462621830268882944
        /// </summary>
        [JsonProperty(PropertyName = "vpos_id")]
        public string VposId { get; set; }

        /// <summary>
        /// C  渠道号 （一般不用）  24865454154
        /// </summary>
        [JsonProperty(PropertyName = "channel_id")]
        public string ChannelId { get; set; }

        /// <summary>
        /// M  订单金额，单位：分  200
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long TotalAmount { get; set; }

        /// <summary>
        /// M  订单有效期 格式yyyyMMddHHmmss,最大支持下单时间+7天  20210803141700
        /// </summary>
        [JsonProperty(PropertyName = "order_efficient_time")]
        public DateTime OrderEfficientTime { get; set; }

        /// <summary>
        /// C  订单支付成功后商户接收订单通知的地址 http://xxx.xxx.com
        /// </summary>
        [JsonProperty(PropertyName = "notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// C  是否支持撤销 默认 0 不支持；busi_mode为“PAY-付款”不支持 撤销  （0 不支持 1支持）
        /// </summary>
        [JsonProperty(PropertyName = "support_cancel")]
        public int SupportCancel { get; set; }

        /// <summary>
        /// C  是否支持退款 默认0 不支持  （0 不支持 1支持）
        /// </summary>
        [JsonProperty(PropertyName = "support_refund")]
        public int SupportRefund { get; set; }

        /// <summary>
        /// C  是否支持“多次发起支付” 默认0 不支持  （0 不支持 1支持）
        /// </summary>
        [JsonProperty(PropertyName = "support_repeat_pay")]
        public int SupportRepeatPay { get; set; }

        /// <summary>
        /// C  发起订单方的userId，归属于channelId下的userId
        /// </summary>
        [JsonProperty(PropertyName = "out_user_id")]
        public string OutUserId { get; set; }

        /// <summary>
        /// C  客户端下单完成支付后返回的商户网页跳转地址。
        /// </summary>
        [JsonProperty(PropertyName = "callback_url")]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// M  订单标题，在使用收银台扫码支付时必输入，交易时送往账户端
        /// </summary>
        [JsonProperty(PropertyName = "order_info")]
        public string OrderInfo { get; set; }

        /// <summary>
        /// C  结算终端号,合单场景必输该字段
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// C  合单标识，“1”为合单，不填默认是为非合单
        /// </summary>
        [JsonProperty(PropertyName = "split_mark")]
        public string SplitMark { get; set; }

        /// <summary>
        /// C  结算类型（非合单） （“0”或者空，常规结算方式） 注意：该字段会影响结算方式，慎用。（调用拉卡拉分账接口需必传1）
        /// </summary>
        [JsonProperty(PropertyName = "settle_type")]
        public string SettleType { get; set; }

        /// <summary>
        /// C 拆单信息 合单标识为“1”时必传该字段。,详细字段见out_split_info字段说明
        /// </summary>
        [JsonProperty(PropertyName = "out_split_info")]
        public List<OutSplitInfo> OutSplitInfo { get; set; }

        /// <summary>
        /// C  收银台参数  {“pay_mode“ : “ALIPAY“} ，指定支付方式为支付宝；ALIPAY：支付宝；WECHAT：微信；UNION：银联云闪付；CARD：POS刷卡交易；LKLAT：线上转帐；QUICK_PAY：快捷支付；EBANK：网银支付；UNION_CC：银联支付；BESTPAY：翼支付；HB_FQ：花呗分期；UNION_FQ：银联聚分期；若要指定支付方式为支付宝传参格式：{“pay_mode“ : “ALIPAY“}
        /// </summary>
        [JsonProperty(PropertyName = "counter_param")]
        public string CounterParam { get; set; }

        /// <summary>
        /// C  收银台备注
        /// </summary>
        [JsonProperty(PropertyName = "counter_remark")]
        public string CounterRemark { get; set; }

        /// <summary>
        /// C  业务类型控制参数，jsonStr格式  [{“busi_type“:“UPCARD“,“params“:{“crd_flg“:“CRDFLG_D|CRDFLG_C|CRDFLG_OTH“}},{“busi_type“:“SCPAY“,“params“:{“pay_mode“:“ALIPAY“,“crd_flg“:“CRDFLG_D“}}]；说明：UPCARD-刷卡，SCPAY-扫码，CRDFLG_D-借记卡，CRDFLG_C-贷记卡，CRDFLG_OTH-不明确是借记卡还是贷记卡；pay_mode送参说明：ALIPAY-支付宝，WECHAT-微信，UNION-银联二维码，DCPAY-数字货币，BESTPAY-翼支付；说明：一旦使用该字段，则增加限制，必须在指定限制范围内支付。比如，只配置”busi_type”:”UPCARD”的参数而不配置”busi_type”:”SCPAY”的参数，则只能通过刷卡而不能通过扫码完成支付
        /// </summary>
        [JsonProperty(PropertyName = "busi_type_param")]
        public string BusiTypeParam { get; set; }

        /// <summary>
        /// C  [“1234”,”2345”]，不支持空列表[]；列表中签约协议号不能为空；列表中签约协议号不能重复
        /// </summary>
        [JsonProperty(PropertyName = "sgn_info")]
        public List<string> SgnInfo { get; set; }

        /// <summary>
        /// C  指定产品编号 （200809:线上外卡收银台） 注意：该字段默认不需要指定，特殊场景下使用，慎用
        /// </summary>
        [JsonProperty(PropertyName = "product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// C  商品信息标识 （1:含商品信息，不填默认不含商品信息）
        /// </summary>
        [JsonProperty(PropertyName = "goods_mark")]
        public string GoodsMark { get; set; }

        /// <summary>
        /// C  商品信息域(good_mark送1时该域必填，否则不送。只有线上外卡业务上送该字段) 详细字段见goods_field字段说明
        /// </summary>
        [JsonProperty(PropertyName = "goods_field")]
        public GoodsField GoodsField { get; set; }

        /// <summary>
        /// C  订单场景域，特殊场景下需要上送 详细字段见order_scene_field字段说明
        /// </summary>
        [JsonProperty(PropertyName = "order_scene_field")]
        public OrderSceneField OrderSceneField { get; set; }

        /// <summary>
        /// C  0:不限年龄；1:年龄限制
        /// </summary>
        [JsonProperty(PropertyName = "age_limit")]
        public string AgeLimit { get; set; }

        /// <summary>
        /// C  0:重复支付后不自动退货；1:重复支付后自动退货 （默认不送为0），注意：请详细了解字段场景后上送;需注意互斥条件：repeat_pay_auto_refund选择“1”重复支付后自动退货后，repeat_pay_notify仅支持选择“0”重复支付订单不通知
        /// </summary>
        [JsonProperty(PropertyName = "repeat_pay_auto_refund")]
        public int? RepeatPayAutoRefund { get; set; }

        /// <summary>
        /// C  0:重复支付订单不通知；1:重复支付订单通知 （默认不送为0）
        /// </summary>
        [JsonProperty(PropertyName = "repeat_pay_notify")]
        public int? RepeatPayNotify { get; set; }

        /// <summary>
        /// C  0:不自动退货；1:关闭订单后支付成功触发自动退货 （默认不送为0）注意：请详细了解字段场景后上送
        /// </summary>
        [JsonProperty(PropertyName = "close_order_auto_refund")]
        public int? CloseOrderAutoRefund { get; set; }

        /// <summary>
        /// C  网点名称
        /// </summary>
        [JsonProperty(PropertyName = "shop_name")]
        public string ShopName { get; set; }

        /// <summary>
        /// C  智能路由下单标识 1-是 0-否（默认不送为0）备注：需要在收银台管控台配置聚合收银台小程序白名单
        /// </summary>
        [JsonProperty(PropertyName = "inte_routing")]
        public int? InteRouting { get; set; }
    }
}
