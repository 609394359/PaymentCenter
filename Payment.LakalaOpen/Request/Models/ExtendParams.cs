/*
* ==============================================================================
*
* FileName: ExtendParams.cs
* Created: 2024/7/13 16:09:36
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request.Models
{
    public class ExtendParams
    {
        /// <summary>
        /// 服务商的PID  系统商编号，该参数作为系统商返佣数据提取的依据，请填写系统商签约协议的 PID
        /// </summary>
        [JsonProperty(PropertyName = "sys_service_provider_id")]
        public string SysServiceProviderId { get; set; }

        /// <summary>
        /// 花呗分期期数  支付宝花呗分期必送字段: 花呗分期数 3：3期 6：6期 12：12期
        /// </summary>
        [JsonProperty(PropertyName = "hb_fq_num")]
        public int HbFqNum { get; set; }

        /// <summary>
        /// 卖家承担手续费比例  支付宝花呗分期必送字段: 卖家承担手续费比例，间连模式下只支持传0。
        /// </summary>
        [JsonProperty(PropertyName = "hb_fq_seller_percent")]
        public long HbFqSellerPercent { get; set; }

        /// <summary>
        /// 点餐场景类型  点餐场景类型：qr_order（店内扫码点餐），pre_order（预点到店自提），home_delivery （外送到家），direct_payment（直接付款），other（其它）
        /// </summary>
        [JsonProperty(PropertyName = "food_order_type")]
        public string FoodOrderType { get; set; }
    }
}
