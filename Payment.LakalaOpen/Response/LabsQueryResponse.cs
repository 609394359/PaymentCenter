/*
* ==============================================================================
*
* FileName: LabsQueryResponse.cs
* Created: 2024/7/13 12:12:34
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
    /// 聚合扫码-交易查询
    /// http://open.lakala.com/#/home/document/detail?id=116
    /// </summary>
    public class LabsQueryResponse
    {
        /// <summary>
        /// M  商户号  拉卡拉分配的商户号（请求接口中商户号）
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  商户请求流水号  请求中的商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// M  拉卡拉商户订单号  拉卡拉生成的交易流水
        /// </summary>
        [JsonProperty(PropertyName = "trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// M  拉卡拉对账单流水号  trade_no的后14位
        /// </summary>
        [JsonProperty(PropertyName = "log_no")]
        public string LogNo { get; set; }

        /// <summary>
        /// C  交易大类  PREORDER-主扫，MICROPAY-被扫，REFUND-退款，CANCEL-撤销，无-其它类型
        /// </summary>
        [JsonProperty(PropertyName = "trade_main_type")]
        public string TradeMainType { get; set; }

        /// <summary>
        /// C  拆单属性  只有涉及合单交易时会出现：M-主单，S-子单
        /// </summary>
        [JsonProperty(PropertyName = "split_attr")]
        public string SplitAttr { get; set; }

        /// <summary>
        /// C  拆单信息  如果查询订单是主单，则返回。见splitInfo字段说明。拆单信息见split_info域说明
        /// </summary>
        [JsonProperty(PropertyName = "split_info")]
        public Type.SplitInfo SplitInfo { get; set; }

        /// <summary>
        /// M  账户端交易订单号  账户端交易流水号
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
        public string AccountTypeText => AccountTypeEnum.HasValue ? AccountTypeEnum.Value.ToText() : "未知";

        /// <summary>
        /// M  交易状态  INIT-初始化 CREATE-下单成功 SUCCESS-交易成功 FAIL-交易失败 DEAL-交易处理中 UNKNOWN-未知状态 CLOSE-订单 关闭 PART_REFUND-部分退款 REFUND-全部退款(或订单被撤销）
        /// </summary>
        [JsonProperty(PropertyName = "trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public TradeStatusLabsTtrans? TradeStateEnum => TradeState.ToEnum<TradeStatusLabsTtrans>();

        /// <summary>
        /// C  交易状态描述  交易状态描述
        /// </summary>
        [JsonProperty(PropertyName = "trade_state_desc")]
        public string TradeStateDesc { get; set; }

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
        /// C  账户端结算金额  账户端应结订单金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_settle_amount")]
        public long AccSettleAmount { get; set; }

        /// <summary>
        /// C  商户侧优惠金额（账户端）  商户优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_mdiscount_amount")]
        public long? AccMdiscountAmount { get; set; }

        /// <summary>
        /// C  账户端优惠金额  拉卡拉优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_discount_amount")]
        public long? AccDiscountAmount { get; set; }

        /// <summary>
        /// C  账户端其它优惠金额  账户端返回账户端其它优惠金额，单位分
        /// </summary>
        [JsonProperty(PropertyName = "acc_other_discount_amount")]
        public long? AccOtherDiscountAmount { get; set; }

        /// <summary>
        /// C  交易完成时间  实际支付时间。yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// C  用户标识1  微信sub_open_id 支付宝buyer_logon_id（买家支付宝账号）
        /// </summary>
        [JsonProperty(PropertyName = "user_id1")]
        public string UserId1 { get; set; }

        /// <summary>
        /// C  用户标识2  微信openId支 付宝buyer_user_id 银联user_id
        /// </summary>
        [JsonProperty(PropertyName = "user_id2")]
        public string UserId2 { get; set; }

        /// <summary>
        /// C  付款银行  付款银行
        /// </summary>
        [JsonProperty(PropertyName = "bank_type")]
        public string BankType { get; set; }

        /// <summary>
        /// C  银行卡类型  00：借记 01：贷记 02：微信零钱 03：支付宝花呗 04：支付宝其他 05：数字货币 06：拉卡拉支付账户 99：未知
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
        /// C  活动 ID  在账户端商户后台配置的批次 ID
        /// </summary>
        [JsonProperty(PropertyName = "acc_activity_id")]
        public string AccActivityId { get; set; }

        /// <summary>
        /// C  账户端返回信息域  账户端返回信息域
        /// </summary>
        [JsonProperty(PropertyName = "acc_resp_fields")]
        public Type.AccRespFields AccRespFields { get; set; }

        /// <summary>
        /// C  合单退款拆单信息  如果查询订单是退款主单，则返回。见refundSplitInfo字段说明。拆单信息见refund_split_info域说明
        /// </summary>
        [JsonProperty(PropertyName = "refund_split_info")]
        public List<Type.RefundSplitInfo> RefundSplitInfo { get; set; }


        public class Type
        {
            /// <summary>
            /// split_info域信息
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
                /// M  外部子交易流水号  商户子交易流水号，商户号下唯一
                /// </summary>
                [JsonProperty(PropertyName = "out_sub_trade_no")]
                public string OutSubTradeNo { get; set; }

                /// <summary>
                /// M  商户号  拉卡拉分配的商户号
                /// </summary>
                [JsonProperty(PropertyName = "merchant_no")]
                public string MerchantNo { get; set; }

                /// <summary>
                /// M  商户名称  商户名称
                /// </summary>
                [JsonProperty(PropertyName = "merchant_name")]
                public string MerchantName { get; set; }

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


            /// <summary>
            /// refund_split_info字段说明
            /// </summary>
            public class RefundSplitInfo
            {
                /// <summary>
                /// M  外部子退款交易流水号  商户子交易流水号，商户号下唯一
                /// </summary>
                [JsonProperty(PropertyName = "out_sub_trade_no")]
                public string OutSubTradeNo { get; set; }

                /// <summary>
                /// M  商户号  拉卡拉分配的商户号
                /// </summary>
                [JsonProperty(PropertyName = "merchant_no")]
                public string MerchantNo { get; set; }

                /// <summary>
                /// M  终端号  拉卡拉分配的业务终端号
                /// </summary>
                [JsonProperty(PropertyName = "term_no")]
                public string TermNo { get; set; }

                /// <summary>
                /// M  申请退款金额  单位分，整数型字符
                /// </summary>
                [JsonProperty(PropertyName = "refund_amount")]
                public long RefundAmount { get; set; }

                /// <summary>
                /// C  拉卡拉子交易流水号
                /// </summary>
                [JsonProperty(PropertyName = "sub_trade_no")]
                public string SubTradeNo { get; set; }

                /// <summary>
                /// C  对账单子流水号  sub_trade_no后14位
                /// </summary>
                [JsonProperty(PropertyName = "sub_log_no")]
                public string SubLogNo { get; set; }

                /// <summary>
                /// C  子交易状态  SUCCESS-交易成功 FAIL-交易失败
                /// </summary>
                [JsonProperty(PropertyName = "trade_state")]
                public string TradeState { get; set; }

                /// <summary>
                /// C  处理结果码
                /// </summary>
                [JsonProperty(PropertyName = "result_code")]
                public string ResultCode { get; set; }

                /// <summary>
                /// C  处理描述
                /// </summary>
                [JsonProperty(PropertyName = "result_msg")]
                public string ResultMsg { get; set; }
            }

            public class AccRespFields
            {
                /// <summary>
                /// M  买家在支付宝的用户id  buyer_user_id  sub_open_id
                /// </summary>
                [JsonProperty(PropertyName = "user_id")]
                public string UserId { get; set; }

                /// <summary>
                /// C  商户门店编号  支付宝收单上送
                /// </summary>
                [JsonProperty(PropertyName = "store_id")]
                public string StoreId { get; set; }

                /// <summary>
                /// C  交易支付使用的资金渠道
                /// </summary>
                [JsonProperty(PropertyName = "fund_bill_list")]
                public string FundBillList { get; set; }

                /// <summary>
                /// C  所有优惠券信息
                /// </summary>
                [JsonProperty(PropertyName = "voucher_detail_list")]
                public string VoucherDetailList { get; set; }

                /// <summary>
                /// C  花呗分期支付信息
                /// </summary>
                [JsonProperty(PropertyName = "hb_fq_pay_info")]
                public HbFqPayInfo HbFqPayInfo { get; set; }

                /// <summary>
                /// M  用户标识  用户在商户appid下的唯一标识
                /// </summary>
                [JsonProperty(PropertyName = "open_id")]
                public string OpenId { get; set; }

                /// <summary>
                /// C  活动 ID  在账户端商户后台配置的批次 ID
                /// </summary>
                [JsonProperty(PropertyName = "acc_activity_id")]
                public string AccActivityId { get; set; }

                /// <summary>
                /// C  优惠功能信息
                /// </summary>
                [JsonProperty(PropertyName = "promotion_detail")]
                public string PromotionDetail { get; set; }

                /// <summary>
                /// C  银联单品营销 附加数据  参与单品营销优惠时返回
                /// </summary>
                [JsonProperty(PropertyName = "up_iss_addn_data")]
                public string UpIssAddnData { get; set; }

                /// <summary>
                /// C  银联优惠信息/出资方信息  参与单品营销优惠时返回
                /// </summary>
                [JsonProperty(PropertyName = "up_coupon_info")]
                public string UpCouponInfo { get; set; }

                /// <summary>
                /// C  出资方信息  数字货币中行返回示例说明：[{“fundchannel”:”BOC”,”amount”:”18”}]
                /// </summary>
                [JsonProperty(PropertyName = "trade_info")]
                public string TradeInfo { get; set; }
            }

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
