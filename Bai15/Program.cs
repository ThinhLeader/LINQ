using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le van Thinh 2415053122340 24T3");
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            
            var distinctNumbers = numbers.Distinct();
            Console.WriteLine("Loai bo so trung:");
            foreach (var number in distinctNumbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
