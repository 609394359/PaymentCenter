/*
* ==============================================================================
*
* FileName: LabsTtransPreorder.cs
* Created: 2024/7/9 16:20:17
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

namespace Payment.LakalaOpen.Response
{
    /// <summary>
    /// 聚合主扫
    /// http://open.lakala.com/#/home/document/detail?id=110
    /// </summary>
    public class LabsTtransPreorderResponse
    {
        /// <summary>
        /// 商户号  拉卡拉分配的商户号（请求接口中商户号）
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 商户请求流水号  请求报文中的商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 拉卡拉交易流水号  拉卡拉交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 拉卡拉对账单流水号  拉卡拉对账单流水号
        /// </summary>
        [JsonProperty(PropertyName = "log_no")]
        public string LogNo { get; set; }

        /// <summary>
        /// 结算商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "settle_merchant_no")]
        public string SettleMerchantNo { get; set; }

        /// <summary>
        /// 结算终端号  拉卡拉分配的业务终端号
        /// </summary>
        [JsonProperty(PropertyName = "settle_term_no")]
        public string SettleTermNo { get; set; }

        /// <summary>
        /// 账户端返回信息域  账户端返回信息域
        /// </summary>
        [JsonProperty(PropertyName = "acc_resp_fields")]
        public Type.AccRespFields AccRespFields { get; set; }

       
        public class Type
        {
            public class AccRespFields
            {
                /// <summary>
                /// 二维码信息  商户可用此参数自定义去生成二维码后展示出来进行扫码支付
                /// </summary>
                [JsonProperty(PropertyName = "code")]
                public string Code { get; set; }

                /// <summary>
                /// 二维码图片内容  商户收款二维码图片。Base64编码，暂无
                /// </summary>
                [JsonProperty(PropertyName = "code_image")]
                public string CodeImage { get; set; }

                /// <summary>
                /// 预下单Id  预支付交易会话ID
                /// </summary>
                [JsonProperty(PropertyName = "prepay_id")]
                public string PrepayId { get; set; }

                /// <summary>
                /// 支付签名信息  签名
                /// </summary>
                [JsonProperty(PropertyName = "pay_sign")]
                public string PaySign { get; set; }

                /// <summary>
                /// 小程序id  商户注册具有支付权限的小程序成功后即可获得小程序id
                /// </summary>
                [JsonProperty(PropertyName = "app_id")]
                public string AppId { get; set; }

                /// <summary>
                /// 时间戳  当前的时间
                /// </summary>
                [JsonProperty(PropertyName = "time_stamp")]
                public string TimeStamp { get; set; }

                /// <summary>
                /// 随机字符串  随机字符串
                /// </summary>
                [JsonProperty(PropertyName = "nonce_str")]
                public string NonceStr { get; set; }

                /// <summary>
                /// 订单详情扩展字符串
                /// </summary>
                [JsonProperty(PropertyName = "package")]
                public string Package { get; set; }

                /// <summary>
                /// 签名方式  签名类型，支持RSA
                /// </summary>
                [JsonProperty(PropertyName = "sign_type")]
                public string SignType { get; set; }

                /// <summary>
                /// 银联JS支付重定向地址  银联JS支付返回重定向地址
                /// 翼支付支付重定向地址  翼支付支付重定向地址(新网联)
                /// </summary>
                [JsonProperty(PropertyName = "redirect_url")]
                public string RedirectUrl { get; set; }

                /// <summary>
                /// 翼支付JS参数  翼支付JS参数(老网联) best_pay_info、redirect_url两者有其一
                /// </summary>
                [JsonProperty(PropertyName = "best_pay_info")]
                public string BestPayInfo { get; set; }
            }
        }
    }
}
