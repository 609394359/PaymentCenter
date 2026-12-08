/*
* ==============================================================================
*
* FileName: LabsQueryRequest.cs
* Created: 2024/7/13 12:13:33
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Payment.LakalaOpen.Request
{
    /// <summary>
    /// 聚合扫码-交易查询
    /// http://open.lakala.com/#/home/document/detail?id=116
    /// </summary>
    public class LabsQueryRequest : BaseRequest<LabsQuery, LabsQueryResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LabsQuery;
        private LabsQueryRequest()
        {
            Data = new LabsQuery
            {
            };
        }

        public static LabsQueryRequest Create()
        {
            return new LabsQueryRequest();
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
