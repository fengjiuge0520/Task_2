using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Windows;
using Task_2.Messages;

namespace Task_2.ViewModels
{
    public partial class LogViewModel : ObservableObject
    {
        // 消息传递器
        private readonly IMessenger _messenger;

        // 日志集合
        public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

        // 构造函数
        public LogViewModel(IMessenger messenger)
        {
            _messenger = messenger;

            // 注册日志消息
            _messenger.Register<LogMessage>(this, Receive);
        }

        // 接收日志消息
        private void Receive(object recipient, LogMessage message)
        {
            var dispatcher = Application.Current?.Dispatcher;

            if (dispatcher == null || dispatcher.HasShutdownStarted)
            {
                return;
            }

            // 调度到UI线程更新日志集合
            dispatcher.InvokeAsync(() =>
            {
                Logs.Add(message.Text);
            });
        }
    }
}