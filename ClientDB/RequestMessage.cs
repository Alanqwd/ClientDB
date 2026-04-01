using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientDB
{
    public class RequestMessage
    {
        public string Action { get; set; } = ""; 
        public string Entity { get; set; } = ""; 
        public object? Payload { get; set; }
    }
}
