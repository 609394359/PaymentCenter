/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefundQueryRequest.cs
* Created: 2024/7/15 10:51:29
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
    /// 退货查询
    /// http://open.lakala.com/#/home/document/detail?id=206
    /// </summary>
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundQueryRequest ")]
    public class LamsTradeTradeRefundQueryRequest:BaseRequest<LamsTradeTradeRefundQuery, LamsTradeTradeRefundQueryResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LamsTradeTradeRefund;

        private LamsTradeTradeRefundQueryRequest()
        {
            Data = new LamsTradeTradeRefundQuery
            {
            };
        }

        public static LamsTradeTradeRefundQueryRequest Create()
        {
            return new LamsTradeTradeRefundQueryRequest();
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
            
            if (string.IsNullOrWhiteSpace(Data.OriginOutTradeNo) && string.IsNullOrWhiteSpace(Data.OriginTradeRefNo))
            {
                sb.Append("OriginOutTradeNo 和 OriginTradeRefNo 不能全部为空；");
                flag = false;
            }

            msg = sb.ToString();

            return flag;
        }
    }
}
