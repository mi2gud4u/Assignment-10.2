using System.Collections.Immutable;

namespace Assignment_10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Positive Numbers -----");
            int[] nums = [2, -1, 3, -3, 10, -200];
            Console.WriteLine("List of numbers are:");
            Console.WriteLine("{ " + string.Join(", ", nums) + " }");
            Console.WriteLine("List of positive integers are: ");
            PositiveNumbers(nums);

            Console.WriteLine("\n----- Employee List -----");
            var emp = new Employees();
            EmployeeList(Employees.employees);

            Console.WriteLine("\n----- City Finder -----");
            string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };
            Console.WriteLine("Input starting character for the string: A");
            char a = 'A'; // char.Parse(Console.ReadLine().ToUpper());
            Console.WriteLine("Input ending character for the string: M");
            char b = 'M'; // char.Parse(Console.ReadLine().ToUpper());
            FindCity(cities, a, b);

            Console.WriteLine("\n----- Greater Numbers than 80 -----");
            string num = "55 200 740 76 230 482 95";
            Console.WriteLine("The members of the list are: ");
            Console.Write(num);
            Greater(num);
        }

        public static void PositiveNumbers(int[] arr)
        {
            Console.Write("{");
            Console.Write(string.Join(", ", arr.Where(x => x > 0)));            
            Console.Write("}\n");
        }

        public static void EmployeeList(List<Employees> employees)
        {
            Console.WriteLine("Employee Name \tEmployee Salary Employee Age");
            var result = employees
                .Where(e => e.Salary > 5000 && e.Age < 30)
                .ToList();

            foreach (var emp in result)
            {
                Console.WriteLine($"{emp.Name,-20} {emp.Salary,5} {emp.Age,10}");
            }
        }

        public static void FindCity(string[] city, char a, char b)
        {
            Console.Write($"The city starting with {a} and ending with {b} is: ");
            city.Where(c => c.StartsWith(a) && c.EndsWith(b))
                .ToList()
                .ForEach(c => Console.WriteLine(c));
        }

        public static void Greater(string num)
        {
            Console.WriteLine("\nThe numbers greater than 80 are: ");
            num.Split(' ')
                .Select(int.Parse)
                .Where(x => x > 80)
                .ToList()
                .ForEach(x => Console.WriteLine(x));
        }
    }
}
