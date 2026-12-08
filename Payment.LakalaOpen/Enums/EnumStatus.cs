/*
* ==============================================================================
*
* FileName: EnumStatus.cs
* Created: 2024/7/12 9:56:05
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

namespace Payment.LakalaOpen.Enums
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum OrderStatus
    {
        待支付 = 0,
        支付中 = 1,
        支付成功 = 2,
        支付失败 = 3,
        已过期 = 4,
        已取消 = 5,
        部分退款或者全部退款 = 6,
        订单已关闭 = 7,
    }

    /// <summary>
    /// 收银台订单 支付状态
    /// </summary>
    public enum TradeStatusCcssCounterOrder
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Text("成功")]
        S,

        /// <summary>
        /// 失败
        /// </summary>
        [Text("失败")]
        F,

        /// <summary>
        /// 被冲正
        /// </summary>
        [Text("被冲正")]
        C,

        /// <summary>
        /// 预记状态
        /// </summary>
        [Text("预记状态")]
        U,

        /// <summary>
        /// 发送失败
        /// </summary>
        [Text("发送失败")]
        X,

        /// <summary>
        /// 发送超时
        /// </summary>
        [Text("发送超时")]
        T,

        /// <summary>
        /// 处理中
        /// </summary>
        [Text("处理中")]
        P,
    }

    /// <summary>
    /// 聚合扫码 交易状态
    /// </summary>
    public enum TradeStatusLabsTtrans
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Text("初始化")]
        INIT,

        /// <summary>
        /// 下单成功
        /// </summary>
        [Text("下单成功")]
        CREATE,

        /// <summary>
        /// 交易成功
        /// </summary>
        [Text("交易成功")]
        SUCCESS,

        /// <summary>
        /// 交易失败
        /// </summary>
        [Text("交易失败")]
        FAIL,

        /// <summary>
        /// 交易处理中
        /// </summary>
        [Text("交易处理中")]
        DEAL,

        /// <summary>
        /// 未知状态
        /// </summary>
        [Text("未知状态")]
        UNKNOWN,

        /// <summary>
        /// 订单关闭
        /// </summary>
        [Text("订单关闭")]
        CLOSE,

        /// <summary>
        /// 部分退款
        /// </summary>
        [Text("部分退款")]
        PART_REFUND,

        /// <summary>
        /// 全部退款
        /// </summary>
        [Text("全部退款")]
        REFUND,

        /// <summary>
        /// 订单撤销
        /// </summary>
        [Text("订单撤销")]
        REVOKED,

        /// <summary>
        /// 冲正
        /// </summary>
        [Text("冲正")]
        REVERSE,
    }
}
