using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ScaleWeight
    {

        [Display(Name = "Transaction No")]
        public int TransNo { get; set; }

        [Display(Name = "Employee No")]
        public int EmpNo { get; set; }

        [Display(Name = "Product No")]
        public int ProdNo { get; set; }

        [Display(Name = "Net Weight")]
        public double NetWeight { get; set; }

        [Display(Name = "Transaction Date")]
        public DateTime TransDateTime { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }

        [Display(Name = "Tare Weight")]
        public double TareWeight { get; set; }

        [Display(Name = "Gross Weight")]
        public double GrossWeight { get; set; }

        [Display(Name = "Device No")]
        public int DeviceNo { get; set; }

        [Display(Name = "Operator No")]
        public int OprId { get; set; }

        [Display(Name = "Card No")]
        public int CardNo { get; set; }

        [Display(Name = "Input Type")]
        public int InputType { get; set; }

        [Display(Name = "Ins Date Time")]
        public DateTime InsDateTime { get; set; }

    }

    public class ScaleWeightGraphData
    {
        [Display(Name = "Interval Start")]
        public DateTime IntervalStart { get; set; }

        [Display(Name = "Average Net Weight")]
        public double AvgNetWeight { get; set; }
    }

    public class ScaleWeightBonus
    {
        [Display(Name = "Transaction No")]
        public long TransNo { get; set; }

        [Display(Name = "Employee")]
        public int Employee { get; set; }

        [Display(Name = "Transaction Count")]
        public int TransactionCount { get; set; }

        [Display(Name = "Total Net Weight")]
        public double TotalNetWeight { get; set; }

        [Display(Name = "Total Gross Weight")]
        public double TotalGrossWeight { get; set; }

        [Display(Name = "Average Net Weight")]
        public double AverageNetWeight { get; set; }

        [Display(Name = "Average Gross Weight")]
        public double AverageGrossWeight { get; set; }

        [Display(Name = "Date")]
        public DateTime FirstTransactionTime { get; set; }
    }

    public class ScaleWeightHourlyData
    {
        public DateTime HourStart { get; set; }
        public double TotalWeightPerHour { get; set; }
        public double AverageWeightPerHour { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }
    }

    public class ScaleWeightGrandTotalData
    {
        public double GrandTotalNetWeight { get; set; }
        public double GrandAverageNetWeight { get; set; }
    }

    public class ScaleWeightSummary
    {
        public List<ScaleWeightHourlyData> HourlySummaries { get; set; }
        public ScaleWeightGrandTotalData GrandTotal { get; set; }
        public DateTime? SelectedDate { get; set; }
    }

    public class ScaleWeightByEmpl
    {
        [Display(Name = "Employee")]
        public int Employee { get; set; }

        [Display(Name = "Employee Name")]
        public string EmplName { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceNo { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product Name")]
        public string ProdName { get; set; }

        [Display(Name = "Total Weight")]
        public double TotalWeight { get; set; }

        [Display(Name = "AvgPerHrs")]
        public decimal AvgPerHrs { get; set; }
        

    }
}

