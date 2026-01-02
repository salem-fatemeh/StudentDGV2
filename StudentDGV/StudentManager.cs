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
        internal void Add(Student student)
        {
            students.Add(student);
            return;
        }
        public OperationResult<Student> isDuplicate(Student student)
        {
            try
            {
                foreach (var item in students)
                {
                    if (student.Equals(item))
                        return OperationResult<Student>.Success(Messages.DuplicateNCodeOrSCode);
                }
                return OperationResult<Student>.Success("", student);
            }
            catch (Exception e)
            {
                return OperationResult<Student>.Failed(Messages.SystemError);
            }
        }
        internal void RemoveStudent(Student student)
        {
            students.Remove(student);
        } 
    }
}
