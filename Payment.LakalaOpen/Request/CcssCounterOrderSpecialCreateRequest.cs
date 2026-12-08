/*
* ==============================================================================
*
* FileName: CcssCounterOrderSpecialCreateRequest.cs
* Created: 2024/7/12 10:45:57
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
    /// 收银台订单创建
    /// http://open.lakala.com/#/home/document/detail?id=283
    /// </summary>
    public class CcssCounterOrderSpecialCreateRequest : BaseRequest<CcssCounterOrderSpecialCreate, CcssCounterOrderSpecialCreateResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_CcssCounterOrderSpecialCreate;
        private CcssCounterOrderSpecialCreateRequest()
        {
            Data = new CcssCounterOrderSpecialCreate
            {
            };
        }

        public static CcssCounterOrderSpecialCreateRequest Create()
        {
            return new CcssCounterOrderSpecialCreateRequest();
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
            if (Data.TotalAmount <= 0)
            {
                sb.Append("TotalAmount 必须大于0；");
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(Data.OrderInfo))
            {
                sb.Append("OrderInfo 为空；");
                flag = false;
            }

            return flag;
        }
    }

}
