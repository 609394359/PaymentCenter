/*
* ==============================================================================
*
* FileName: CcssCounterOrderQueryRequest.cs
* Created: 2024/7/12 12:26:46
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
    /// 收银台订单查询
    /// http://open.lakala.com/#/home/document/detail?id=284
    /// </summary>
    public class CcssCounterOrderQueryRequest : BaseRequest<CcssCounterOrderQuery, CcssCounterOrderQueryResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_CcssCounterOrderQuery;
        private CcssCounterOrderQueryRequest()
        {
            Data = new CcssCounterOrderQuery
            {
            };
        }

        public static CcssCounterOrderQueryRequest Create()
        {
            return new CcssCounterOrderQueryRequest();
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
