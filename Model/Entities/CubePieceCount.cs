using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{

    public class CubePieceCount
    {
        [Display(Name = "DateInitial")]
        public string DateInitial { get; set; }


        [Display(Name = "CubeGraphData_1")]
        public List<CubeGraphData> GraphData_1 { get; set; }

   }

    public class CubeGraphData
    {

        [Display(Name = "GroupTimeStamp")]
        public DateTime GroupTimeStamp { get; set; }

        [Display(Name = "Sorter_01")]
        public int Sorter_01L_Added { get; set; }

        [Display(Name = "Sorter_02")]
        public int Sorter_02L_Added { get; set; }

        [Display(Name = "Sorter_03")]
        public int Sorter_03L_Added { get; set; }

        [Display(Name = "Sorter_04")]
        public int Sorter_04L_Added { get; set; }

        [Display(Name = "Sorter_05")]
        public int Sorter_05L_Added { get; set; }

        [Display(Name = "Sorter_06")]
        public int Sorter_06L_Added { get; set; }

        [Display(Name = "Sorter_07")]
        public int Sorter_07L_Added { get; set; }

        [Display(Name = "Sorter_08")]
        public int Sorter_08L_Added { get; set; }

        [Display(Name = "Sorter_09")]
        public int Sorter_09L_Added { get; set; }

        [Display(Name = "Sorter_10")]
        public int Sorter_10L_Added { get; set; }

        [Display(Name = "Sorter_11")]
        public int Sorter_11L_Added { get; set; }

        [Display(Name = "Sorter_12")]
        public int Sorter_12L_Added { get; set; }

        [Display(Name = "Sorter_13")]
        public int Sorter_13L_Added { get; set; }

        [Display(Name = "Sorter_14")]
        public int Sorter_14L_Added { get; set; }

        [Display(Name = "Sorter_15")]
        public int Sorter_15L_Added { get; set; }

        [Display(Name = "Sorter_16")]
        public int Sorter_16L_Added { get; set; }

        [Display(Name = "Sorter_17")]
        public int Sorter_17L_Added { get; set; }

        [Display(Name = "Sorter_18")]
        public int Sorter_18L_Added { get; set; }

        [Display(Name = "Sorter_19")]
        public int Sorter_19L_Added { get; set; }

        [Display(Name = "Sorter_20")]
        public int Sorter_20L_Added { get; set; }

        [Display(Name = "Sorter_21")]
        public int Sorter_21L_Added { get; set; }

        [Display(Name = "Sorter_22")]
        public int Sorter_22L_Added { get; set; }

        [Display(Name = "TotalPieceCount")]
        public int TotalPieceCount { get; set; }
    }

    public class CubePieceCountSummary
    {
        [Display(Name = "GroupTimeStamp")]
        public DateTime GroupTimeStamp { get; set; }

        [Display(Name = "TotalPieceCount")]
        public int TotalPieceCount { get; set; }

        [Display(Name = "AveragePieceCount")]
        public double AveragePieceCount { get; set; }

        [Display(Name = "ActiveDevice")]
        public int ActiveDevice { get; set; }
    }
}
