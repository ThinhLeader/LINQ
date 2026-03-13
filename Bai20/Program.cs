using Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le van Thinh 2415053122340 24T3");
            List<Std> students = new List<Std>() {  new Std { Id = 1, Name = "An", Score = 8 },
                                                new Std { Id = 2, Name = "Binh", Score = 6 },
                                                new Std { Id = 3, Name = "Chi", Score = 9 },
                                                new Std { Id = 4, Name = "Dung", Score = 7 } };
            var point = students.OrderByDescending(x => x.Score).Take(3).ToList();
            Console.WriteLine("Top 3 sinh vien diem cao nhat la: ");
            point.ForEach(x => Console.WriteLine($"Ten: {x.Name}; Diem: {x.Score}"));
        }
    }
}
