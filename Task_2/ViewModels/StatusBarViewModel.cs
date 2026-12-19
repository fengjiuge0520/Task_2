using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.Messages;
using CommunityToolkit.Mvvm.Input;

namespace Task_2.ViewModels
{
    public partial class StatusBarViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _statusText = "就绪";

        // 消息传递器
        private readonly IMessenger _messenger;

        // 构造函数
        public StatusBarViewModel(IMessenger messenger)
        {
            _messenger = messenger;

            // 注册设备状态消息
            _messenger.Register<DeviceStatusMessage>(this, Receive);

            // 注册状态栏文字消息
            _messenger.Register<StatusTextMessage>(this, ReceiveStatusText);
        }

        // 接收设备状态消息
        private void Receive(object recipient, DeviceStatusMessage message)
        {
            if (message.IsConnected)
            {
                StatusText = message.DeviceName + " 连接成功";
            }
            else
            {
                StatusText = message.DeviceName + " 已断开连接";
            }
        }

        // 接收状态栏文字消息
        private void ReceiveStatusText(object recipient, StatusTextMessage message)
        {
            StatusText = message.Text;
        }

        // 查询设备数量
        [RelayCommand]
        private void QueryDeviceCount()
        {
            // 创建请求消息
            DeviceCountRequestMessage message = new DeviceCountRequestMessage();

            // 发送请求
            _messenger.Send(message);

            // 判断是否收到回复
            if (message.HasReceivedResponse)
            {
                int count = message.Response;

                StatusText = "当前设备数量：" + count + " 台";
            }
            else
            {
                StatusText = "未收到设备数量回复";
            }

        }
    }
}
