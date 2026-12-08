/*
* ==============================================================================
*
* FileName: PayPayment.cs
* Created: 2026/11/30 9:36:02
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
    /// <summary>在线支付流水表 pay_payment</summary>
    [SugarTable("pay_payment", TableDescription = "在线支付流水")]
    public class PayPayment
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
        /// 描述 : 业务单据号 
        /// 空值 : False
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
        /// 描述 : 支付流水号;商户请求流水号 out_trade_no，同一单据重复发起支付时递增 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付流水号", Order = 0)]
        public string PayNo { get; set; }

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
        /// 描述 : 交易类型;NATIVE 主扫；JSAPI 小程序 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "交易类型", Order = 0)]
        public string TransType { get; set; }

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
        /// 描述 : 收银台支付订单号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "收银台支付订单号", Order = 0)]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// 描述 : 支付渠道交易流水号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道交易流水号", Order = 0)]
        public string TradeNo { get; set; }

        /// <summary>
        /// 描述 : 支付渠道对账单流水号 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道对账单流水号", Order = 0)]
        public string LogNo { get; set; }

        /// <summary>
        /// 描述 : 支付金额 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付金额", Order = 0)]
        public decimal Amount { get; set; }

        /// <summary>
        /// 描述 : 已退款金额 
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "已退款金额", Order = 0)]
        public decimal RefundAmount { get; set; }

        /// <summary>
        /// 描述 : 支付状态
        /// 空值 : False
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付状态", Order = 0)]
        public int Status { get; set; }

        /// <summary>
        /// 描述 : 支付渠道交易状态 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道交易状态", Order = 0)]
        public string TradeStatus { get; set; }

        /// <summary>
        /// 描述 : 渠道交易状态描述 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "渠道交易状态描述", Order = 0)]
        public string TradeStatusDesc { get; set; }

        /// <summary>
        /// 描述 : 异步通知地址 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "异步通知地址", Order = 0)]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 描述 : 支付时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付时间", Order = 0)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 描述 : 支付过期时间 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "支付过期时间", Order = 0)]
        public DateTime? ExpireTime { get; set; }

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
        /// 描述 : 备注 
        /// 空值 : True
        /// 默认 : 
        /// </summary>
        [Display(Name = "备注", Order = 0)]
        public string Remark { get; set; }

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
