/*
* ==============================================================================
*
* FileName: ConstantCap.cs
* Created: 2026/12/1 14:24:38
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Cap
{
    public static partial class ConstantCap
    {
        /// <summary>
        /// cap组名称-在线支付
        /// </summary>
        public const string GroupName_Pay = "Pay";


        public const string PayRecordQuery = "Payment.PayRecordQuery";

        public const string PayRecordSuccess = "Payment.PayRecordSuccess";

        public const string PayRefundSuccess = "Payment.PayRefundSuccess";

        public const string PayRefundFall = "Payment.PayRefundFall";
    }
}
