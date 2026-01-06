using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{

    public class LobsterPieceCount
    {
        [Display(Name = "Time")]
        public DateTime IntervalTime { get; set; }


        [Display(Name = "Butchering Sum")]
        public int ButcheringSum { get; set; }

    }

    public class LobsterStationPieceCount
    {
        [Display(Name = "Station")]
        public int Station { get; set; }


        [Display(Name = "Total Count")]
        public int TotalCount { get; set; }


        [Display(Name = "Transaction Date")]
        public DateTime TransDateTime { get; set; }


        [Display(Name = "AvgPerHours")]
        public decimal AvgPerHrs { get; set; }

    }
}
