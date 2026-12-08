/*
* ==============================================================================
*
* FileName: HttpUtility.cs
* Created: 2024/7/9 18:09:19
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Request;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Utilities
{
    internal class HttpUtility
    {
        /// <summary>
        /// post请求
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <param name="header"></param>
        /// <returns></returns>
        public static HttpResponseMessage Post(string url, string body, Dictionary<string, string> header)
        {
            var client = new HttpClient();

            header = header ?? new Dictionary<string, string>();
            foreach (var item in header)
            {
                client.DefaultRequestHeaders.Add(item.Key, item.Value);
            }

            var content = new StringContent(body, null, "application/json");

            var response = client.PostAsync(url, content).Result;

            return response;
        }

        public static HttpResponseMessage Http(string url, string body, Dictionary<string, string> header)
        {
            var client = new HttpClient();

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            foreach (var item in header)
            {
                request.Headers.Add(item.Key, item.Value);
            }

            var content = new StringContent(body, null, "application/json");
            request.Content = content;
            var response = client.SendAsync(request).Result;
            return response;
        }


        public static async Task<HttpResponseMessage> HttpPost(HttpClient client, string url, string body, Dictionary<string, string> header)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            foreach (var item in header)
            {
                request.Headers.Add(item.Key, item.Value);
            }

            var content = new StringContent(body, null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            return response;
        }
    }
}
