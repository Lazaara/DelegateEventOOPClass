namespace DelegateEvent
{
    public class Student
    {
        private string ID;
        private string Name;
        private decimal GPA;

        public Student(string id, string name, decimal gpa)
        {
            ID = id;
            Name = name;
            GPA = gpa;
        }

        public decimal GetGPA()
        {
            return GPA;
        }

        public string GetName()
        {
            return Name;
        }

        public static bool CompareGPA(object objectA, object objectB)
        {
            Student studentA = (Student)objectA;
            Student studentB = (Student)objectB;

            if (studentA.GetGPA() > studentB.GetGPA())
            {
                return true;
            }

            return false;
        }


    }
}