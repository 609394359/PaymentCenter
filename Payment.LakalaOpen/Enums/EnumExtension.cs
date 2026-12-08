/*
* ==============================================================================
*
* FileName: EnumExtension.cs
* Created: 2024/7/12 9:57:18
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Enums
{
    internal class TextAttribute : Attribute
    {
        public TextAttribute(string value)
        {
            Value = value;
        }

        public string Value { get; set; }
    }

    /// <summary>
    /// 枚举扩展属性
    /// </summary>
    internal static class EnumExtension
    {
        /// <summary>
        /// 获得枚举提示文本
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ToText(this Enum obj)
        {
            Type type = obj.GetType();
            FieldInfo field = type.GetField(obj.ToString());
            TextAttribute attribute = (TextAttribute)field.GetCustomAttribute(typeof(TextAttribute));
            return attribute.Value;
        }

        public static T? ToEnum<T>(this string str) where T : struct, Enum
        {
            if (Enum.TryParse(str, false, out T result))
                return result;

            return null;
        }
    }

}
