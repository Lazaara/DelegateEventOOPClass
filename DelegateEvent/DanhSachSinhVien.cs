using System;
using System.Collections.Generic;

namespace DelegateEvent
{
    public class DanhSachSinhVien
    {
        private List<Student> students = new List<Student>();
        
        public event Program.EventHandling StudentListUpdated;
        
        public void AddStudent(Student student)
        {
            students.Add(student);
            
            OnStudentListUpdated(EventArgs.Empty);
        }
        
        private void OnStudentListUpdated(EventArgs e)
        {
            StudentListUpdated?.Invoke(this, e);
        }

        public List<Student> GetStudents()
        {
            return students;
        }

        public void SetStudents(Student[] students)
        {
            this.students =  new List<Student>(students);
        }
    }
}