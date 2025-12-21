using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    internal class StudentManager
    {
        static List<Student> students;
        public StudentManager()
        {
            if(students == null)
                students = new List<Student>();
        }
        public IReadOnlyList<Student> GetStudent()
        {
            return students;
        }
        internal OperationResult Add(Student student)
        {
            var result=student.Validation();
            if (!result.IsSuccess)
                return result;
            else
            {
                students.Add(student);
                return result;
            }
            
        }
        public OperationResult isDuplicate(Student student)
        {
            foreach (var item in students)
            {
                if (student.Equals(item))
                    return OperationResult.Failed("کدملی یا کد دانش آموزی تکراری است!");
            }
            return OperationResult.Success();
        }
        internal void RemoveStudent(Student student)
        {
            students.Remove(student);
        } 
    }
}
