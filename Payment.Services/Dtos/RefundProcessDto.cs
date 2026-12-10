/*
* ==============================================================================
*
* FileName: RefundProcessDto.cs
* Created: 2026/11/30 11:32:31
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

namespace Payment.Services.Dtos
{
    /// <summary>
    /// 退款处理
    /// </summary>
    public class RefundProcessDto
    {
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
        /// 账户类型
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
        /// 退款金额，单位分
        /// </summary>
        public long RefundAmount { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 描述 : 渠道返回的退款描述 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道返回的退款描述", Order = 0)]
        public string ChannelRetDesc { get; set; }
    }
}
