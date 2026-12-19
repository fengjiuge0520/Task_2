using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.Models
{
    public class AppSettings
    {
        // 窗口标题
        public string WindowTitle { get; set; } = "设备监控系统";

        // 是否启用日志
        public bool EnableLog { get; set; } = true;
    }
}
