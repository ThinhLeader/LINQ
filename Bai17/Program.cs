using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai17
{
    public class Student
    {
        public int Id { get; set; }
        public string name { get; set; }
        public double toan { get; set; }
        public double ly { get; set; }
        public double hoa { get; set; }


    }
    internal class Bai17
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Le van Thinh 2415053122340 24T3");
            List<Student> students = new List<Student> {
                new Student { Id = 1, name = "An", toan = 8, ly = 9, hoa = 5},
            };
            var avgStudents = students.Average(s => (s.toan + s.ly + s.hoa) / 3.0);
            Console.WriteLine("Diem trung binh cua sinh vien {0}", avgStudents);
            Console.ReadKey();
        }
    }
}
