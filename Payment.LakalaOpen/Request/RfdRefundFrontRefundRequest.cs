/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundRequest.cs
* Created: 2026/11/6 15:37:43
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request
{
    /// <summary>
    /// 统一退货(新） 退货
    /// https://o.lakala.com/open/document/1826
    /// </summary>
    public class RfdRefundFrontRefundRequest : BaseRequest<RfdRefundFrontRefund, RfdRefundFrontRefundResponse>
    {

        [JsonIgnore]
        public override string Api => LakalaConstant.Url_RfdRefundFrontRefund;

        private RfdRefundFrontRefundRequest()
        {
            Data = new RfdRefundFrontRefund
            {
            };
        }

        public static RfdRefundFrontRefundRequest Create()
        {
            return new RfdRefundFrontRefundRequest();
        }
        public override void SetValue(LakalaOptionItem optionItem)
        {
            base.SetValue(optionItem);
            this.Data.MerchantNo = optionItem.MerchantNo;
            this.Data.TermNo = optionItem.TermNo;
        }
        public override bool Validate(out string msg)
        {
            var flag = base.Validate(out msg);

            StringBuilder sb = new StringBuilder(msg);

            if (string.IsNullOrWhiteSpace(Data.MerchantNo))
            {
                sb.Append("MerchantNo 为空；");
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(Data.TermNo))
            {
                sb.Append("TermNo 为空；");
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(Data.OutTradeNo))
            {
                sb.Append("OutTradeNo 为空；");
                flag = false;
            }
            if (Data.RefundAmount <= 0)
            {
                sb.Append("RefundAmount 必须大于0；");
                flag = false;
            }

            //origin_out_trade_no、origin_log_no、origin_trade_no至少一个必填（调用收银台下单接口拉起交易后发起退款时至少要传两个，同时存在时优先级顺序如下：origin_trade_no、origin_log_no、origin_out_trade_no
            if (string.IsNullOrWhiteSpace(Data.OriginLogNo) && string.IsNullOrWhiteSpace(Data.OriginTradeNo) && string.IsNullOrWhiteSpace(Data.OriginOutTradeNo))
            {
                sb.Append("OriginTradeNo 和 OriginLogNo 和 OriginOutTradeNo 不能全部为空；");
                flag = false;
            }

            msg = sb.ToString();

            return flag;
        }
    }
}
