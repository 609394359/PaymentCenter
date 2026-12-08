/*
* ==============================================================================
*
* FileName: SignUtility.cs
* Created: 2024/7/9 16:57:27
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Payment.LakalaOpen.Config;

namespace Payment.LakalaOpen.Utilities
{
    internal class SignUtility
    {
        /// <summary>
        /// 获取请求报文Authorization字符串
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appid"></param>
        /// <param name="serialNo">证书序列号</param>
        /// <param name="privateKey">私钥</param>
        /// <returns></returns>
        public static async Task<string> GetAuthorization(string body, string timestamp, string nonceStr, LakalaOptionItem optionItem)
        {
            string appid = optionItem.Appid;
            string serialNo = optionItem.SerialNo;
            string privateKey = await optionItem.GetPrivateKey();

            return GetAuthorization(body, timestamp, nonceStr, appid, serialNo, privateKey);
        }

        /// <summary>
        /// 获取请求报文Authorization字符串
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appid"></param>
        /// <param name="serialNo">证书序列号</param>
        /// <param name="privateKey">私钥</param>
        /// <returns></returns>
        public static string GetAuthorization(string body, string timestamp, string nonceStr, string appid, string serialNo, string privateKey)
        {
            //生成签名
            var sign = Sign(body, timestamp, nonceStr, appid, serialNo, privateKey);

            return $"$LKLAPI-SHA256withRSA appid=\"{appid}\",serial_no=\"{serialNo}\",timestamp=\"{timestamp}\",nonce_str=\"{nonceStr}\",signature=\"{sign}\"";
        }

        /// <summary>
        /// 反解析获取异步通知的Authorization内容
        /// </summary>
        /// <param name="authorization"></param>
        /// <returns></returns>
        public static AuthorizationData GetAuthorization(string authorization)
        {
            if (string.IsNullOrWhiteSpace(authorization)) return null;

            int index = authorization.IndexOf(' ');

            //获取签名加密方式
            var sigType = authorization.Substring(0, index).Trim();

            if (string.IsNullOrWhiteSpace(sigType)) return null;

            //获取认证body
            var authBody = authorization.Substring(index + 1).Trim();

            Dictionary<string, string> dict = JsonUtility.DeserializeDict(authBody);

            var data = new AuthorizationData();
            //赋值
            data.SigType = sigType;

            if (dict.ContainsKey("timestamp")) data.Timestamp = dict["timestamp"];
            if (dict.ContainsKey("nonce_str")) data.NonceStr = dict["nonce_str"];
            if (dict.ContainsKey("signature")) data.Signature = dict["signature"];

            return data;
        }

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="request"></param>
        /// <param name="appid"></param>
        /// <param name="serialNo"></param>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public static string Sign(string body, string timestamp, string nonceStr, string appid, string serialNo, string privateKey)
        {
            //生成待签名报文
            var str = $"{appid}\n{serialNo}\n{timestamp}\n{nonceStr}\n{body}\n";

            //使用SHA256withRSA算法对待签名报文进行签名
            return Sign(str, privateKey);
        }


        /// <summary>
        /// SHA256withRSA
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Sign(string data, string privateKey)
        {
            return Sign(Encoding.UTF8.GetBytes(data), privateKey);
        }

        /// <summary>
        /// SHA256withRSA
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Sign(byte[] data, string privateKey)
        {
            var priKey = KeyFormat(privateKey);
            using RSA rsa = RSA.Create();
            rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(priKey), out int length);
            byte[] result = rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return Convert.ToBase64String(result);
        }


        /// <summary>
        /// 验签--请求返回报文验签
        /// </summary>
        /// <param name="body">返回报文</param>
        /// <param name="timestamp">返回时间戳</param>
        /// <param name="nonceStr">返回随机字符串</param>
        /// <param name="appid">appid</param>
        /// <param name="serialNo">返回的证书编号</param>
        /// <param name="signature">返回的签名结果</param>
        /// <param name="publicCer">公钥证书</param>
        /// <returns></returns>
        public static bool Verify(string body, string timestamp, string nonceStr, string appid, string serialNo, string signature, string publicCer)
        {
            var str = $"{appid}\n{serialNo}\n{timestamp}\n{nonceStr}\n{body}\n";

            return Verify(str, signature, publicCer);
        }

        /// <summary>
        /// 验签--异步通知，具体根据接口文档说明调用
        /// </summary>
        /// <param name="body"></param>
        /// <param name="timestamp"></param>
        /// <param name="nonceStr"></param>
        /// <param name="signature"></param>
        /// <param name="publicCer"></param>
        /// <returns></returns>
        public static bool Verify(string body, string timestamp, string nonceStr, string signature, string publicCer)
        {
            var str = $"{timestamp}\n{nonceStr}\n{body}\n";
            return Verify(str, signature, publicCer);
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="data">待验签字符串</param>
        /// <param name="signature">签名</param>
        /// <param name="publicCer">公钥证书</param>
        /// <returns></returns>
        public static bool Verify(string data, string signature, string publicCer)
        {
            return Verify(Encoding.UTF8.GetBytes(data), Convert.FromBase64String(signature), publicCer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">待验签字符串</param>
        /// <param name="signature">签名</param>
        /// <param name="publicCer">公钥证书</param>
        /// <returns></returns>
        public static bool Verify(byte[] data, byte[] signature, string publicCer)
        {
            publicCer = KeyFormat(publicCer);

            X509Certificate2 x509 = new X509Certificate2(Convert.FromBase64String(publicCer));

            var rsa = x509.PublicKey.GetRSAPublicKey();
            bool bol = rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return bol;
        }


        /// <summary>
        /// 密钥格式化，删除---*-----
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string KeyFormat(string key)
        {
            Regex regex = new Regex(@"--+.+?--+|\s+");

            return regex.Replace(key, "");
        }

    }

    internal class AuthorizationData
    {
        public string SigType { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty(PropertyName = "nonce_str")]
        public string NonceStr { get; set; }

        [JsonProperty(PropertyName = "signature")]
        public string Signature { get; set; }

    }
}
