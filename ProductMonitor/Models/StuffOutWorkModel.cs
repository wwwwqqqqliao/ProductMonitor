using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMonitor.Models
{
    public class StuffOutWorkModel
    {
        public string StuffName { get; set; }
        public string Position { get; set; }
        public int OutWorkCount { get; set; }

        public int ShowWidth
        {
            get { return OutWorkCount * 70 / 100; }
        }

    }
}
