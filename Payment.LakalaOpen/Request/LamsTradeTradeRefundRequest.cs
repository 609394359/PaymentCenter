/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefundRequest.cs
* Created: 2024/7/13 18:22:44
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Response;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request
{
    /// <summary>
    /// 统一退货
    /// http://open.lakala.com/#/home/document/detail?id=549
    /// </summary>
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundRequest ")]
    public class LamsTradeTradeRefundRequest:BaseRequest<LamsTradeTradeRefund, LamsTradeTradeRefundResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LamsTradeTradeRefund;

        private LamsTradeTradeRefundRequest()
        {
            Data = new LamsTradeTradeRefund
            {
            };
        }

        public static LamsTradeTradeRefundRequest Create()
        {
            return new LamsTradeTradeRefundRequest();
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
            if (Data.RefundAmount<=0)
            {
                sb.Append("RefundAmount 必须大于0；");
                flag = false;
            }

            if (string.IsNullOrWhiteSpace(Data.OriginLogNo) && string.IsNullOrWhiteSpace(Data.OriginTradeNo))
            {
                sb.Append("OriginTradeNo 和 OriginLogNo 不能全部为空；");
                flag = false;
            }

            msg = sb.ToString();

            return flag;
        }
    }
}
