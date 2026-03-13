using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("\nLe Van Thinh 2415053122340 24T3\n");
            Console.WriteLine("Kiem tra xem co so nao lon hon 10 khong: ");
            var number = numbers.Any(n => n > 10);
            if (number)
                Console.WriteLine("Co so lon hon 10");
            else
                Console.WriteLine("Khong co so lon hon 10");

        }
    }
}
