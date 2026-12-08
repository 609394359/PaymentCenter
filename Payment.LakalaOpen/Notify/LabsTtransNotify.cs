/*
* ==============================================================================
*
* FileName: LabsTtransNotify.cs
* Created: 2024/7/13 11:15:09
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Enums;
using Newtonsoft.Json;

namespace Payment.LakalaOpen.Notify
{
    /// <summary>
    /// 聚合扫码-交易通知
    /// http://open.lakala.com/#/home/document/detail?id=117
    /// </summary>
    public class LabsTtransNotify
    {
        /// <summary>
        /// M  商户号  拉卡拉分配的商户号（交易请求接口中商户号）
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  商户交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// M  拉卡拉交易流水号  拉卡拉交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// M  拉卡拉对账单流水号  trade_no的后14位
        /// </summary>
        [JsonProperty(PropertyName = "log_no")]
        public string LogNo { get; set; }

        /// <summary>
        /// M  账户端交易订单号  账户端交易订单号
        /// </summary>
        [JsonProperty(PropertyName = "acc_trade_no")]
        public string AccTradeNo { get; set; }

        /// <summary>
        /// M  钱包类型  微信：WECHAT 支付宝：ALIPAY 银联：UQRCODEPAY 翼支付: BESTPAY 苏宁易付宝: SUNING
        /// </summary>
        [JsonProperty(PropertyName = "account_type")]
        public string AccountType { get; set; }

        /// <summary>
        /// 钱包类型
        /// </summary>
        public AccountType? AccountTypeEnum => AccountType.ToEnum<AccountType>();

        /// <summary>
        /// 钱包类型
        /// </summary>
        public string AccountTypeText => AccountTypeEnum.HasValue ? AccountTypeEnum.ToText() : "未知";

        /// <summary>
        /// C  结算商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "settle_merchant_no")]
        public string SettleMerchantNo { get; set; }

        /// <summary>
        /// C  结算终端号  拉卡拉分配的业务终端号
        /// </summary>
        [JsonProperty(PropertyName = "settle_term_no")]
        public string SettleTermNo { get; set; }

        /// <summary>
        /// M  交易状态  INIT-初始化 CREATE-下单成功 SUCCESS-交易成功 FAIL-交易失败 DEAL-交易处理中 UNKNOWN-未知状态 CLOSE-订单 关闭 PART_REFUND-部分退款 REFUND-全部退款 REVOKED-订单撤销
        /// </summary>
        [JsonProperty(PropertyName = "trade_status")]
        public string TradeStatus { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public TradeStatusLabsTtrans? TradeStatusEnum => TradeStatus.ToEnum<TradeStatusLabsTtrans>();

        /// <summary>
        /// M  订单金额  单位分，整数数字型字符
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long TotalAmount { get; set; }

        /// <summary>
        /// C  付款人实付金额  付款人实付金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "payer_amount")]
        public long PayerAmount { get; set; }

        /// <summary>
        /// C  账户端结算金额  账户端应结订单金额，单位分 ，账户端应结订单金额=付款人实际发生金额+账户端优惠金额
        /// </summary>
        [JsonProperty(PropertyName = "acc_settle_amount")]
        public long AccSettleAmount { get; set; }

        /// <summary>
        /// C  商户侧优惠金额（账户端）  商户优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_mdiscount_amount")]
        public long AccMdiscountAmount { get; set; }

        /// <summary>
        /// C  账户端优惠金额  账户端优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_discount_amount")]
        public long AccDiscountAmount { get; set; }

        /// <summary>
        /// C  账户端其它优惠金额  账户端返回账户端其它优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_other_discount_amount")]
        public long AccOtherDiscountAmount { get; set; }

        /// <summary>
        /// C  交易完成时间  实际支付时间。yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// C  用户标识1  微信sub_open_id, 支付宝buyer_logon_id（买家支付宝账号）
        /// </summary>
        [JsonProperty(PropertyName = "user_id1")]
        public string UserId1 { get; set; }

        /// <summary>
        /// C  用户标识2  微信openId,支付宝buyer_user_id,银联user_id
        /// </summary>
        [JsonProperty(PropertyName = "user_id2")]
        public string UserId2 { get; set; }

        /// <summary>
        /// C  活动 ID  在账户端商户后台配置的批次 ID
        /// </summary>
        [JsonProperty(PropertyName = "acc_activity_id")]
        public string AccActivityId { get; set; }

        /// <summary>
        /// C  付款银行  付款银行
        /// </summary>
        [JsonProperty(PropertyName = "bank_type")]
        public string BankType { get; set; }

        /// <summary>
        /// C  银行卡类型  00：借记 01：贷记 02：微信零钱 03：支付宝花呗 04：支付宝其他 05：数字货币 06：拉卡拉支付账户 99：未知 sha
        /// </summary>
        [JsonProperty(PropertyName = "card_type")]
        public string CardType { get; set; }

        public string CardTypeName
        {
            get
            {
                switch (CardType)
                {
                    case "00": return "借记";
                    case "01": return "贷记";
                    case "02": return "微信零钱";
                    case "03": return "支付宝花呗";
                    case "04": return "支付宝";
                    case "05": return "数字货币";
                    case "06": return "拉卡拉支付账户";
                    case "99": return "未知";
                    default: return "未知";
                }
            }
        }

        /// <summary>
        /// C  备注
        /// </summary>
        [JsonProperty(PropertyName = "remark")]
        public string Remark { get; set; }

        /// <summary>
        /// C  花呗分期支付信息
        /// </summary>
        [JsonProperty(PropertyName = "hb_fq_pay_info")]
        public Type.HbFqPayInfo HbFqPayInfo { get; set; }


        public class Type
        {
            /// <summary>
            /// 花呗分期支付信息hb_fq_pay_info内容
            /// </summary>
            public class HbFqPayInfo
            {

                /// <summary>
                /// M  分期金额  单位分，整数数字型字符
                /// </summary>
                [JsonProperty(PropertyName = "fq_amount")]
                public long FqAmount { get; set; }

                /// <summary>
                /// M  分期期数  分期期数，整数数字型字符
                /// </summary>
                [JsonProperty(PropertyName = "user_install_num")]
                public long UserInstallNum { get; set; }
            }
        }

    }

}
