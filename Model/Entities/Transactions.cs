using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Transactions
    {
        [Display(Name = "Product ID")]
        public int Product_ID { get; set; }

        [Display(Name = "Transaction No")]
        public Int64 TransNo { get; set; }

        [Display(Name = "Device ID")]
        public int Device_ID { get; set; }

        [Display(Name = "Gross")]
        public double Gross { get; set; }

        [Display(Name = "Tare")]
        public double Tare { get; set; }

        [Display(Name = "Net")]
        public double Net { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }

        [Display(Name = "Device IP")]
        public string Device_IP { get; set; }

        [Display(Name = "RecDateTime")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "InsDateTime")]
        public DateTime InsDateTime { get; set; }

        [Display(Name = "Enabled")]
        public bool Enabled { get; set; }
    }

    public class TransactionWithProduct
    {
        [Display(Name = "Product ID")]
        public int Product_ID { get; set; }

        [Display(Name = "Transaction No")]
        public Int64 TransNo { get; set; }

        [Display(Name = "Device ID")]
        public int Device_ID { get; set; }

        [Display(Name = "Gross")]
        public double Gross { get; set; }

        [Display(Name = "Tare")]
        public double Tare { get; set; }

        [Display(Name = "Net")]
        public double Net { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "RecDateTime")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Grade ID")]
        public int Grade_ID { get; set; }

        [Display(Name = "Supplier ID")]
        public int Supplier_ID { get; set; }

        [Display(Name = "RecOrBox")]
        public int RecOrBox { get; set; }
    }

    public class ProductionReportList
    {
        [Display(Name = "Transaction No")]
        public Int64 TransNo { get; set; }

        [Display(Name = "Device ID")]
        public int Device_ID { get; set; }

        [Display(Name = "DeviceName")]
        public string DeviceName { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "Product ID")]
        public int Product_ID { get; set; }

        [Display(Name = "Gross")]
        public double Gross { get; set; }

        [Display(Name = "Tare")]
        public double Tare { get; set; }

        [Display(Name = "Net")]
        public double Net { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }

        [Display(Name = "Device IP")]
        public string Device_IP { get; set; }

        [Display(Name = "RecDateTime")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "InsDateTime")]
        public DateTime InsDateTime { get; set; }

        [Display(Name = "Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Grade ID")]
        public int Grade_ID { get; set; }

        [Display(Name = "Supplier ID")]
        public int Supplier_ID { get; set; }

        [Display(Name = "RecOrBox")]
        public int RecOrBox { get; set; }
    }
}
