/*
* ==============================================================================
*
* FileName: PayHandlerResult.cs
* Created: 2026/12/1 15:35:53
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
    public class PayHandlerResult
    {
        public PayHandlerResult() { }

        public PayHandlerResult(bool isOk, string message)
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
    }
}
