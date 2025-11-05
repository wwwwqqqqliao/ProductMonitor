using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProductMonitor.Models
{
    public class EnviromentModel : INotifyPropertyChanged
    {
        /// <summary>
        /// 环境信息
        /// </summary>
        //public string  EnItemName { get; set; }
        //public int EnItemValue { get; set; }


        private string enItemName;

        public string EnItemName
        {
            get { return enItemName; }
            set { enItemName = value; OnPropertyChanged(); }// 关键：属性变化时触发事件 }

        }
        private int enItemValue;

        public int EnItemValue
        {
            get { return enItemValue; }
            set { enItemValue = value; OnPropertyChanged(); } // 关键：属性变化时触发事件}
        }



        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
