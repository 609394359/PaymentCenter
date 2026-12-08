/*
* ==============================================================================
*
* FileName: AccBusiFields.cs
* Created: 2024/7/13 16:03:57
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
    public class AccBusiFields
    {
        /// <summary>
        /// 买家在支付宝的用户id  支付宝的buyer_user_id ,trans_type为41-NATIVE情况下不需要传，为51情况下必须传入
        /// 用户标识  用户在子商户sub_appid下的唯一标识，sub_openid，（即微信小程序支付-71、众号支付-51），此参数必传，只对微信 支付有效
        /// 用户id  JS获取用户标识返回码不为34时，必送（ https://open.unionpay.com/tjweb/api/interface?apiSvcId=579&id=804 ）
        /// </summary>
        [JsonProperty(PropertyName = "user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 预下单有效时间  预下单的订单的有效时间，以分钟为单位。如果在有效时间内没有完成付款，则在账户端该订单失效。如果不上送，以账户端订单失效时间为准。 建议不超过15分钟。不传值则默认5分钟。
        /// 预下单有效时间  预下单的订单的有效时间，以分钟为单位。建议不超过15分钟。不传值则默认5分钟。(微信主扫下单上送的失效时间，是控制prepay_id调起支付的有效时间。微信后台不会根据失效时间发起关单。 如需关单，调用关单接口。)
        /// </summary>
        [JsonProperty(PropertyName = "timeout_express")]
        public int? TimeoutExpress { get; set; }

        /// <summary>
        /// 业务扩展参数  支付宝业务扩展参数 ，见说明
        /// </summary>
        [JsonProperty(PropertyName = "extend_params")]
        public ExtendParams ExtendParams { get; set; }

        /// <summary>
        /// 商品详情  订单包含的商品列表信息，Json数组。
        /// </summary>
        [JsonProperty(PropertyName = "goods_detail")]
        public List<GoodsDetail> GoodsDetail { get; set; }

        /// <summary>
        /// 商户门店编号  支付宝收单上送
        /// </summary>
        [JsonProperty(PropertyName = "store_id")]
        public string StoreId { get; set; }

        /// <summary>
        /// 支付宝禁用支付渠道  “credit_group”表示禁用信用支付类（包含信用卡,花呗，花呗分期）“pcredit”表示禁用花呗“pcreditpayInstallment”表示禁用花呗分期“creditCard“表示禁用信用卡  如果想禁用多个可在枚举间加,隔开
        /// </summary>
        [JsonProperty(PropertyName = "disable_pay_channels")]
        public string DisablePayChannels { get; set; }

        /// <summary>
        /// 商户传入业务信息  商户传入业务信息，应用于安全，营销等参数直传场景，格式为 json 格式。示例：{“enable_thirdpar ty_subsidy”:”N”,”source”:”xxxx”},source送值与吱口令生成接口中上送的source对应，值内容为“inderict_wx_吱口令申领接口中source值”
        /// </summary>
        [JsonProperty(PropertyName = "business_params")]
        public string BusinessParams { get; set; }

        /// <summary>
        /// 允许的最小买家年龄  买家年龄必须大于等于所传数值
        /// </summary>
        [JsonProperty(PropertyName = "min_age")]
        public int? MinAge { get; set; }

        /// <summary>
        /// 子商户公众账号ID  微信分配的子商户公众账号ID，sub_appid（即微信小程序支付-71、公众号支付-51），此参数必传，只对微信 支付有效 工行数字钱包情况下，该字段上送工行的openId 拉卡拉钱包情况下，该字段上送LAKALA的userId
        /// </summary>
        [JsonProperty(PropertyName = "sub_appid")]
        public string SubAppid { get; set; }


        /// <summary>
        /// 商品详情  单品优惠功能字段，详见下文说明
        /// </summary>
        [JsonProperty(PropertyName = "detail")]
        public Wechat_Detail Detail { get; set; }

        /// <summary>
        /// 订单优惠标记  订单优惠标记，微信平台配置的商品标记，用于优惠券或者满减使用，accountType为WECHAT时，可选填此字段
        /// </summary>
        [JsonProperty(PropertyName = "goods_tag")]
        public string GoodsTag { get; set; }

        /// <summary>
        /// 附加域  该字段主要用于商户携带订单的自定义数据。商户定制字段，直接送到账户端。
        /// </summary>
        [JsonProperty(PropertyName = "attach")]
        public string Attach { get; set; }

        /// <summary>
        /// 设备号  终端设备号(门店号或收银设备ID)，注意：PC网页或JSAPI支付请传”WEB”
        /// </summary>
        [JsonProperty(PropertyName = "device_info")]
        public string DeviceInfo { get; set; }

        /// <summary>
        /// 指定支付方式  no_credit–指定不能使用信用卡支付
        /// </summary>
        [JsonProperty(PropertyName = "limit_pay")]
        public string LimitPay { get; set; }

        /// <summary>
        /// 场景信息  该字段用于上报场景信息，目前支持上报实际门店信息。
        /// </summary>
        [JsonProperty(PropertyName = "scene_info")]
        public string SceneInfo { get; set; }

        /// <summary>
        /// 限定支付  ADULT：成年人
        /// </summary>
        [JsonProperty(PropertyName = "limit_payer")]
        public string LimitPayer { get; set; }

        /// <summary>
        /// 银联订单信息(暂不支持)  银联单品营销订单信息
        /// </summary>
        [JsonProperty(PropertyName = "acq_addn_data_order_info")]
        public string AcqAddnDataOrderInfo { get; set; }

        /// <summary>
        /// 银联商品信息(暂不支持)  银联单品营销商品信息
        /// </summary>
        [JsonProperty(PropertyName = "acq_addn_data_goods_info")]
        public string AcqAddnDataGoodsInfo { get; set; }

        /// <summary>
        /// 银联前台通知地址  收款方向银联推送订单时上送的前台通知地址（仅允许为外网地址），用户完成支付点击，“返回”后，银联通过浏览器POST请求到该地址。 当transType为JSAPI，payMode为UQRCODEPAY时，可选填此字段
        /// </summary>
        [JsonProperty(PropertyName = "front_url")]
        public string FrontUrl { get; set; }

        /// <summary>
        /// 银联失败交易前台通知地址  收款方向银联推送订单时上送的失败交易前台通知地址（仅允许为外网地址），用户支付过程中交易失败，点击“返回”后，银联通过浏览器GET请求到该地址。 当transType为JSAPI，payMode为UQRCODEPAY时，可选填此字段，需与frontUrl 同时出现，未上送默认为frontUrl的值
        /// </summary>
        [JsonProperty(PropertyName = "front_fail_url")]
        public string FrontFailUrl { get; set; }


        /// <summary>
        /// 小钱包金融机构编号  银联单品营销商品信息
        /// </summary>
        [JsonProperty(PropertyName = "nuc_issr_id")]
        public string NucIssrId { get; set; }
    }
}
