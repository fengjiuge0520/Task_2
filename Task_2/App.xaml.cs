using System.Configuration;
using System.Data;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Task_2.Services;
using Task_2.ViewModels;
using System.IO;
using System.Diagnostics;
using System.Text.Json;
using Task_2.Models;

namespace Task_2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // 订阅UI线程未处理异常事件
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            // 订阅应用程序域未处理异常事件
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // 订阅未观察到的Task异常事件
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        // DI容器
        private ServiceProvider? _serviceProvider;

        private ILogService? _logService;

        // 异常日志文件锁
        private static readonly object _logLock = new object();

        // 程序配置
        private AppSettings _settings = new AppSettings();

        // 加载配置文件
        private void LoadConfiguration()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

            string json = File.ReadAllText(path);

            _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }

        // 输出调试日志
        private void WriteLog(string message)
        {
            if (_settings.EnableLog)
            {
                Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " " + message);
            }
        }

        // 创建依赖注入容器
        private static ServiceProvider CreateServiceProvider()
        {
            // 创建服务集合
            ServiceCollection services = new ServiceCollection();

            // 注册设备服务
            services.AddSingleton<IDeviceService, MockDeviceService>();

            // 注册日志服务
            services.AddSingleton<ILogService, LogService>();

            // 注册消息传递器
            services.AddSingleton<IMessenger, WeakReferenceMessenger>();

            // 注册三个ViewModel
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<StatusBarViewModel>();
            services.AddSingleton<LogViewModel>();

            // 注册主窗口
            services.AddSingleton<MainWindow>();

            // 构建服务提供者
            return services.BuildServiceProvider();
        }

        // 程序启动
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // 1. 加载配置文件
                LoadConfiguration();

                // 2. 输出启动日志
                WriteLog("程序开始启动");

                // 3. 创建DI容器
                _serviceProvider = CreateServiceProvider();

                // 获取日志服务
                _logService = _serviceProvider.GetRequiredService<ILogService>();

                WriteLog("DI容器创建完成");

                // 4. 从DI容器中获取主窗口
                MainWindow window = _serviceProvider.GetRequiredService<MainWindow>();

                // 指定应用程序的主窗口
                this.MainWindow = window;

                // 设置窗口标题
                window.Title = _settings.WindowTitle;

                // 获取MainViewModel
                MainViewModel mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();

                _logService.Info("主窗口创建完成");

                // 初始化设备列表
                await mainViewModel.InitializeAsync();

                WriteLog("设备初始化完成");

                // 显示主窗口
                window.Show();

                WriteLog("主窗口显示完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "程序启动失败");

                Shutdown();
            }
        }

        // 记录异常日志
        private void WriteExceptionLog(string source, Exception ex)
        {
            if (_logService != null)
            {
                _logService.Error(source, ex);

                return;
            }

            try
            {
                // 获取当前用户的本地应用数据目录
                string basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

                // 日志文件夹路径
                string logDirectory = Path.Combine(basePath, "Task_2", "Logs");

                // 创建日志文件夹
                Directory.CreateDirectory(logDirectory);

                // 按日期生成日志文件名
                string fileName = DateTime.Now.ToString("yyyy-MM-dd") + ".txt";

                // 获取完整文件路径
                string filePath = Path.Combine(logDirectory, fileName);

                // 拼接日志内容
                string log = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [ERROR] " + source;

                log += Environment.NewLine;
                log += ex.ToString();
                log += Environment.NewLine;
                log += "----------------------------------------";
                log += Environment.NewLine;

                // 线程安全地追加日志
                lock (_logLock)
                {
                    File.AppendAllText(filePath, log);
                }

                Debug.WriteLine(log);
            }
            catch (Exception logEx)
            {
                Debug.WriteLine("日志写入失败：" + logEx.Message);
            }
        }

        // UI线程未处理的异常
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            // 记录异常日志
            WriteExceptionLog("UI线程异常", e.Exception);

            // 弹窗提示
            MessageBox.Show(e.Exception.Message, "程序异常", MessageBoxButton.OK, MessageBoxImage.Error);

            // 对实验中确认可以恢复的异常进行处理
            if (e.Exception is DemoException)
            {
                e.Handled = true;
            }
        }

        // 应用程序域未处理的异常
        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                // 记录异常日志
                WriteExceptionLog("应用程序域异常", ex);

                // 判断程序是否即将终止
                if (e.IsTerminating)
                {
                    Debug.WriteLine("程序即将终止");
                }
            }
        }

        // 未观察到的Task异常
        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            // 记录异常日志
            WriteExceptionLog("Task未观察异常", e.Exception);

            // 标记异常已经被观察
            e.SetObserved();

            // 调度到UI线程弹窗提示
            if (!Dispatcher.HasShutdownStarted)
            {
                Dispatcher.InvokeAsync(() =>
                {
                    MessageBox.Show(e.Exception.GetBaseException().Message, "异步任务异常", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }

        // 程序退出
        protected override void OnExit(ExitEventArgs e)
        {
            // 释放DI容器
            _serviceProvider?.Dispose();

            WriteLog("程序退出");

            base.OnExit(e);
        }
    }

}
