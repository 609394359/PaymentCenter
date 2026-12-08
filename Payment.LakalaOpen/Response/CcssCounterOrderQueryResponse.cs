/*
* ==============================================================================
*
* FileName: CcssCounterOrderQueryResponse.cs
* Created: 2024/7/12 12:29:31
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Response
{
    /// <summary>
    /// 收银台订单查询
    /// http://open.lakala.com/#/home/document/detail?id=284
    /// </summary>
    public class CcssCounterOrderQueryResponse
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
        /// C  结算类型（非合单） （“0”或者空，常规结算方式）
        /// </summary>
        [JsonProperty(PropertyName = "settle_type")]
        public string SettleType { get; set; }

        /// <summary>
        /// C  合单标识  “1”为合单，不填默认是为非拆单
        /// </summary>
        [JsonProperty(PropertyName = "split_mark")]
        public string SplitMark { get; set; }

        /// <summary>
        /// C  json字符串 收银台参数  {“pay_mode“ : “ALIPAY“} ，指定支付方式为支付宝
        /// </summary>
        [JsonProperty(PropertyName = "counter_param")]
        public string CounterParam { get; set; }

        /// <summary>
        /// C  收银台备注
        /// </summary>
        [JsonProperty(PropertyName = "counter_remark")]
        public string CounterRemark { get; set; }

        /// <summary>
        /// C  业务类型控制参数，jsonStr格式  [{“busi_type“:“UPCARD“,“params“:{“crd_flg“:“CRDFLG_D|CRDFLG_C|CRDFLG_OTH“}},{“busi_type“:“SCPAY“,“params“:{“crd_flg“:“CRDFLG_D“}}]；说明：UPCARD-刷卡，SCPAY-扫码，CRDFLG_D-借记卡，CRDFLG_C-贷记卡，CRDFLG_OTH-不明确是借记卡还是贷记卡；说明：一旦使用该字段，则增加限制，必须在指定限制范围内支付。比如，只配置”busi_type”:”UPCARD”的参数而不配置”busi_type”:”SCPAY”的参数，则只能通过刷卡而不能通过扫码完成支付
        /// </summary>
        [JsonProperty(PropertyName = "busi_type_param")]
        public string BusiTypeParam { get; set; }

        /// <summary>
        /// C  商户拆单信息,  详细字段见out_split_info字段说明
        /// </summary>
        [JsonProperty(PropertyName = "out_split_info")]
        public List<Type.OutSplitInfo> OutSplitInfo { get; set; }

        /// <summary>
        /// C  交易拆单信息  详细字段见split_info字段说明
        /// </summary>
        [JsonProperty(PropertyName = "split_info")]
        public List<Type.SplitInfo> SplitInfo { get; set; }

        /// <summary>
        /// C  签约协议号列表  [“1234”,”2345”]
        /// </summary>
        [JsonProperty(PropertyName = "sgn_info")]
        public List<string> SgnInfo { get; set; }

        /// <summary>
        /// C  商品标识
        /// </summary>
        [JsonProperty(PropertyName = "goods_mark")]
        public string GoodsMark { get; set; }

        /// <summary>
        /// C  商品信息
        /// </summary>
        [JsonProperty(PropertyName = "goods_field")]
        public string GoodsField { get; set; }

        /// <summary>
        /// M  订单交易信息列表  list单元为Object，Object对象包含如下字段 ，按交易完成时间逆序排列
        /// </summary>
        [JsonProperty(PropertyName = "order_trade_info_list")]
        public List<Type.OrderTradeInfo> OrderTradeInfoList { get; set; }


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
                /// M  交易金额，单位：元  2.00
                /// </summary>
                public decimal TradeAmount_Decimal => TradeAmount / 100M;

                /// <summary>
                /// M  付款人实际支付金额，单位：分
                /// </summary>
                [JsonProperty(PropertyName = "payer_amount")]
                public long PayerAmount { get; set; }

                /// <summary>
                /// M  付款人实际支付金额，单位：元
                /// </summary>
                public decimal PayerAmount_Decimal => PayerAmount / 100M;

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
                            switch (AccType)
                            {
                                case "00": return "不确定";
                                case "02": return "微信零钱";
                                case "03": return "支付宝花呗";
                                case "04": return "支付宝钱包";
                                case "99": return "未知";
                                default: return "未知";
                            }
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
                /// C  交易结果描述（待上线）
                /// </summary>
                [JsonProperty(PropertyName = "result_desc")]
                public string ResultDesc { get; set; }
            }

            /// <summary>
            /// out_split_info字段说明
            /// </summary>
            public class OutSplitInfo
            {
                /// <summary>
                /// M  外部子订单号  商户子订单号
                /// </summary>
                [JsonProperty(PropertyName = "out_sub_order_no")]
                public string OutSubOrderNo { get; set; }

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

                /// <summary>
                /// C  结算类型（合单）  “0”或者空，常规结算方式
                /// </summary>
                [JsonProperty(PropertyName = "settle_type")]
                public string SettleType { get; set; }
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
                /// M  外部子订单号  商户子订单号
                /// </summary>
                [JsonProperty(PropertyName = "out_sub_order_no")]
                public string OutSubOrderNo { get; set; }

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
