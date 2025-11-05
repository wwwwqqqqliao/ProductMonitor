using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMonitor.Models
{
    public  class AlarmModel
    {
        public string Num { get; set; }
        public string Msg { get; set; }
        public string Time { get; set; }
        public int Duration { get; set; }

        

    }
}
