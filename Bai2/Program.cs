using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("\nLe Van Thinh 2415053122340 24T3\n");
            Console.WriteLine("Cac so lon hon 5 trong chuoi la: ");
            var number = numbers.Where(n => n > 5);
            foreach (var n in number)
            {
                Console.WriteLine(n);
            }
        }
    }
}
