/*
* ==============================================================================
*
* FileName: PayQueryResult.cs
* Created: 2026/11/30 11:29:00
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Views
{
    /// <summary>
    /// 查询结果
    /// </summary>
    public class PayQueryResult
    {
        public PayQueryResult() { }
        public PayQueryResult(bool isOk, string message)
        {
            IsOk = isOk;
            Message = message;
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsOk { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 商户请求流水号;对应支付记录的支付流水号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 渠道交易流水号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 渠道对账单流水号
        /// </summary>
        public string LogNo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeStatus { get; set; }

        /// <summary>
        /// 交易状态名称
        /// </summary>
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PaymentStatus? PaymentStatus { get; set; }

        /// <summary>
        /// 钱包类型
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// 钱包类型名称
        /// </summary>
        public string AccountTypeName { get; set; }

        /// <summary>
        /// 订单金额;单位分
        /// </summary>
        public long TotalAmount { get; set; }

        /// <summary>
        /// 交易完成时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

    }
}
