using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.Services
{
    public interface ILogService
    {
        // 普通信息
        void Info(string message);

        // 警告信息
        void Warn(string message);

        // 错误信息
        void Error(string message, Exception? ex = null);
    }

}
