/*
* ==============================================================================
*
* FileName: LakalaException.cs
* Created: 2026/10/30 16:31:09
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

namespace Payment.LakalaOpen
{
    public class LakalaException : Exception
    {
        public LakalaException(string message) : base(message)
        {
        }
        public LakalaException(string message, string code) : base(message)
        {
            Code = code;
        }

        public string Code { get; set; }


    }
}
