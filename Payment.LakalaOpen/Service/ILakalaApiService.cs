using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Notify;
using Payment.LakalaOpen.Request;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Service
{

    public interface ILakalaApiService
    {
        /// <summary>
        /// 发起请求
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="optionKey"></param>
        /// <returns></returns>
        Task<TRes> Request<TReq, TRes>(BaseRequest<TReq, TRes> request, string optionKey = "default");

        /// <summary>
        /// 发起请求
        /// </summary>
        /// <typeparam name="TReq"></typeparam>
        /// <typeparam name="TRes"></typeparam>
        /// <param name="request"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        /// <exception cref="LakalaException"></exception>
        Task<TRes> Request<TReq, TRes>(BaseRequest<TReq, TRes> request, LakalaOptionItem optionItem);



        /// <summary>
        /// 收银台异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        Task<CcssCounterOrderNotify> NotifyCcssCounterOrder(HttpRequest httpRequest, string optionKey = "default");

        /// <summary>
        /// 收银台异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        Task<CcssCounterOrderNotify> NotifyCcssCounterOrder(HttpRequest httpRequest, LakalaOptionItem optionItem);

        /// <summary>
        /// 聚合扫码异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        Task<LabsTtransNotify> NotifyLabsTtrans(HttpRequest httpRequest, string optionKey = "default");

        /// <summary>
        /// 聚合扫码异步通知解析
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        Task<LabsTtransNotify> NotifyLabsTtrans(HttpRequest httpRequest, LakalaOptionItem optionItem);

        /// <summary>
        /// 统一退货(新） 结果通知
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        Task<RfdRefundFrontRefundNotify> NotifyRfdRefundFrontRefund(HttpRequest httpRequest, string optionKey = "default");

        /// <summary>
        /// 统一退货(新） 结果通知
        /// </summary>
        /// <param name="httpRequest"></param>
        /// <param name="optionItem"></param>
        /// <returns></returns>
        Task<RfdRefundFrontRefundNotify> NotifyRfdRefundFrontRefund(HttpRequest httpRequest, LakalaOptionItem optionItem);

        /// <summary>
        /// 异步通知解析
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        Task<T> Notify<T>(HttpRequest httpRequest, string optionKey = "default") where T : class;

        /// <summary>
        /// 异步通知解析
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        Task<T> Notify<T>(HttpRequest httpRequest, LakalaOptionItem optionItem) where T : class;

        /// <summary>
        /// 获取异步通知接口返回数据内容
        /// </summary>
        /// <param name="isOk"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        object GetNotifyResponse(bool isOk = true, string message = "执行成功");
    }
}
