using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._2
{
    internal class Employees
    {
        public string? Name { get; set; }
        public int Salary { get; set; }
        public int Age { get; set; }

        public static List<Employees> employees = new List<Employees>()
        {
            new Employees
            {
                Name = "Bob Miller",
                Salary = 6000,
                Age = 25
            },
            new Employees
            {
                Name = "Sarah Johnson",
                Salary = 4200,
                Age = 28
            },
            new Employees
            {
                Name = "David Carter",
                Salary = 8100,
                Age = 32
            },
            new Employees
            {
                Name = "Emily Rodriguez",
                Salary = 6700,
                Age = 26
            },
            new Employees
            {
                Name = "Michael Thompson",
                Salary = 9500,
                Age = 38
            }
        };

    }
}
