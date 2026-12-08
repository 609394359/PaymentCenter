/*
* ==============================================================================
*
* FileName: PayEnum.cs
* Created: 2026/11/30 9:42:31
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

namespace Payment.Services.Enum
{
    /// <summary>
    /// 支付渠道
    /// </summary>
    public enum BizType
    {
        充值 = 1,
        商城 = 2,
    }

    /// <summary>
    /// 支付渠道
    /// </summary>
    public enum PayChannel
    {
        拉卡拉收银台 = 1,
        拉卡拉聚合正扫 = 2,
    }

    /// <summary>
    /// 支付记录状态
    /// </summary>
    public enum PaymentStatus
    {
        待支付 = 10,
        支付中 = 20,
        已支付 = 30,
        支付失败 = 40,
        已关闭 = 50,
        部分退款 = 60,
        已退款 = 70,
    }

    /// <summary>
    /// 退款记录状态
    /// </summary>
    public enum RefundStatus
    {
        待提交 = 0,
        退款中 = 10,
        退款成功 = 20,
        退款失败 = 30,
    }

    /// <summary>
    /// 业务处理状态
    /// </summary>
    public enum PayHandleStatus
    {
        待处理 = 0,
        处理成功 = 10,
        处理失败 = 20,
    }

    /// <summary>
    /// 支付扩展信息类型
    /// </summary>
    public enum PayExtendType
    {
        支付 = 0,
        退款 = 1,
    }
}
