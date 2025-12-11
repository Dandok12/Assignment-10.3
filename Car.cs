using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3
{
    public class Car
    {
        [Key]                // Primary key
        public string VIN { get; set; }   

        [Required]
        public string Make { get; set; }  //"Toyota"

        [Required]
        public string Model { get; set; } //"Corolla"

        public int Year { get; set; }     
        public decimal Price { get; set; } // 22000.00m

        public string Color { get; set; }  //extra column

    }
}
