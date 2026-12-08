/*
* ==============================================================================
*
* FileName: CustomDateTimeConverter.cs
* Created: 2024/7/15 12:30:04
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Converters
{
    internal class CustomDateTimeConverter : IsoDateTimeConverter
    {
        public CustomDateTimeConverter(string format)
        {
            DateTimeFormat = format;
        }
    }
}
