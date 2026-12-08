/*
* ==============================================================================
*
* FileName: RefundProcessResult.cs
* Created: 2026/11/30 11:33:06
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.Services.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Views
{
    /// <summary>
    /// 退款处理结果
    /// </summary>
    public class RefundProcessResult
    {
        public RefundProcessResult() { }

        public RefundProcessResult(bool isOk, string message)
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
        /// 退款状态
        /// </summary>
        public RefundStatus? RefundStatus { get; set; }
    }
}
