using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientDB
{
    public class ResponseMessage
    {
        public bool Success { get; set; }
        public object? Payload { get; set; }
        public string? Error { get; set; }
    }
}
