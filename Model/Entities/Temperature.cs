using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Temperature
    {
        public string IP { get; set; }
        public int Port { get; set; }
        public decimal Reading { get; set; }
        public DateTime RecDateTime { get; set; }
        public string RawData { get; set; }

    }
}
