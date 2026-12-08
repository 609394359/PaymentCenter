/*
* ==============================================================================
*
* FileName: PayBaseResult.cs
* Created: 2026/11/30 11:08:45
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
    /// 支付接口返回结果基类
    /// </summary>
    public class PayResult
    {
        public PayResult() { }

        public PayResult(bool isOk, string message)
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
        /// 支付参数
        /// </summary>
        public object Data { get; set; }
    }

}
