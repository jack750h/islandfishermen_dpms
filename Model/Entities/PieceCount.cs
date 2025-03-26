using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PieceCountEmplTotals
    {
        [Display(Name = "Employee ID")]
        public int EmplNo { get; set; }

        [Display(Name = "Employee")]
        public string EmplName { get; set; }

        [Display(Name = "Product ID")]
        public int Product { get; set; }

        [Display(Name = "Product")]
        public string Prodname { get; set; }

        [Display(Name = "Hours Worked")]
        public decimal Hrs_Worked { get; set; }

        [Display(Name = "Employee Units")]
        public decimal Empl_units { get; set; }

        [Display(Name = "Station")]
        public string Station { get; set; }
    }

    public class PieceCountProdTotals
    {
        [Display(Name = "Product ID")]
        public int Product { get; set; }

        [Display(Name = "Product")]
        public string Prodname { get; set; }

        [Display(Name = "Hours Worked")]
        public decimal Hrs_Worked { get; set; }

        [Display(Name = "Total Units")]
        public decimal Sum_units { get; set; }

        [Display(Name = "Average Employee Rate")]
        public decimal AvgEmplRate { get; set; }
    }

    public class PiceCountGraphData
    {
        [Display(Name = "DateInitial")]
        public string DateInitial { get; set; }

        [Display(Name = "DateCompare")]
        public string DateCompare { get; set; }

        [Display(Name = "GraphData_1")]
        public List<GraphData> GraphData_1 { get; set; }

        [Display(Name = "GraphData_2")]
        public List<GraphData> GraphData_2 { get; set; }
    }

    public class GraphData
    {
        [Display(Name = "QuarterHourSeries")]
        public DateTime QuarterHourSeries { get; set; }

        [Display(Name = "Today")]
        public int Today { get; set; }
    }
}
