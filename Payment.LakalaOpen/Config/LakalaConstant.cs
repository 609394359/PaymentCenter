/*
* ==============================================================================
*
* FileName: LKLConstant.cs
* Created: 2024/7/9 14:27:02
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Config
{
    /// <summary>
    /// 常量
    /// </summary>
    public static class LakalaConstant
    {
        /// <summary>
        /// 聚合主扫Url
        /// </summary>
        public const string Url_LabsTtransPreorder = "/api/v3/labs/trans/preorder";

        /// <summary>
        /// 聚合扫码-交易查询Url
        /// </summary>
        public const string Url_LabsQuery = "/api/v3/labs/query/tradequery";

        /// <summary>
        /// 聚合扫码-关单Url
        /// </summary>
        public const string Url_LabsRelationClose = "/api/v3/labs/relation/close";

        /// <summary>
        /// 聚合扫码-退款交易Url
        /// </summary>
        public const string Url_LabsRelationRefund = "/api/v3/labs/relation/refund";

        /// <summary>
        /// 收银台订单创建Url
        /// </summary>
        public const string Url_CcssCounterOrderSpecialCreate = "/api/v3/ccss/counter/order/special_create";

        /// <summary>
        /// 收银台订单查询Url
        /// </summary>
        public const string Url_CcssCounterOrderQuery = "/api/v3/ccss/counter/order/query";

        /// <summary>
        /// 收银台订单关单Url
        /// </summary>
        public const string Url_CcssCounterOrderClose = "/api/v3/ccss/counter/order/close";

        /// <summary>
        /// 统一退货Url
        /// </summary>
        public const string Url_LamsTradeTradeRefund = "/api/v3/lams/trade/trade_refund";

        /// <summary>
        /// 统一退货查询Url
        /// </summary>
        public const string Url_LamsTradeTradeRefundQuery = "/api/v3/lams/trade/trade_refund_query";


        /// <summary>
        /// 统一退货(新）- 退货 Url
        /// </summary>
        public const string Url_RfdRefundFrontRefund = "/api/v3/rfd/refund_front/refund";

        /// <summary>
        /// 统一退货(新）- 退货查询 Url
        /// </summary>
        public const string Url_RfdRefundFrontRefundQuery = "/api/v3/rfd/refund_front/refund_query";



        /// <summary>
        /// 公共响应参数 成功状态码  成功、交易结束（下单完成、支付成功、退款成功、撤销成功、关单成功、查询成功等）
        /// http://open.lakala.com/#/home/document/detail?id=176
        /// </summary>
        public const string PublicCodeSuccess = "BBS00000";
    }
}
