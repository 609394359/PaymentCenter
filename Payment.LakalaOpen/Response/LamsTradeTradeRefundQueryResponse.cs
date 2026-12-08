/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefundQueryResponse.cs
* Created: 2024/7/15 10:51:08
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
    /// 退货查询
    /// http://open.lakala.com/#/home/document/detail?id=206
    /// </summary>
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundQuery ")]
    public class LamsTradeTradeRefundQueryResponse
    {
        /// <summary>
        /// 是  退货列表  List
        /// </summary>
        [JsonProperty(PropertyName = "refund_list")]
        public List<Type.RefundInfo> RefundList { get; set; }

        public class Type
        {
            public class RefundInfo
            {
                /// <summary>
                /// 否  商户请求流水号  原退款交易商户请求流水号（扫码交易返回）
                /// </summary>
                [JsonProperty(PropertyName = "out_trade_no")]
                public string OutTradeNo { get; set; }

                /// <summary>
                /// 否  交易时间  交易时间yyyyMMddHHmmss
                /// </summary>
                [JsonProperty(PropertyName = "trade_time")]
                public string TradeTime { get; set; }

                /// <summary>
                /// 是  交易状态  INIT-初始化；CREATE-下单成功；SUCCESS-交易成功；FAIL-交易失败；DEAL-交易处理中；UNKNOWN-未知状态；CLOSE-订单关闭；REVOKED-撤销；REVERSE-冲正
                /// </summary>
                [JsonProperty(PropertyName = "trade_state")]
                public string TradeState { get; set; }

                /// <summary>
                /// 交易状态
                /// </summary>
                public TradeStatusLabsTtrans? TradeStateEnum=> TradeState.ToEnum<TradeStatusLabsTtrans>();

                /// <summary>
                /// 否  拉卡拉商户订单号  拉卡拉生成的交易流水
                /// </summary>
                [JsonProperty(PropertyName = "trade_no")]
                public string TradeNo { get; set; }

                /// <summary>
                /// 是  拉卡拉对账单流水号  拉卡拉生成的对账单流水号（新增）
                /// </summary>
                [JsonProperty(PropertyName = "log_no")]
                public string LogNo { get; set; }

                /// <summary>
                /// 否  交易金额
                /// </summary>
                [JsonProperty(PropertyName = "refund_amount")]
                public string RefundAmount { get; set; }

                /// <summary>
                /// 否  支付方式  00 借记卡；01 贷记卡；02 准贷记卡；银行卡交易返回
                /// </summary>
                [JsonProperty(PropertyName = "pay_mode")]
                public string PayMode { get; set; }

                /// <summary>
                /// 否  卡号  脱敏卡号，前六后四，中间用*替换；银行卡交易返回
                /// </summary>
                [JsonProperty(PropertyName = "crd_no")]
                public string CrdNo { get; set; }

                /// <summary>
                /// 否  钱包类型  微信：WECHAT；支付宝：ALIPAY；银联：UNION；翼支付: BESTPAY；苏宁易付宝: SUNING；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "account_type")]
                public string AccountType { get; set; }

                /// <summary>
                /// 钱包类型
                /// </summary>
                public AccountType? AccountTypeEnum => AccountType.ToEnum<AccountType>();

                /// <summary>
                /// C  用户标识  用户在商户appid下的唯一标识；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "open_id")]
                public string OpenId { get; set; }

                /// <summary>
                /// C  用户子标识  用户在商户appid下的唯一标识；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "sub_open_id")]
                public string SubOpenId { get; set; }

                /// <summary>
                /// C  付款银行
                /// </summary>
                [JsonProperty(PropertyName = "bank_type")]
                public string BankType { get; set; }

                /// <summary>
                /// C  付款人实付金额  付款人实付金额，单位分；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "payer_amount")]
                public long? PayerAmount { get; set; }

                /// <summary>
                /// C  账户端结算金额  账户端应结订单金额，单位分；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "acc_settle_amount")]
                public long? AccSettleAmount { get; set; }

                /// <summary>
                /// C  商户侧优惠金额（账户端）  商户优惠金额，单位分；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "acc_mdiscount_amount")]
                public long? AccMdiscountAmount { get; set; }

                /// <summary>
                /// C  账户端优惠金额  拉卡拉优惠金额，；扫码交易返回
                /// </summary>
                [JsonProperty(PropertyName = "acc_discount_amount")]
                public long? AccDiscountAmount { get; set; }
            }
        }
    }
}
