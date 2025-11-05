using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMonitor.Models
{
    public class WorkShopModel
    {
        public string WorkShopName { get; set; }

        public int WorkingCount { get; set; }
        public int WaitCount { get; set; }
        public int WrongCount { get; set; }
        public int StopCount { get; set; }
        public int TotalCount 
        { 
            get 
            {
                return WorkingCount + WaitCount + WrongCount + StopCount;
            }
        }


    }
}
