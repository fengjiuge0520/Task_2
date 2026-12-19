using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Task_2.ViewModels;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;


namespace Task_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel mainViewModel, StatusBarViewModel statusBarViewModel, LogViewModel logViewModel)
        {
            InitializeComponent();

            // 主窗口数据上下文
            this.DataContext = mainViewModel;

            // 状态栏数据上下文
            StatusBarPanel.DataContext = statusBarViewModel;

            // 日志列表数据上下文
            LogListBox.DataContext = logViewModel;
        }

        // 实验一：后台线程修改StatusText
        private async void ButtonTest1_Click(object sender, RoutedEventArgs e)
        {
            // 获取状态栏ViewModel
            StatusBarViewModel vm = (StatusBarViewModel)StatusBarPanel.DataContext;

            // 输出UI线程ID
            Debug.WriteLine("UI线程ID：" + Thread.CurrentThread.ManagedThreadId);

            try
            {
                await Task.Run(() =>
                {
                    // 输出后台线程ID
                    Debug.WriteLine("后台线程ID：" + Thread.CurrentThread.ManagedThreadId);

                    // 修改状态栏属性
                    vm.StatusText = "后台线程修改StatusText成功";
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        // 实验二：后台线程直接修改UI控件
        private async void ButtonTest2_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("UI线程ID：" + Thread.CurrentThread.ManagedThreadId);

            try
            {
                await Task.Run(() =>
                {
                    Debug.WriteLine("后台线程ID：" + Thread.CurrentThread.ManagedThreadId);

                    // 直接修改UI控件
                    TestTextBlock.Text = "后台线程修改成功";
                });
            }
            catch (Exception ex)
            {
                // 输出完整异常信息
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(ex.Message, "跨线程异常");
            }
        }

        // 实验三：通过Dispatcher.Invoke修改UI控件
        private async void ButtonTest3_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("UI线程ID：" + Thread.CurrentThread.ManagedThreadId);

            try
            {
                await Task.Run(() =>
                {
                    Debug.WriteLine("后台线程ID：" + Thread.CurrentThread.ManagedThreadId);

                    // 将操作调度回UI线程
                    Dispatcher.Invoke(() =>
                    {
                        Debug.WriteLine("Dispatcher内部线程ID：" + Thread.CurrentThread.ManagedThreadId);

                        TestTextBlock.Text = "Dispatcher修改成功";
                    });
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        // 普通方法抛出异常
        private void ThrowNormalException()
        {
            Debug.WriteLine("开始执行普通方法");

            throw new DemoException("普通方法发生异常");
        }

        // 普通异常实验
        private void ButtonException_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Debug.WriteLine("准备调用普通方法");

                ThrowNormalException();

                Debug.WriteLine("普通方法调用完成");
            }
            catch (DemoException ex)
            {
                Debug.WriteLine("局部catch捕获到了异常");

                Debug.WriteLine(ex.Message);

                // 重新抛出异常，让全局异常处理器接收
                throw;
            }
        }

        // 异步方法抛出异常
        private async void ThrowAsyncException()
        {
            Debug.WriteLine("开始执行异步方法");

            // 模拟异步操作
            await Task.Delay(1000);

            Debug.WriteLine("异步等待结束");

            throw new DemoException("async void 方法发生异常");
        }

        // 异步异常实验 可通过更改TASK避免全局异常处理器捕获
        private async Task ButtonAsyncException_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Debug.WriteLine("准备调用异步方法");

                ThrowAsyncException();

                Debug.WriteLine("异步方法调用完成");
            }
            catch (DemoException ex)
            {
                Debug.WriteLine("局部catch捕获到了异常");

                Debug.WriteLine(ex.Message);
            }
        }

    }

}