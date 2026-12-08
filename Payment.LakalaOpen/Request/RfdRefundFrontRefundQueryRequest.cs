/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundQueryRequest.cs
* Created: 2026/11/6 16:06:05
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
    /// 统一退货(新） 退货查询
    /// https://o.lakala.com/open/document/1827
    /// 说明：退货请求，收到响应之后，再发起退货查询。对于退货超时的情况，请30s之后再发起退货查询。
    /// </summary>
    public class RfdRefundFrontRefundQueryRequest : BaseRequest<RfdRefundFrontRefundQuery, RfdRefundFrontRefundQueryResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_RfdRefundFrontRefundQuery;

        private RfdRefundFrontRefundQueryRequest()
        {
            Data = new RfdRefundFrontRefundQuery
            {
            };
        }

        public static RfdRefundFrontRefundQueryRequest Create()
        {
            return new RfdRefundFrontRefundQueryRequest();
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

            if (string.IsNullOrWhiteSpace(Data.OutTradeNo) && string.IsNullOrWhiteSpace(Data.TradeNo))
            {
                sb.Append("OutTradeNo 和 TradeNo 不能全部为空；");
                flag = false;
            }

            msg = sb.ToString();

            return flag;
        }
    }
}
