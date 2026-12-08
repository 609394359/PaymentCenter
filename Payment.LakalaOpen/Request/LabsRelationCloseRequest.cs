/*
* ==============================================================================
*
* FileName: LabsRelationCloseRequest.cs
* Created: 2024/7/13 17:56:14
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
    /// 聚合扫码-关单
    /// https://o.lakala.com/open/document/1071
    /// </summary>
    public class LabsRelationCloseRequest:BaseRequest<LabsRelationClose, LabsRelationCloseResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LabsRelationClose;
        private LabsRelationCloseRequest()
        {
            Data = new LabsRelationClose {
            };
        }

        public static LabsRelationCloseRequest Create()
        {
            return new LabsRelationCloseRequest();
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
            if (string.IsNullOrWhiteSpace(Data.OriginTradeNo) && string.IsNullOrWhiteSpace(Data.OriginOutTradeNo))
            {
                sb.Append("OriginOutTradeNo 和 OriginTradeNo 不能全部为空；");
                flag = false;
            }
            if (Data.LocationInfo==null || string.IsNullOrWhiteSpace(Data.LocationInfo.RequestIp))
            {
                sb.Append("RequestIp 为空；");
                flag = false;
            }

            msg = sb.ToString();

            return flag;
        }
    }
}
