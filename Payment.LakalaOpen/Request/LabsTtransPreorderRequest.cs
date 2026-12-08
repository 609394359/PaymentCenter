/*
* ==============================================================================
*
* FileName: LabsTtransPreorder.cs
* Created: 2024/7/9 14:22:34
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Converters;
using Payment.LakalaOpen.Enums;
using Payment.LakalaOpen.Request.Models;
using Payment.LakalaOpen.Response;
using Payment.LakalaOpen.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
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
    /// 聚合主扫
    /// https://o.lakala.com/open/document/1075
    /// </summary>
    public class LabsTtransPreorderRequest : BaseRequest<LabsTtransPreorder, LabsTtransPreorderResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LabsTtransPreorder;
        private LabsTtransPreorderRequest()
        {
            Data = new LabsTtransPreorder
            {
            };
        }

        public static LabsTtransPreorderRequest Create()
        {
            return new LabsTtransPreorderRequest();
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
            if (Data.TotalAmount <= 0)
            {
                sb.Append("TotalAmount 必须大于0；");
                flag = false;
            }
            if (Data.LocationInfo == null || string.IsNullOrWhiteSpace(Data.LocationInfo.RequestIp))
            {
                sb.Append("RequestIp 为空；");
                flag = false;
            }

            if (Data.AccountType == AccountType.ALIPAY && Data.TransType == TransType.JSAPI)
            {
                if (Data.AccBusiFields == null || string.IsNullOrWhiteSpace(Data.AccBusiFields.UserId))
                {
                    sb.Append("支付宝的buyer_user_id 为空；");
                    flag = false;
                }
            }
            if (Data.AccountType == AccountType.WECHAT)
            {
                if (Data.AccBusiFields == null || string.IsNullOrWhiteSpace(Data.AccBusiFields.SubAppid))
                {
                    sb.Append("微信 sub_appid 为空；");
                    flag = false;
                }

                if (Data.TransType == TransType.JSAPI && (Data.AccBusiFields == null || string.IsNullOrWhiteSpace(Data.AccBusiFields.UserId)))
                {
                    sb.Append("微信 sub_openid 为空；");
                    flag = false;
                }
            }


            msg = sb.ToString();

            return flag;
        }
    }
}
