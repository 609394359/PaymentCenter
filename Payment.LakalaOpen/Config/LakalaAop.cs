/*
* ==============================================================================
*
* FileName: LakalaAop.cs
* Created: 2026/10/30 16:51:04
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

namespace Payment.LakalaOpen.Config
{
    public static class LakalaAop
    {
        /// <summary>
        /// API 请求日志拦截
        /// </summary>
        public static Action<string> ApiRequestLog { get; set; } = null!;

        /// <summary>
        /// API 响应日志拦截
        /// </summary>
        public static Action<string> ApiResponseLog { get; set; } = null!;

        /// <summary>
        /// 异步通知日志拦截
        /// </summary>
        public static Action<string> NotifyLog { get; set; } = null!;
    }
}
