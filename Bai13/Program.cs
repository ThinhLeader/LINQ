using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student;
namespace Bai13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 24T3");
            List<Std> students = new List<Std>()
            {
                new Std { Id = 1, Name = "An", Score = 8 },
                new Std { Id = 2, Name = "Binh", Score = 6 },
                new Std { Id = 3, Name = "Chi", Score = 9 },
                new Std { Id = 4, Name = "Dung", Score = 7 }
            };
            
            var student = students.FirstOrDefault(s => s.Score > 7);
            if (student != null)
            {
                Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Score: {student.Score}");
            }
            else
                Console.WriteLine("Khong co sinh vien nao > 7");
        }
    }
}
