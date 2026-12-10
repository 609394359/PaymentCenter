/*
* ==============================================================================
*
* FileName: RefundQueryResult.cs
* Created: 2026/11/30 11:32:56
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Views
{
    /// <summary>
    /// 退款查询结果
    /// </summary>
    public class RefundQueryResult
    {
        public RefundQueryResult() { }
        public RefundQueryResult(bool isOk, string message)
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
        /// 是  商户请求流水号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundStatus? RefundStatus { get; set; }

        /// <summary>
        /// 账户类型
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// 账户类型名称
        /// </summary>
        public string AccountTypeName { get; set; }

        /// <summary>
        /// 退款交易流水号
        /// </summary>
        public string RfTradeNo { get; set; }

        /// <summary>
        /// 退款对账流水号
        /// </summary>
        public string RfLogNo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeStatus { get; set; }

        /// <summary>
        /// 交易状态描述
        /// </summary>
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public long RefundAmount { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 否  返回描述信息
        /// </summary>
        public string ChannelRetDesc { get; set; }
    }
}
