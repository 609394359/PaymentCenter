/*
* ==============================================================================
*
* FileName: EnumType.cs
* Created: 2024/7/12 9:55:54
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
    /// 钱包类型
    /// </summary>
    public enum AccountType
    {
        /// <summary>
        /// 微信
        /// </summary>
        [Text("微信")]
        WECHAT,

        /// <summary>
        /// 支付宝
        /// </summary>
        [Text("支付宝")]
        ALIPAY,

        /// <summary>
        /// 银联
        /// </summary>
        [Text("银联")]
        UQRCODEPAY,

        /// <summary>
        /// 银联
        /// </summary>
        [Text("银联")]
        UNION,

        /// <summary>
        /// 翼支付
        /// </summary>
        [Text("翼支付")]
        BESTPAY,

        /// <summary>
        /// 苏宁易付宝
        /// </summary>
        [Text("苏宁易付宝")]
        SUNING,

        /// <summary>
        /// 拉卡拉支付账户
        /// </summary>
        [Text("拉卡拉支付账户")]
        LKLACC,

        /// <summary>
        /// 网联小钱包
        /// </summary>
        [Text("网联小钱包")]
        NUCSPAY,
    }

    /// <summary>
    /// 接入方式
    /// </summary>
    public enum TransType
    {
        /// <summary>
        /// ALIPAY，云闪付支持
        /// </summary>
        NATIVE = 41,

        /// <summary>
        /// 微信公众号支付，支付宝服务窗支付，银联JS支付，翼支付JS支付、拉卡拉钱包支付
        /// </summary>
        JSAPI = 51,

        /// <summary>
        /// 微信小程序支付
        /// </summary>
        WECHATOPEN = 71
    }

    /// <summary>
    /// 支付业务类型
    /// </summary>
    public enum BusiType
    {
        /// <summary>
        /// 银行卡
        /// </summary>
        [Text("银行卡")]
        UPCARD,
        /// <summary>
        /// 扫码支付
        /// </summary>
        [Text("扫码支付")]
        SCPAY,
        /// <summary>
        /// 数币支付
        /// </summary>
        [Text("数币支付")]
        DCPAY,
        /// <summary>
        /// 线上支付
        /// </summary>
        [Text("线上支付")]
        ONLINE,

    }
}
