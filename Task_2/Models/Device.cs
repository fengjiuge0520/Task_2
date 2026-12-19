using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.Models
{
    public  class Device
    {
        public string Name { get; set; } = string.Empty;

        public string IpAddress { get; set; } = string.Empty;

        public bool IsConnected { get; set; }
    }
}
