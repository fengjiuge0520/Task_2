using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.Messages;

namespace Task_2.Services
{
    public class LogService : ILogService
    {
        // 消息传递器
        private readonly IMessenger _messenger;

        // 日志文件锁
        private readonly object _logLock = new object();

        // 日志文件夹路径
        private readonly string _logDirectory;

        // 构造函数
        public LogService(IMessenger messenger)
        {
            _messenger = messenger;

            string basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            _logDirectory = Path.Combine(basePath, "Task_2", "Logs");
        }

        // 普通信息
        public void Info(string message)
        {
            WriteLog("INFO", message);
        }

        // 警告信息
        public void Warn(string message)
        {
            WriteLog("WARN", message);
        }

        // 错误信息
        public void Error(string message, Exception? ex = null)
        {
            WriteLog("ERROR", message, ex);
        }

        // 统一写入日志
        private void WriteLog(string level, string message, Exception? ex = null)
        {
            DateTime now = DateTime.Now;

            // 拼接日志内容
            string log = now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + level + "] " + message;

            // 文件中保存完整日志
            string fileLog = log;

            if (ex != null)
            {
                fileLog += Environment.NewLine + ex.ToString();
            }

            try
            {
                // 生成日志文件路径
                string fileName = now.ToString("yyyy-MM-dd") + ".txt";

                string filePath = Path.Combine(_logDirectory, fileName);

                // 线程安全地写入文件
                lock (_logLock)
                {
                    Directory.CreateDirectory(_logDirectory);

                    File.AppendAllText(filePath, fileLog + Environment.NewLine);
                }
            }
            catch (Exception logEx)
            {
                Debug.WriteLine("日志文件写入失败：" + logEx.Message);
            }

            // 输出到调试窗口
            Debug.WriteLine(fileLog);

            // 发送到界面日志区
            _messenger.Send(new LogMessage(log));
        }
    }
}
