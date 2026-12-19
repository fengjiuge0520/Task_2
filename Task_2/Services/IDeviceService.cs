using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.Models;
using System.Threading;

namespace Task_2.Services
{
    public interface IDeviceService
    {
        // 获取设备列表
        Task<List<Device>> GetDevicesAsync();

        // 连接设备
        Task ConnectAsync(Device device);

        // 断开设备
        Task DisconnectAsync(Device device);

        // 读取设备温度
        Task<double> ReadTemperatureAsync(Device device, CancellationToken ct);
    }
}
