/*
* ==============================================================================
*
* FileName: PayProcessResult.cs
* Created: 2026/11/30 11:28:37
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

namespace Payment.Services.Views
{
    /// <summary>
    /// 支付处理结果
    /// </summary>
    public class PayProcessResult
    {
        public PayProcessResult() { }
        public PayProcessResult(bool isOk, string message)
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
    }
}
