/*
* ==============================================================================
*
* FileName: LabsRelationRefundRequest.cs
* Created: 2024/7/13 15:40:31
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
    /// 扫码-退款交易
    /// http://open.lakala.com/#/home/document/detail?id=113
    /// 停用 正在使用本接口的商户，可继续正常使用；因当前接口不再做功能迭代，建议商户对接新退货接口
    /// </summary>
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundRequest ")]
    public class LabsRelationRefundRequest : BaseRequest<LabsRelationRefund, LabsRelationRefundResponse>
    {
        [JsonIgnore]
        public override string Api => LakalaConstant.Url_LabsRelationRefund;
        private LabsRelationRefundRequest()
        {
            Data = new LabsRelationRefund
            {
            };
        }

        public static LabsRelationRefundRequest Create()
        {
            return new LabsRelationRefundRequest();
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
            if (string.IsNullOrWhiteSpace(Data.OriginTradeNo) && string.IsNullOrWhiteSpace(Data.OriginOutTradeNo) && string.IsNullOrWhiteSpace(Data.OriginLogNo))
            {
                sb.Append("OriginOutTradeNo 、 OriginTradeNo 和 OriginLogNo 不能全部为空；");
                flag = false;
            }
            if (Data.LocationInfo == null || string.IsNullOrWhiteSpace(Data.LocationInfo.RequestIp))
            {
                sb.Append("RequestIp 为空；");
                flag = false;
            }

            msg = sb.ToString();
            return flag;
        }
    }

}
