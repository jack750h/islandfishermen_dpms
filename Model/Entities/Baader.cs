using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Baader
    {
        [Display(Name = "ID")]
        public int ID { get; set; }

        [Display(Name = "Machine Name")]
        public string MachineName { get; set; }

        [Display(Name = "Machine Speed")]
        public string MachineSpeed { get; set; }

        [Display(Name = "Set Speed")]
        public string SetSpeed { get; set; }

        [Display(Name = "AutomaticSpeedOff")]
        public string AutomaticSpeedOff { get; set; }

        [Display(Name = "Last Minute")]
        public string LastMinute { get; set; }

        [Display(Name = "Five Min Avg")]
        public string FiveMinAvg { get; set; }

        [Display(Name = "Processed")]
        public string Processed { get; set; }

        [Display(Name = "Short Feed")]
        public string ShortFeed { get; set; }

        [Display(Name = "Processing Time")]
        public string ProcessingTime { get; set; }

        [Display(Name = "Average")]
        public string Average { get; set; }

        [Display(Name = "Last Crab")]
        public string LastCrab { get; set; }

        [Display(Name = "Rec. Date Time")]
        public DateTime? RecDateTime { get; set; }

        [Display(Name = "Ins. Date Time")]
        public DateTime? InsDateTime { get; set; }
    }


}
