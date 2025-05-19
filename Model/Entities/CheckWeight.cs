using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CheckWeight
    {
        [Display(Name = "RecDateTime")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Hour")]
        public int Hour { get; set; }

        [Display(Name = "Employee No")]
        public int EmpId { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceId { get; set; }

        [Display(Name = "Product ID")]
        public int ProductId { get; set; }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Total Net")]
        public double TotalNet { get; set; }

    
    }
}

