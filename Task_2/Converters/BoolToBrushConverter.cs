using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace Task_2.Converters
{
    public class BoolToBrushConverter : IValueConverter
    {

        // 正向转换
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)
        {
            // 判断传进来的数据是不是 bool 类型
            if (value is bool)
            {
                // 将 object 转换成 bool
                bool isConnected = (bool)value;

                if (isConnected == true)
                {
                    return Brushes.Green;
                }
                else
                {
                    return Brushes.Red;
                }
            }

            // 数据类型不正确时返回灰色
            return Brushes.Gray;
        }

        // 反向转换
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
