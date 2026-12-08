/*
* ==============================================================================
*
* FileName: OrderSceneField.cs
* Created: 2024/7/13 17:17:40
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
    public class OrderSceneField
    {
        /// <summary>
        /// M  订单场景类型  订单场景类型（按下述定义场景送值）；HB_FQ：花呗分期场景；KL_FQ：考拉分期场景
        /// </summary>
        [JsonProperty(PropertyName = "order_scene_type")]
        public string OrderSceneType { get; set; }

        /// <summary>
        /// C  订单场景信息 单场景信息（json字符串格式），不同的订单场景类型需要上送的结构不一样（详见具体场景）
        /// </summary>
        [JsonProperty(PropertyName = "scene_info")]
        public string SceneInfo { get; set; }
    }
}
