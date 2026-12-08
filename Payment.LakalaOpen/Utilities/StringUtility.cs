/*
* ==============================================================================
*
* FileName: StringUtility.cs
* Created: 2024/7/9 17:13:44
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

namespace Payment.LakalaOpen.Utilities
{
    internal class StringUtility
    {

        //生成随机12个字符
        public static string GetNonceStr(int lenth)
        {
            string result = "";
            Random rand = new Random();
            char[] strmap = "0123456789abcdefghijklmnopqrstuvwxyz".ToCharArray();
            for (int i = 0; i < lenth; i++)
            {
                result += strmap[rand.Next() % strmap.Length];
            }
            return result;
        }
    }

}
