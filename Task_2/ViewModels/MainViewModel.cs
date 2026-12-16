using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.Common;
using Task_2.Models;

namespace Task_2.ViewModels
{
    public class MainViewModel : ObservableObjectBase
    {
        //可观察集合
        public ObservableCollection<Device> Devices { get; set; } = new ObservableCollection<Device>();


        // 当前选中的设备
        private Device _selectedDevice;

        public Device SelectedDevice
        {
            get
            {
                return _selectedDevice;
            }

            set
            {
                SetProperty(ref _selectedDevice, value, "SelectedDevice");

                if (value != null)
                {
                    StatusText = "当前选中的设备：" + value.Name;
                }
            }
        }

        // 状态栏文字
        private string _statusText = "就绪";

        public string StatusText
        {
            get
            {
                return _statusText;
            }

            set
            {
                if (_statusText == value)
                {
                    return;
                }

                _statusText = value;

                OnPropertyChanged("StatusText");
            }
        }


        public MainViewModel()
        {
            Device d1 = new Device
            {
                Name = "PLC-001",
                IpAddress = "192.168.1.101",
                IsConnected = true
            };

            Device d2 = new Device
            {
                Name = "PLC-002",
                IpAddress = "192.168.1.102",
                IsConnected = false
            };

            Device d3 = new Device
            {
                Name = "PLC-003",
                IpAddress = "192.168.1.103",
                IsConnected = true
            };

            Device d4 = new Device
            {
                Name = "PLC-004",
                IpAddress = "192.168.1.104",
                IsConnected = false
            };

            Device d5 = new Device
            {
                Name = "PLC-005",
                IpAddress = "192.168.1.105",
                IsConnected = true
            };

            // 添加到设备集合
            Devices.Add(d1);
            Devices.Add(d2);
            Devices.Add(d3);
            Devices.Add(d4);
            Devices.Add(d5);

            // 默认选中第一台设备
            SelectedDevice = Devices[0];

            // 设置底部状态栏
            StatusText = "设备初始化完成";

        }
    }
}
