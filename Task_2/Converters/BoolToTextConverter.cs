using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;


namespace Task_2.Converters
{
    public class BoolToTextConverter : IValueConverter
    {
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)
        {
            if (value is bool)
            {
                bool isConnected = (bool)value;

                if (isConnected == true)
                {
                    return "已连接";
                }
                else
                {
                    return "已断开";
                }
            }

            return "未选择设备";
        }

        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
