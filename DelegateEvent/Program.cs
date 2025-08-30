using System;
using System.Collections.Generic;

namespace DelegateEvent
{
    public class Program
    {
        public delegate bool CompareObjects(object objectA, object objectB);
        public delegate void EventHandling(object sender, EventArgs args);

        public event EventHandler onStudentListUpdate;
        
        public static void Main(string[] args)
        {
            
            DanhSachSinhVien dssv = new DanhSachSinhVien();
            
            dssv.StudentListUpdated += (sender, e) =>
            {
                CompareObjects compare = new CompareObjects(Student.CompareGPA);
                Student[] temp = dssv.GetStudents().ToArray();
                Sort(temp, compare);
                dssv.SetStudents(temp);

                Console.WriteLine("Da them hs");
            };
            
            dssv.AddStudent(new Student("001", "Phuoc Thinh", 3.2m));
            dssv.AddStudent(new Student("002", "Hoang Phuc", 2.6m));
            dssv.AddStudent(new Student("003", "Hien Lam", 1.4m));
            dssv.AddStudent(new Student("004", "Tuan Khiem", 3.5m));
            dssv.AddStudent(new Student("005", "Trinh Tran", 2.1m));
            
            // Sort(students, compare);

            foreach (Student student in dssv.GetStudents())
            {
                Console.WriteLine("--------------------");
                Console.WriteLine(student.GetName());
                Console.WriteLine(student.GetGPA());
                Console.WriteLine("--------------------");
            }

            Console.ReadLine();
        }

        public static void Sort(object[] objects, CompareObjects compare)
        {
            for (int i = 0; i < objects.Length - 1; i++)
            {
                for (int j = objects.Length - 1; j > i; j--)
                {
                    if (compare(objects[j], objects[j - 1]))
                    {
                        object temp = objects[j];
                        objects[j] = objects[j - 1];
                        objects[j - 1] = temp;
                    }
                }
            }
        }
    }
}