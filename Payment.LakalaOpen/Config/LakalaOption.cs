/*
* ==============================================================================
*
* FileName: LKLOptions.cs
* Created: 2024/7/11 15:31:32
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Config
{
    public class LakalaOption
    {
        private Dictionary<string, LakalaOptionItem> _items { get; set; } = new Dictionary<string, LakalaOptionItem>();

        public Dictionary<string, LakalaOptionItem> Items => _items;
        public LakalaOption AddItem(LakalaOptionItem item)
        {
            return AddItem("default", item);
        }
        public LakalaOption AddItem(string key, LakalaOptionItem item)
        {
            if (_items == null) _items = new Dictionary<string, LakalaOptionItem>();

            if (_items.ContainsKey(key)) _items[key] = item;
            else _items.Add(key, item);

            return this;
        }

        public LakalaOptionItem GetItem(string key = "default")
        {
            if (_items == null)
                throw new Exception($"请先调用LakalaSetup.AddLakala()方法进行初始化");

            if (!_items.ContainsKey(key))
                throw new Exception($"拉卡拉配置不存在[{key}]");

            return _items[key];
        }
    }

    public class LakalaOptionItem
    {
        /// <summary>
        /// appid
        /// </summary>
        public string Appid { get; set; }

        /// <summary>
        /// 证书序列号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        public string TermNo { get; set; }

        /// <summary>
        /// 商户私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 商户私钥路径，私钥为空时使用
        /// </summary>
        public string PrivateKeyPath { get; set; }

        /// <summary>
        /// 平台公钥证书
        /// </summary>
        public string PublicCer { get; set; }

        /// <summary>
        /// 平台公钥证书路径，公钥为空时使用
        /// </summary>
        public string PublicCerPath { get; set; }

        /// <summary>
        /// 环境
        /// </summary>
        public bool IsTest { get; set; } = false;

        /// <summary>
        /// 获取商户私钥路径
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> GetPrivateKey()
        {
            if (!string.IsNullOrWhiteSpace(PrivateKey)) return PrivateKey;

            if (!string.IsNullOrWhiteSpace(PrivateKeyPath)) {
                PrivateKey = await System.IO.File.ReadAllTextAsync(PrivateKeyPath);
                return PrivateKey;
            }

            throw new Exception("商户私钥和商户私钥路径都为空！");
        }

        /// <summary>
        /// 获取平台公钥证书
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> GetPublicCer()
        {
            if (!string.IsNullOrWhiteSpace(PublicCer)) return PublicCer;

            if (!string.IsNullOrWhiteSpace(PublicCerPath)) {
                PublicCer = await System.IO.File.ReadAllTextAsync(PublicCerPath);
                return PublicCer;
            }

            throw new Exception("平台公钥和平台公钥路径都为空！");
        }
    }
}
