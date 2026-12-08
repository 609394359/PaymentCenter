/*
* ==============================================================================
*
* FileName: Setup.cs
* Created: 2026/10/30 15:40:43
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen
{
    /// <summary>
    /// 添加拉卡拉支付服务
    /// </summary>
    public static class LakalaSetup
    {

        /// <summary>
        /// 添加拉卡拉支付服务
        /// </summary>
        /// <param name="service"></param>
        /// <param name="option">配置项</param>
        public static void AddLakala(this IServiceCollection service, Action<LakalaOption> action)
        {
            service.AddHttpClient("LakalaApi");

            LakalaOption option = new LakalaOption();
            if (action != null)
            {
                action.Invoke(option);
            }
            service.AddSingleton(option);

            service.AddScoped<ILakalaApiService, LakalaApiService>();
        }
    }
}
