/*
* ==============================================================================
*
* FileName: PayNotifyResult.cs
* Created: 2026/12/1 10:13:02
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Views
{
    /// <summary>
    /// 异步通知结果
    /// </summary>
    public class PayNotifyResult
    {
        public PayNotifyResult() { }

        public PayNotifyResult(bool isOk, string message)
        {
            IsOk = isOk;
            Message = message;
        }

        // <summary>
        /// 是否成功
        /// </summary>
        public bool IsOk { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 接口返回参数
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// 退款参数
        /// </summary>
        public RefundProcessDto RefundProcessDto { get; set; }

        /// <summary>
        /// 支付参数
        /// </summary>
        public PayProcessDto PayProcessDto { get; set; }
    }
}
