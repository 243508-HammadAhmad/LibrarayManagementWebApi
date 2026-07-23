using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Results
{
    public sealed class Error
    {
        public static readonly Error None = new(string.Empty, string.Empty);//mean no error 
        public string Code { get; }
        public string Message { get; }

        public Error(string code,string message)
        {
            Code = code;
            Message = message;
        }


    }
}
