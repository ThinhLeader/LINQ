using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("\nLe Van Thinh 2415053122340 24T3\n");
            Console.WriteLine("Sap xep theo thu tu tang dan:");
            var number = numbers.OrderBy(n => n);
            foreach (var n in number)
            {
                Console.WriteLine(n);
            }
        }
    }
}
