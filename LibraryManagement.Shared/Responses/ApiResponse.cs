using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Responses
{
    public  class ApiResponse
    {
        public bool Success { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
