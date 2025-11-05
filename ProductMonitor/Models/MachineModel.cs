using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMonitor.Models
{
   public class MachineModel
    {
       public string MachineName { get; set; }
       public string Status { get; set; }
       public double PlantCount { get; set; }
       public double FinishCount { get; set; }
       public double OrderNo { get; set; }
       public double Percent
       {
           get
           {
               if (PlantCount == 0) return 0;
               return FinishCount*100.0 / PlantCount;
           }
       }
    }
}
