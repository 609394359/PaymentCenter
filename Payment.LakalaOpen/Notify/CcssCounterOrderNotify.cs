/*
* ==============================================================================
*
* FileName: CcssCounterOrderNotify.cs
* Created: 2024/7/12 15:37:43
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
    /// 收银台订单通知
    /// http://open.lakala.com/#/home/document/detail?id=285
    /// </summary>
    public class CcssCounterOrderNotify
    {
        /// <summary>
        /// M  支付订单号  21070211012001970631000383039
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// M  商户订单号  12345678
        /// </summary>
        [JsonProperty(PropertyName = "out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// M  渠道号
        /// </summary>
        [JsonProperty(PropertyName = "channel_id")]
        public string ChannelId { get; set; }

        /// <summary>
        /// C  交易商户号
        /// </summary>
        [JsonProperty(PropertyName = "trans_merchant_no")]
        public string TransMerchantNo { get; set; }

        /// <summary>
        /// C  交易终端号
        /// </summary>
        [JsonProperty(PropertyName = "trans_term_no")]
        public string TransTermNo { get; set; }

        /// <summary>
        /// M  结算商户号（合单订单中该结算商户号为主单名义上结算商户号）  822126090640003
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  结算终端号（合单订单中该结算商户号为主单名义上结算终端号）
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// M  订单状态  0:待支付 1:支付中 2:支付成功 3:支付失败 4:已过期 5:已取消 6:部分退款或者全部退款 7:订单已关闭枚举
        /// </summary>
        [JsonProperty(PropertyName = "order_status")]
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatusEnum => (OrderStatus)OrderStatus;

        /// <summary>
        /// C  订单描述
        /// </summary>
        [JsonProperty(PropertyName = "order_info")]
        public string OrderInfo { get; set; }

        /// <summary>
        /// M  订单金额，单位：分  200
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long TotalAmount { get; set; }

        /// <summary>
        /// M  订单创建时间  格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "order_create_time")]
        public DateTime OrderCreateTime { get; set; }

        /// <summary>
        /// M  订单有效时间  格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "order_efficient_time")]
        public DateTime OrderEfficientTime { get; set; }

        /// <summary>
        /// C  合单标识  “1”为合单，不填默认是为非拆单
        /// </summary>
        [JsonProperty(PropertyName = "split_mark")]
        public string SplitMark { get; set; }

        /// <summary>
        /// C  交易拆单信息  详细字段见split_info字段说明
        /// </summary>
        [JsonProperty(PropertyName = "split_info")]
        public List<Type.SplitInfo> SplitInfo { get; set; }

        /// <summary>
        /// M  订单交易信息列表  list单元为Object，Object对象包含如下字段 ，按交易完成时间逆序排列
        /// </summary>
        [JsonProperty(PropertyName = "order_trade_info")]
        public Type.OrderTradeInfo OrderTradeInfo { get; set; }


        public class Type
        {

            /// <summary>
            /// 订单交易信息
            /// </summary>
            public class OrderTradeInfo
            {
                /// <summary>
                /// M  交易流水号  2021070266210002570007或者 21080302570007
                /// </summary>
                [JsonProperty(PropertyName = "trade_no")]
                public string TradeNo { get; set; }

                /// <summary>
                /// M  对账单流水号  66210002570007或者 21080302570007
                /// </summary>
                [JsonProperty(PropertyName = "log_No")]
                public string LogNo { get; set; }

                /// <summary>
                /// M  交易参考号  080302570007,仅busi_type为UPCARD时返回
                /// </summary>
                [JsonProperty(PropertyName = "trade_ref_no")]
                public string TradeRefNo { get; set; }

                /// <summary>
                /// M  交易类型  PAY-消费 REFUND-退款 CANCEL-撤销
                /// </summary>
                [JsonProperty(PropertyName = "trade_type")]
                public string TradeType { get; set; }

                /// <summary>
                /// M  支付状态  返回状态 S:成功 F:失败 C:被冲正 U:预记状态 X:发送失败 T: 发送超时 P: 处理中
                /// </summary>
                [JsonProperty(PropertyName = "trade_status")]
                public string TradeStatus { get; set; }

                /// <summary>
                /// 支付状态
                /// </summary>
                public TradeStatusCcssCounterOrder? TradeStatusEnum => TradeStatus.ToEnum<TradeStatusCcssCounterOrder>();

                /// <summary>
                /// M  交易金额，单位：分  200
                /// </summary>
                [JsonProperty(PropertyName = "trade_amount")]
                public long TradeAmount { get; set; }

                /// <summary>
                /// M  付款人实际支付金额，单位：分
                /// </summary>
                [JsonProperty(PropertyName = "payer_amount")]
                public long PayerAmount { get; set; }

                /// <summary>
                /// C  用户标识1  微信sub_open_id 支付宝buyer_logon_id（买家支付宝账号）
                /// </summary>
                [JsonProperty(PropertyName = "user_id1")]
                public string UserId1 { get; set; }

                /// <summary>
                /// C  用户标识2  微信openId 支付宝buyer_user_id 银联user_id
                /// </summary>
                [JsonProperty(PropertyName = "user_id2")]
                public string UserId2 { get; set; }

                /// <summary>
                /// M  支付业务类型：UPCARD-银行卡；SCPAY-扫码支付；DCPAY-数币支付；ONLINE-线上支付
                /// </summary>
                [JsonProperty(PropertyName = "busi_type")]
                public string BusiType { get; set; }

                /// <summary>
                /// 支付业务类型
                /// </summary>
                public BusiType? BusiTypeEnum => BusiType.ToEnum<BusiType>();

                /// <summary>
                /// C  交易完时间  格式yyyyMMddHHmmss
                /// </summary>
                [JsonProperty(PropertyName = "trade_time")]
                public DateTime? TradeTime { get; set; }

                /// <summary>
                /// C  付款受理交易流水号  支付宝流水号、微信流水号
                /// </summary>
                [JsonProperty(PropertyName = "acc_trade_no")]
                public string AccTradeNo { get; set; }

                /// <summary>
                /// C  付款人账号
                /// </summary>
                [JsonProperty(PropertyName = "payer_account_no")]
                public string PayerAccountNo { get; set; }

                /// <summary>
                /// C  付款人名称（仅ONLINE交易返回）
                /// </summary>
                [JsonProperty(PropertyName = "payer_name")]
                public string PayerName { get; set; }

                /// <summary>
                /// C  付款账号开户行
                /// </summary>
                [JsonProperty(PropertyName = "payer_account_bank")]
                public string PayerAccountBank { get; set; }

                /// <summary>
                /// C  账户类型  busi_type为UPCARD时返回：00-借记卡,01-贷记卡,02-准贷记卡,03-预付卡；busi_type为SCPAY时返回：00：不确定,02-微信零钱,03-支付宝花呗,04-支付宝钱包,99-未知
                /// </summary>
                [JsonProperty(PropertyName = "acc_type")]
                public string AccType { get; set; }

                public string AccTypeName
                {
                    get
                    {
                        if (BusiType == "UPCARD")
                        {
                            switch (AccType)
                            {
                                case "00": return BankType + " 借记卡";
                                case "01": return BankType + "贷记卡";
                                case "02": return BankType + "准贷记卡";
                                case "03": return BankType + "预付卡";
                                default: return BankType;
                            }
                        }
                        else if (BusiType == "SCPAY")
                        {
                            switch (PayMode)
                            {
                                case "WECHAT": return "微信";
                                case "UQRCODEPAY": return "银联";
                                case "ALIPAY": return "支付宝";
                                default: return "未知";
                            }
                            //switch (AccType)
                            //{
                            //    case "00": return "不确定";
                            //    case "02": return "微信零钱";
                            //    case "03": return "支付宝花呗";
                            //    case "04": return "支付宝钱包";
                            //    case "99": return "未知";
                            //    default: return "未知";
                            //}
                        }
                        else
                        {
                            return BusiTypeEnum?.ToText();
                        }
                    }
                }

                /// <summary>
                /// C  付款方式  busi_type为SCPAY时返回：UQRCODEPAY-银联、WECHAT-微信、ALIPAY-支付宝
                /// </summary>
                [JsonProperty(PropertyName = "pay_mode")]
                public string PayMode { get; set; }

                /// <summary>
                /// C  终端批次号  刷卡交易终端批次号，只有busi_type为UPCARD时返回
                /// </summary>
                [JsonProperty(PropertyName = "client_batch_no")]
                public string ClientBatchNo { get; set; }

                /// <summary>
                /// C  终端流水号  刷卡交易终端流水号，只有busi_type为UPCARD时返回
                /// </summary>
                [JsonProperty(PropertyName = "client_seq_no")]
                public string ClientSeqNo { get; set; }

                /// <summary>
                /// C  结算商户号
                /// </summary>
                [JsonProperty(PropertyName = "settle_merchant_no")]
                public string SettleMerchantNo { get; set; }

                /// <summary>
                /// C  结算终端号
                /// </summary>
                [JsonProperty(PropertyName = "settle_term_no")]
                public string SettleTermNo { get; set; }

                /// <summary>
                /// C  原交易流水号(扫码交易的退款场景中，对应原交易流水号)  2021070266210002570007
                /// </summary>
                [JsonProperty(PropertyName = "origin_trade_no")]
                public string OriginTradeNo { get; set; }

                /// <summary>
                /// C  交易备注
                /// </summary>
                [JsonProperty(PropertyName = "trade_remark")]
                public string TradeRemark { get; set; }

                /// <summary>
                /// C  快捷签约协议号
                /// </summary>
                [JsonProperty(PropertyName = "auth_code")]
                public string AuthCode { get; set; }

                /// <summary>
                /// C  付款银行
                /// </summary>
                [JsonProperty(PropertyName = "bank_type")]
                public string BankType { get; set; }

                /// <summary>
                /// C  账户端结算金额
                /// </summary>
                [JsonProperty(PropertyName = "acc_settle_amount")]
                public long? AccSettleAmount { get; set; }

                /// <summary>
                /// C  商户侧优惠金额(账户端)
                /// </summary>
                [JsonProperty(PropertyName = "acc_mdiscount_amount")]
                public long? AccMdiscountAmount { get; set; }

                /// <summary>
                /// C  账户端优惠金额
                /// </summary>
                [JsonProperty(PropertyName = "acc_discount_amount")]
                public long? AccDiscountAmount { get; set; }

                /// <summary>
                /// C  账户端其它优惠金额
                /// </summary>
                [JsonProperty(PropertyName = "acc_other_discount_amount")]
                public long? AccOtherDiscountAmount { get; set; }
            }

            /// <summary>
            /// out_split_info字段说明
            /// </summary>
            public class SplitInfo
            {
                /// <summary>
                /// M  子单交易流水号  子单交易流水号
                /// </summary>
                [JsonProperty(PropertyName = "sub_trade_no")]
                public string SubTradeNo { get; set; }

                /// <summary>
                /// M  子单对账单流水号  子单对账单流水号
                /// </summary>
                [JsonProperty(PropertyName = "sub_log_no")]
                public string SubLogNo { get; set; }

                /// <summary>
                /// M  商户子交易流水号  商户号下唯一
                /// </summary>
                [JsonProperty(PropertyName = "out_sub_trade_no")]
                public string OutSubTradeNo { get; set; }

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
                /// M  金额  单位分，整数型字符
                /// </summary>
                [JsonProperty(PropertyName = "amount")]
                public long Amount { get; set; }
            }
        }
    }

}
