using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MotorControlWinForm.Models
{
    /// <summary>
    /// 电机参数模型 - 用于界面绑定和数据传递
    /// 注意：WinForm不强制要求INotifyPropertyChanged，但保留它可以方便后续扩展
    /// </summary>
    public class MotorParameter : INotifyPropertyChanged
    {
        private bool _isConnected;
        private int _pulseCount;
        private int _pulseFrequency;
        private ushort _runDirection; // 1=正转，2=反转

        public bool IsConnected
        {
            get => _isConnected;
            set { _isConnected = value; OnPropertyChanged(); }
        }

        public int PulseCount
        {
            get => _pulseCount;
            set { _pulseCount = value; OnPropertyChanged(); }
        }

        public int PulseFrequency
        {
            get => _pulseFrequency;
            set { _pulseFrequency = value; OnPropertyChanged(); }
        }

        public ushort RunDirection
        {
            get => _runDirection;
            set { _runDirection = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}