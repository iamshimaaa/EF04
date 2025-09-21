using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public class PartTimeEmployee : Employee
    {
        public decimal HourRate { get; set; }
        public int HoursWorked {  get; set; }
    }
}
