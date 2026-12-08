/*
* ==============================================================================
*
* FileName: LakalaApiService.cs
* Created: 2026/10/30 14:47:29
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Notify;
using Payment.LakalaOpen.Request;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Service
{
    public class LakalaApiService : ILakalaApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly LakalaOption _option;
        private readonly ILogger<LakalaApiService> _logger;

        public LakalaApiService(IHttpClientFactory httpClientFactory, LakalaOption option, ILogger<LakalaApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _option = option;
            _logger = logger;
        }

        /// <summary>
        /// 发起请求
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="optionKey"></param>
        /// <returns></returns>
        public async Task<TRes> Request<TReq, TRes>(BaseRequest<TReq, TRes> request, string optionKey = "default")
        {
            var optionItem = _option.GetItem(optionKey);
            return await Request<TReq, TRes>(request, optionItem);
        }

        /// <summary>
        /// 发起请求
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        /// <exception cref="LakalaException"></exception>
        public async Task<TRes> Request<TReq, TRes>(BaseRequest<TReq, TRes> request, LakalaOptionItem optionItem)
        {
            //设置请求必要
            request.SetValue(optionItem);

            //校验
            if (!request.Validate(out string msg))
            {
                throw new LakalaException(msg, "DD5000");
            }

            //序列化请求内容
            var body = JsonUtility.Serialize(request);
            //获取请求头
            var header = await GetHeader(request, body, optionItem);
            //获取请求地址
            var url = GetUrl(request, optionItem);

            //请求AOP
            var logInfo = new ApiLogInfo() { Api = request.Api, ReqBody = body, ReqHeader = header };
            LakalaAop.ApiRequestLog?.Invoke(JsonUtility.Serialize(logInfo));

            //创建httpClient
            var client = _httpClientFactory.CreateClient("LakalaApi");
            //发起请求
            var response = await HttpUtility.HttpPost(client, url, body, header);
            //校验响应
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                //响应AOP
                logInfo.Message = $"StatusCode:{(int)response.StatusCode}; ReasonPhrase:{response.ReasonPhrase}";
                LakalaAop.ApiResponseLog?.Invoke(JsonUtility.Serialize(logInfo));
                //请求失败
                throw new LakalaException($"StatusCode:{(int)response.StatusCode}; ReasonPhrase:{response.ReasonPhrase}", "DD90002");
            }

            //报文
            var resBody = await response.Content.ReadAsStringAsync();

            //验签
            await VerifyResponse(response, resBody, optionItem, logInfo);

            //反序列化
            var resData = JsonUtility.DeserializeObject<LakalaResponse<TRes>>(resBody);

            CheckResponse(resData);

            return resData.Data;
        }

        /// <summary>
        /// 收银台异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public async Task<CcssCounterOrderNotify> NotifyCcssCounterOrder(HttpRequest httpRequest, string optionKey = "default")
        {
            return await Notify<CcssCounterOrderNotify>(httpRequest, optionKey);
        }

        /// <summary>
        /// 收银台异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        public async Task<CcssCounterOrderNotify> NotifyCcssCounterOrder(HttpRequest httpRequest, LakalaOptionItem optionItem)
        {
            return await Notify<CcssCounterOrderNotify>(httpRequest, optionItem);
        }

        /// <summary>
        /// 聚合扫码异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public async Task<LabsTtransNotify> NotifyLabsTtrans(HttpRequest httpRequest, string optionKey = "default")
        {
            return await Notify<LabsTtransNotify>(httpRequest, optionKey);
        }

        /// <summary>
        /// 聚合扫码异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        public async Task<LabsTtransNotify> NotifyLabsTtrans(HttpRequest httpRequest, LakalaOptionItem optionItem)
        {
            return await Notify<LabsTtransNotify>(httpRequest, optionItem);
        }

        /// <summary>
        /// 统一退货(新） 结果通知
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public async Task<RfdRefundFrontRefundNotify> NotifyRfdRefundFrontRefund(HttpRequest httpRequest, string optionKey = "default")
        {
            return await Notify<RfdRefundFrontRefundNotify>(httpRequest, optionKey);
        }

        /// <summary>
        /// 统一退货(新） 结果通知
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        public async Task<RfdRefundFrontRefundNotify> NotifyRfdRefundFrontRefund(HttpRequest httpRequest, LakalaOptionItem optionItem)
        {
            return await Notify<RfdRefundFrontRefundNotify>(httpRequest, optionItem);
        }

        /// <summary>
        /// 异步通知解析
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public async Task<T> Notify<T>(HttpRequest httpRequest, string optionKey = "default") where T : class
        {
            var optionItem = _option.GetItem(optionKey);
            return await Notify<T>(httpRequest, optionItem);
        }
        /// <summary>
        /// 异步通知解析
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public async Task<T> Notify<T>(HttpRequest httpRequest, LakalaOptionItem optionItem) where T : class
        {
            var authorization = httpRequest.Headers["Authorization"];
            //获取body
            string body = GetBody(httpRequest);

            //解析
            var data = JsonUtility.DeserializeObject<T>(body);

            //解析auth
            var auth = SignUtility.GetAuthorization(httpRequest.Headers["Authorization"]);
            if (auth == null)
            {
                //日志AOP
                LakalaAop.NotifyLog?.Invoke(JsonUtility.Serialize(new { authorization, body, optionItem.Appid, ex = "Authorization 解析失败" }));

                throw new LakalaException($"Notify Authorization 解析失败 [{httpRequest.Headers["Authorization"]}]", "500");
            }

            //验签
            await VerifyNotify(auth, body, optionItem);

            return data;
        }

        /// <summary>
        /// 获取异步通知接口返回数据内容
        /// </summary>
        /// <param name="isOk"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public object GetNotifyResponse(bool isOk = true, string message = "执行成功")
        {
            return new { code = isOk ? "SUCCESS" : "FAIL", message = message };
        }

        #region 私钥方法

        /// <summary>
        /// 获取请求头内容
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        private async Task<Dictionary<string, string>> GetHeader<TReq, TRes>(BaseRequest<TReq, TRes> request, string body, LakalaOptionItem optionItem)
        {
            Dictionary<string, string> header = new Dictionary<string, string>();
            //获取authorization
            var authorization = await SignUtility.GetAuthorization(body, request.TimeStamp, request.NonceStr, optionItem);
            header.Add("Authorization", authorization);

            return header;
        }

        /// <summary>
        /// 获取请求地址
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        private string GetUrl<TReq, TRes>(BaseRequest<TReq, TRes> request, LakalaOptionItem optionItem)
        {
            var domainName = optionItem.IsTest ? "https://test.wsmsd.cn/sit" : "https://s2.lakala.com";
            return $"{domainName}{request.Api}";
        }

        /// <summary>
        /// 返回数据验签
        /// </summary>
        /// <param name="response"></param>
        /// <param name="body"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        /// <exception cref="LakalaException"></exception>
        private async Task VerifyResponse(HttpResponseMessage response, string body, LakalaOptionItem optionItem, ApiLogInfo logInfo)
        {
            string appid = response.Headers.GetValues("Lklapi-Appid").FirstOrDefault();
            string serial = response.Headers.GetValues("Lklapi-Serial").FirstOrDefault();
            string timestamp = response.Headers.GetValues("Lklapi-Timestamp").FirstOrDefault();
            string nonce = response.Headers.GetValues("Lklapi-Nonce").FirstOrDefault();
            string signature = response.Headers.GetValues("Lklapi-Signature").FirstOrDefault();

            bool verify = false;
            string msg = string.Empty;
            try
            {
                //验签
                verify = SignUtility.Verify(body, timestamp, nonce, optionItem.Appid, serial, signature, await optionItem.GetPublicCer());

            }
            catch (Exception ex)
            {
                msg = ex.Message;
                verify = false;
            }

            //响应AOP
            logInfo.RespBody = body;
            logInfo.RespHeader = response.Headers.ToDictionary(m => m.Key, m => m.Value.FirstOrDefault());
            logInfo.RespVerify = verify;
            logInfo.Message = msg;
            LakalaAop.ApiResponseLog?.Invoke(JsonUtility.Serialize(logInfo));

            if (!verify)
            {
                throw new LakalaException("API请求响应数据验券失败", "DD90001");
            }
        }


        /// <summary>
        /// 异步通知数据验签
        /// </summary>
        /// <param name="response"></param>
        /// <param name="body"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        /// <exception cref="LakalaException"></exception>
        private async Task VerifyNotify(AuthorizationData auth, string body, LakalaOptionItem optionItem)
        {
            bool verify = false;
            string msg = string.Empty;
            try
            {
                //验签

                verify = SignUtility.Verify(body, auth.Timestamp, auth.NonceStr, auth.Signature, await optionItem.GetPublicCer());

            }
            catch (Exception ex)
            {
                msg = ex.Message;
                verify = false;
            }

            //日志AOP
            LakalaAop.NotifyLog?.Invoke(JsonUtility.Serialize(new { auth, body, optionItem.Appid, verify, ex = msg }));

            if (!verify)
            {
                throw new LakalaException("拉卡拉服务器异步通知数据验券失败", "DD90001");
            }
        }

        /// <summary>
        /// 获取请求的body
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        private string GetBody(HttpRequest httpRequest)
        {
            //获取body
            string respBody = string.Empty;
            httpRequest.EnableBuffering();
            using (StreamReader reader = new StreamReader(httpRequest.Body))
            {
                //获取
                respBody = reader.ReadToEnd();
                httpRequest.Body.Position = 0;
            }
            return respBody;
        }


        /// <summary>
        /// 检查响应结果，失败时抛出异常
        /// </summary>
        private void CheckResponse<T>(LakalaResponse<T> response)
        {
            if (response == null)
            {
                throw new LakalaException("拉卡拉 API 返回数据为空");
            }

            // 检查 extra 层错误
            if (!response.IsSuccess)
            {
                _logger.LogError($"拉卡拉 API 错误 [extra]: error_code={response.Code}, " +
                                 $"description={response.Msg} ");
                throw new LakalaException(
                    $"拉卡拉API错误：{response.Code}, " +
                    $"原因：{response.Msg}", response.Code);
            }
        }

        #endregion
    }

    public class ApiLogInfo
    {
        /// <summary>
        /// 请求接口
        /// </summary>
        public string Api { get; set; }

        /// <summary>
        /// 请求报文
        /// </summary>
        public string ReqBody { get; set; }

        /// <summary>
        /// 请求头
        /// </summary>
        public Dictionary<string, string> ReqHeader { get; set; }

        /// <summary>
        /// 响应报文
        /// </summary>
        public string RespBody { get; set; }

        /// <summary>
        /// 响应头
        /// </summary>
        public Dictionary<string, string> RespHeader { get; set; }

        /// <summary>
        /// 响应验签结果
        /// </summary>
        public bool? RespVerify { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Message { get; set; }
    }
}
