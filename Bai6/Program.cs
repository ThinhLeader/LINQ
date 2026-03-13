using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("\nLe Van Thinh 2415053122340 24T3\n");
            Console.WriteLine("Dem phan tu chan trong chuoi: ");
            var number = numbers.Count(n => n % 2 == 0);
            Console.WriteLine(number);
        }
    }
}
