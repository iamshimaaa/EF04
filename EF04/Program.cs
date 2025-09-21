using EF03Demo.Context;
using EF04.Models;

namespace EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using EmployeeDBContext context = new EmployeeDBContext();
            FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            {
                Name = "Joe",
                Salary = 10000,
                StartDate = DateTime.Now,
                Address = "123 main St",
                Age = 22
            };

            PartTimeEmployee PartTimeEmployee = new PartTimeEmployee()
            {
                Name = "Shimaa",
                HourRate = 20,
                HoursWorked = 120,
                Address = "746 Elm St",
                Age = 21
            };

            context.employees.Add(fullTimeEmployee);
            context.employees.Add(PartTimeEmployee);
            context.SaveChanges();



            //TPCT

            var FTimeEmp = context.FullTimeEmployees.DefaultIfEmpty();
            if (FTimeEmp is not null)
            {
                Console.WriteLine($"{FTimeEmp.Id} , {FTimeEmp.Name} , {FTimeEmp.Salary}");
            }

            var PTimeEmp = context.PartTimeEmployees.DefaultIfEmpty();
            if (FTimeEmp is not null)
            {
                Console.WriteLine($"{FTimeEmp.Id} , {FTimeEmp.Name} , {FTimeEmp.HourRate}");
            }



            //TPH

            var employees = (from e in context.employees.OfType<PartTimeEmployee>()
                             select e);

            foreach(var e in employees)
            {
                Console.WriteLine($"{e.Id} , {e.Name} , {e.HourRate}");
            }



            //TPT


            var employee = (from emp in context.employees
                             select emp);

            foreach (var emp in employee)
            {
                Console.WriteLine($"{emp.Id} , {emp.Name}");
            }

        }
    }
}
