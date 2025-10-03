using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMotors.Data.Models
{
    public class Car
    {
        public string? Id { get; set; } 

        public string Brand { get; set; } = "Honda";
        public string Name { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsNew { get; set; } = false;
    }
}
