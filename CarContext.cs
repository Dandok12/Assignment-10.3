using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3
{
    public class CarContext : DbContext
    {
        
        public CarContext() : base("CarDbConnection")
        {
        }

        public DbSet<Car> Cars { get; set; }
    }
}
