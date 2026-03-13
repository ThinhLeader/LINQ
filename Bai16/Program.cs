using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le van Thinh 2415053122340 24T3");
            List<int> numbers = new List<int>();
            Console.WriteLine("Nhap so phan tu: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap phan tu thu {0}", i + 1);
                int number = int.Parse(Console.ReadLine());
                numbers.Add(number);
            }
            var sumNumbers = numbers.Sum();
            Console.WriteLine("Tong cac so trong chuoi: " + sumNumbers);
            Console.ReadKey();
        }
    }
}
