using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.Messages
{
    // 设备状态消息
    public record DeviceStatusMessage(string DeviceName, bool IsConnected, DateTime Time);
}
