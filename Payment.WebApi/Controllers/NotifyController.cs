using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Payment.LakalaOpen.Notify;
using Payment.LakalaOpen;
using System.Reflection;
using System.Text;
using Payment.Services.Interfaces;
using Payment.Services.Enum;

namespace Payment.WebApi.Controllers
{
    public class NotifyController : Controller
    {
        private readonly IPayService _payService;

        public NotifyController(IPayService payService)
        {
            _payService = payService;
        }

        /// <summary>
        /// 拉卡拉聚合扫码交易通知;支付成功后的业务处理由订阅者异步执行
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/open/[controller]/[action]/{id?}")]
        public async Task<ActionResult<object>> LabsTtrans([FromRoute] string id)
        {
            var merchantNo = id;

            var result = await _payService.Notify(new Services.Dtos.PayNotifyDto { 
                HttpRequest = Request,
                MerchantNo = merchantNo,
                IsPay = true,
                Channel = PayChannel.拉卡拉聚合正扫
            });

            return new JsonResult(result.Data);
        }


        /// <summary>
        /// 拉卡拉聚合收银台交易通知;支付成功后的业务处理由订阅者异步执行
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/open/[controller]/[action]/{id?}")]
        public async Task<ActionResult<object>> CcssCounterOrder([FromRoute] string id)
        {
            var merchantNo = id;

            var result = await _payService.Notify(new Services.Dtos.PayNotifyDto
            {
                HttpRequest = Request,
                MerchantNo = merchantNo,
                IsPay = true,
                Channel = PayChannel.拉卡拉收银台
            });

            return new JsonResult(result.Data);
        }

        /// <summary>
        /// 退货通知接口;退款终态由通知驱动回写
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/open/[controller]/[action]/{id?}")]
        public async Task<ActionResult<object>> RfdRefundFrontRefund([FromRoute] string id)
        {

            var merchantNo = id;

            var result = await _payService.Notify(new Services.Dtos.PayNotifyDto
            {
                HttpRequest = Request,
                MerchantNo = merchantNo,
                IsPay = false,
                Channel = PayChannel.拉卡拉收银台
            });

            return new JsonResult(result.Data);
        }
    }
}
