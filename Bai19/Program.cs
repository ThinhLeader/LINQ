using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le van Thinh 2415053122340 24T3");
            List<int> numbers = new List<int> { 1, 1, 2, 2, 3, 3, 3, 4, 4, 4, 4, 5 };
            var number = numbers.GroupBy(x => x).OrderByDescending(x => x.Count()).First();
            Console.WriteLine($"Phan tu xuat hien nhieu nhat la: {number.Key}\nSo lan xuat hien: {number.Count()}");
        }
    }
}
