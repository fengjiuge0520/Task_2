using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Task_2.Common
{
    public class RelayCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        // 保存需要执行的方法
        private readonly Action _execute;

        // 保存判断能否执行的方法
        private readonly Func<bool> _canExecute;

        // 构造函数
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // 判断是否允许执行
        public bool CanExecute(object? parameter)
        {
            return _canExecute();
        }

        public void Execute(object? parameter)
        {
            _execute();
        }

        public void RaiseCanExecuteChanged()
        {
            if (CanExecuteChanged != null)
            {
                CanExecuteChanged(this, EventArgs.Empty);
            }
        }
    }
}
