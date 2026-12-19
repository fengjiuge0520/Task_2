using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.Models;
using System.Threading;

namespace Task_2.Services
{
    public class MockDeviceService : IDeviceService
    {

        // 获取设备列表
        public Task<List<Device>> GetDevicesAsync()
        {
            List<Device> devices = new List<Device>();

            Device d1 = new Device()
            {
                Name = "PLC-001",
                IpAddress = "192.168.1.101",
                IsConnected = true
            };

            Device d2 = new Device()
            {
                Name = "PLC-002",
                IpAddress = "192.168.1.102",
                IsConnected = false
            };

            Device d3 = new Device()
            {
                Name = "PLC-003",
                IpAddress = "192.168.1.103",
                IsConnected = true
            };

            Device d4 = new Device()
            {
                Name = "PLC-004",
                IpAddress = "192.168.1.104",
                IsConnected = false
            };

            Device d5 = new Device()
            {
                Name = "PLC-005",
                IpAddress = "192.168.1.105",
                IsConnected = true
            };

            devices.Add(d1);
            devices.Add(d2);
            devices.Add(d3);
            devices.Add(d4);
            devices.Add(d5);

            return Task.FromResult(devices);
        }

        // 连接设备
        public async Task ConnectAsync(Device device)
        {
            // 模拟设备连接耗时1秒
            await Task.Delay(1000);

            // 修改设备连接状态
            device.IsConnected = true;
        }

        // 断开设备
        public async Task DisconnectAsync(Device device)
        {
            // 模拟设备断开耗时1秒
            await Task.Delay(1000);

            // 修改设备连接状态
            device.IsConnected = false;
        }

        // 模拟读取设备温度
        public async Task<double> ReadTemperatureAsync(Device device, CancellationToken ct)
        {
            // 模拟设备通信耗时500毫秒
            await Task.Delay(Random.Shared.Next(2000, 6001), ct);

            // 随机生成20到40摄氏度之间的温度
            double temperature = Random.Shared.Next(200, 401) / 10.0;

            return temperature;
        }

    }
}
