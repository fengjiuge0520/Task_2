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

        // 连接命令
        public RelayCommand ConnectCommand { get; }

        // 断开命令
        public RelayCommand DisconnectCommand { get; }

        // 刷新命令
        public RelayCommand RefreshCommand { get; }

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
                else
                {
                    StatusText = "未选中设备";
                }

                // 通知连接按钮重新判断是否可用
                ConnectCommand.RaiseCanExecuteChanged();

                // 通知断开按钮重新判断是否可用
                DisconnectCommand.RaiseCanExecuteChanged();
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

        //构造函数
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

            // 初始化连接命令
            ConnectCommand = new RelayCommand(Connect, CanConnect);

            // 初始化断开命令
            DisconnectCommand = new RelayCommand(Disconnect, CanDisconnect);

            // 初始化刷新命令
            RefreshCommand = new RelayCommand(Refresh, CanRefresh);


            // 默认选中第一台设备
            SelectedDevice = Devices[0];

            // 设置底部状态栏
            StatusText = "设备初始化完成";


        }

        // 执行连接
        private void Connect()
        {
            if (SelectedDevice != null)
            {
                SelectedDevice.IsConnected = true;

                StatusText = SelectedDevice.Name + " 连接成功";

                ConnectCommand.RaiseCanExecuteChanged();

                DisconnectCommand.RaiseCanExecuteChanged();
            }
        }

        // 判断是否允许连接
        private bool CanConnect()
        {
            // 没有选中设备
            if (SelectedDevice == null)
            {
                return false;
            }

            // 设备已经连接
            if (SelectedDevice.IsConnected == true)
            {
                return false;
            }

            return true;
        }

        // 执行断开
        private void Disconnect()
        {
            if (SelectedDevice != null)
            {
                SelectedDevice.IsConnected = false;

                StatusText = SelectedDevice.Name + " 已断开连接";

                ConnectCommand.RaiseCanExecuteChanged();

                DisconnectCommand.RaiseCanExecuteChanged();
            }
        }

        // 判断是否允许断开
        private bool CanDisconnect()
        {
            // 没有选中设备
            if (SelectedDevice == null)
            {
                return false;
            }

            // 设备本来就没有连接
            if (SelectedDevice.IsConnected == false)
            {
                return false;
            }

            return true;
        }

        // 执行刷新
        private void Refresh()
        {
            StatusText = "刷新完成：" + DateTime.Now.ToString("HH:mm:ss");
        }

        // 判断是否允许刷新
        private bool CanRefresh()
        {
            return true;
        }


    }
}
