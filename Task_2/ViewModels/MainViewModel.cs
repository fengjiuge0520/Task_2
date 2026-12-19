using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Common = Task_2.Common;
using Task_2.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Task_2.Messages;
using Task_2.Services;

namespace Task_2.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // 设备服务
        private readonly IDeviceService _deviceService;

        // 消息传递器
        private readonly IMessenger _messenger;



        //可观察集合
        public ObservableCollection<Device> Devices { get; set; } = new ObservableCollection<Device>();

        // 读取进度
        [ObservableProperty]
        private int _readProgress;

        // 日志服务
        private readonly ILogService _logService;

        // 进度提示文字
        [ObservableProperty]
        private string _progressText = "等待读取";

        // 当前选中的设备
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
        [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
        private Device? _selectedDevice;

        partial void OnSelectedDeviceChanged(Device? value)
        {
            if (value != null)
            {
                SendStatusText("当前选中的设备：" + value.Name);
            }
            else
            {
                SendStatusText("未选中设备");
            }
        }

        // 通知状态栏显示普通提示
        private void SendStatusText(string text)
        {
            _messenger.Send(new StatusTextMessage(text));
        }

        //构造函数
        public MainViewModel(IDeviceService deviceService, IMessenger messenger, ILogService logService)
        {

            _deviceService = deviceService;

            _messenger = messenger;

            _logService = logService;

            // 注册设备数量查询请求
            _messenger.Register<DeviceCountRequestMessage>(this, ReceiveDeviceCountRequest);

        }

        // 初始化设备列表
        public async Task InitializeAsync()
        {
            List<Device> devices = await _deviceService.GetDevicesAsync();

            Devices.Clear();

            foreach (Device device in devices)
            {
                Devices.Add(device);
            }

            // 默认选中第一台设备
            if (Devices.Count > 0)
            {
                SelectedDevice = Devices[0];
            }

            SendStatusText("设备初始化完成");
        }

        private void ReceiveDeviceCountRequest(object recipient, DeviceCountRequestMessage message)
        {
            // 回复当前设备数量
            message.Reply(Devices.Count);
        }

        // 连接
        [RelayCommand(CanExecute = nameof(CanConnect))]
        private async Task Connect()
        {
            Device? device = SelectedDevice;

            if (device != null)
            {
                // 调用设备服务
                await _deviceService.ConnectAsync(device);

                // 记录连接日志
                _logService.Info(device.Name + " 连接成功");

                // 创建设备状态消息
                DeviceStatusMessage message = new DeviceStatusMessage(device.Name, device.IsConnected, DateTime.Now);

                // 发送消息
                _messenger.Send(message);

                // 刷新按钮状态
                ConnectCommand.NotifyCanExecuteChanged();

                DisconnectCommand.NotifyCanExecuteChanged();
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

        // 断开
        [RelayCommand(CanExecute = nameof(CanDisconnect))]
        private async Task DisconnectAsync()
        {
            Device? device = SelectedDevice;

            if (device != null)
            {
                // 调用设备服务
                await _deviceService.DisconnectAsync(device);

                // 记录断开日志
                _logService.Info(device.Name + " 已断开连接");

                // 创建设备状态消息
                DeviceStatusMessage message = new DeviceStatusMessage(device.Name, device.IsConnected, DateTime.Now);

                // 发送消息
                _messenger.Send(message);

                // 刷新按钮状态
                ConnectCommand.NotifyCanExecuteChanged();

                DisconnectCommand.NotifyCanExecuteChanged();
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
        [RelayCommand]
        private void Refresh()
        {
            SendStatusText("刷新完成：" + DateTime.Now.ToString("HH:mm:ss"));
        }

        // 判断是否允许刷新
        private bool CanRefresh()
        {
            return true;
        }

        // 读取所有设备温度
        [RelayCommand(IncludeCancelCommand = true)]
        private async Task ReadAllAsync(CancellationToken ct)
        {
            // 重置进度
            ReadProgress = 0;
            ProgressText = "正在读取设备...";
            _logService.Info("开始读取所有设备温度");

            // 开始计时
            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Device> devices = new List<Device>(Devices);

            int totalCount = devices.Count;

            int completedCount = 0;

            if (totalCount == 0)
            {
                ProgressText = "没有可读取的设备";
                return;
            }

            // 创建进度汇报对象
            IProgress<string> progress = new Progress<string>(deviceName =>
            {
                if (ct.IsCancellationRequested)
                {
                    return;
                }

                completedCount++;

                ReadProgress = completedCount * 100 / totalCount;

                ProgressText = deviceName + " 读取完成 " + completedCount + "/" + totalCount;

                _logService.Info("全部设备读取完成，耗时：" + stopwatch.ElapsedMilliseconds + " 毫秒");
            });

            try
            {
                List<Task<double>> tasks = new List<Task<double>>();

                // 遍历所有设备
                foreach (Device device in devices)
                {
                    Task<double> task = ReadDeviceAsync(device, progress, ct);

                    tasks.Add(task);
                }

                // 等待所有任务完成
                double[] temperatures = await Task.WhenAll(tasks);

                stopwatch.Stop();

                for (int i = 0; i < devices.Count; i++)
                {
                    Debug.WriteLine(devices[i].Name + " 温度：" + temperatures[i] + " ℃");
                }

                SendStatusText("全部设备读取完成，耗时：" + stopwatch.ElapsedMilliseconds + " 毫秒");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                stopwatch.Stop();

                ProgressText = "读取已取消";

                SendStatusText("用户取消了读取操作");

                _logService.Warn("用户取消了读取操作");

                Debug.WriteLine("读取任务已取消");
            }
        }


        // 读取单台设备温度并上报进度
        private async Task<double> ReadDeviceAsync(Device device, IProgress<string> progress, CancellationToken ct)
        {
            // 读取设备温度
            double temperature = await _deviceService.ReadTemperatureAsync(device, ct);

            // 上报读取进度
            progress.Report(device.Name);

            return temperature;
        }


    }
}
