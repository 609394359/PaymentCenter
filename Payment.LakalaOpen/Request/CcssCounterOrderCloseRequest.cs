/*
* ==============================================================================
*
* FileName: CcssCounterOrderCloseRequest.cs
* Created: 2024/7/13 18:14:03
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
    /// 收银台订单关单
    /// http://open.lakala.com/#/home/document/detail?id=722
    /// </summary>
    public class CcssCounterOrderCloseRequest:BaseRequest<CcssCounterOrderClose, CcssCounterOrderCloseResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_CcssCounterOrderClose;

        private CcssCounterOrderCloseRequest()
        {
            Data = new CcssCounterOrderClose {
            };
        }

        public static CcssCounterOrderCloseRequest Create()
        {
            return new CcssCounterOrderCloseRequest();
        }

        public override void SetValue(LakalaOptionItem optionItem)
        {
            base.SetValue(optionItem);
            this.Data.MerchantNo = optionItem.MerchantNo;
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
            if (string.IsNullOrWhiteSpace(Data.OutOrderNo) && string.IsNullOrWhiteSpace(Data.PayOrderNo))
            {
                sb.Append("OutOrderNo 和 PayOrderNo 不能全部为空；");
                flag = false;
            }

            return flag;
        }
    }
}
