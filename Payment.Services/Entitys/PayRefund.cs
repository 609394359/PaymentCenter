/*
* ==============================================================================
*
* FileName: PayRefund.cs
* Created: 2026/11/30 9:36:14
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Entitys
{
    /// <summary>在线退款流水 pay_refund</summary>
    [SugarTable("pay_refund", TableDescription = "在线退款流水")]
    public class PayRefund
    {
        /// <summary>
        /// 描述 : 主键 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "主键", Order = 0)]
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))] //JsonConverter的命名空间不要搞错了           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 描述 : 退款流水号;商户退款请求流水号 out_trade_no 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "退款流水号", Order = 0)]
        public string RefundNo { get; set; }

        /// <summary>
        /// 描述 : 支付记录id 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付记录id", Order = 0)]
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))] //JsonConverter的命名空间不要搞错了           
        public long PayId { get; set; }

        /// <summary>
        /// 描述 : 原支付流水号 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "原支付流水号", Order = 0)]
        public string PayNo { get; set; }

        /// <summary>
        /// 描述 : 业务单据类型;1配件订单 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "业务单据类型", Order = 0)]
        public int BizType { get; set; }

        /// <summary>
        /// 描述 : 业务单据id 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "业务单据id", Order = 0)]
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))] //JsonConverter的命名空间不要搞错了           
        public long BizId { get; set; }

        /// <summary>
        /// 描述 : 业务单据号;配件订单为订单号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "业务单据号", Order = 0)]
        public string BizNo { get; set; }

        /// <summary>
        /// 描述 : 支付渠道;1拉卡拉 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付渠道", Order = 0)]
        public int Channel { get; set; }

        /// <summary>
        /// 描述 : 商户号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "商户号", Order = 0)]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 描述 : 终端号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "终端号", Order = 0)]
        public string TermNo { get; set; }

        /// <summary>
        /// 描述 : 支付平台退款流水号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付平台支付流水号", Order = 0)]
        public string PayTradeNo { get; set; }

        /// <summary>
        /// 描述 : 支付平台退款对账号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付平台支付对账单号", Order = 0)]
        public string PayLogNo { get; set; }

        /// <summary>
        /// 描述 : 支付平台退款流水号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付平台退款流水号", Order = 0)]
        public string RfTradeNo { get; set; }

        /// <summary>
        /// 描述 : 支付平台退款对账号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付平台退款对账单号", Order = 0)]
        public string RfLogNo { get; set; }

        /// <summary>
        /// 描述 : 钱包类型;WECHAT 微信；ALIPAY 支付宝；UQRCODEPAY 银联 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "钱包类型", Order = 0)]
        public string AccountType { get; set; }

        /// <summary>
        /// 描述 : 钱包类型;WECHAT 微信；ALIPAY 支付宝；UQRCODEPAY 银联 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "钱包类型", Order = 0)]
        public string AccountTypeName { get; set; }

        /// <summary>
        /// 描述 : 退款金额 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "退款金额", Order = 0)]
        public decimal Amount { get; set; }

        /// <summary>
        /// 描述 : 退款状态;10退款中；20退款成功；30退款失败；40退款关闭 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "退款状态", Order = 0)]
        public int Status { get; set; }

        /// <summary>
        /// 描述 : 支付渠道退款状态 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道退款状态", Order = 0)]
        public string TradeStatus { get; set; }

        /// <summary>
        /// 描述 : 支付渠道退款状态描述 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道退款状态描述", Order = 0)]
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 描述 : 渠道返回的退款描述 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道返回的退款描述", Order = 0)]
        public string ChannelRetDesc { get; set; }

        /// <summary>
        /// 描述 : 退款时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "退款时间", Order = 0)]
        public DateTime? RefundTime { get; set; }

        /// <summary>
        /// 描述 : 退款原因 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "退款原因", Order = 0)]
        public string Reason { get; set; }

        /// <summary>
        /// 描述 : 备注 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "备注", Order = 0)]
        public string Remark { get; set; }

        /// <summary>
        /// 描述 : 通知地址 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "通知地址", Order = 0)]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 描述 : 通知时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "通知时间", Order = 0)]
        public DateTime? NotifyTime { get; set; }

        /// <summary>
        /// 描述 : 业务处理状态;0待处理；10处理成功；20处理失败；支付成功后由订阅者异步处理 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "业务处理状态", Order = 0)]
        public int HandleStatus { get; set; }

        /// <summary>
        /// 描述 : 业务处理时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "业务处理时间", Order = 0)]
        public DateTime? HandleTime { get; set; }

        /// <summary>
        /// 描述 : 发起Ip地址
        /// 空值 : True
        /// </summary>
        [Display(Name = "发起Ip地址", Order = 0)]
        public string ReqIp { get; set; }

        /// <summary>
        /// 描述 : 提交参数 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "提交参数", Order = 0)]
        public string ReqParamsJson { get; set; }

        /// <summary>
        /// 描述 : 接口返回参数 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "接口返回参数", Order = 0)]
        public string RespParamsJson { get; set; }

        /// <summary>
        /// 描述 : 异步通知参数 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "异步通知参数", Order = 0)]
        public string NotifyParamsJson { get; set; }

        /// <summary>
        /// 描述 : 创建人id 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "创建人id", Order = 0)]
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))] //JsonConverter的命名空间不要搞错了           
        public long CreateId { get; set; }

        /// <summary>
        /// 描述 : 创建人名称 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "创建人名称", Order = 0)]
        public string CreateName { get; set; }

        /// <summary>
        /// 描述 : 创建时间 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "创建时间", Order = 0)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 描述 : 修改人id 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "修改人id", Order = 0)]
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))] //JsonConverter的命名空间不要搞错了           
        public long? UpdateId { get; set; }

        /// <summary>
        /// 描述 : 修改人名称 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "修改人名称", Order = 0)]
        public string UpdateName { get; set; }

        /// <summary>
        /// 描述 : 修改时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "修改时间", Order = 0)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 描述 : 是否删除 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "是否删除", Order = 0)]
        public bool IsDeleted { get; set; }
    }
}
