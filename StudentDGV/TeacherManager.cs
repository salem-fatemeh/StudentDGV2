using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    internal class TeacherManager
    {
        public static List<Teacher> teachers;
        public TeacherManager()
        {
            if (teachers == null)
                teachers = new List<Teacher>();
        }
        public IReadOnlyList<Teacher> GetTeacher()
        {
            return teachers;
        }
        internal void Add(Teacher teacher)
        {
            teachers.Add(teacher);
            return;
        }
        public OperationResult<Teacher> isDuplicate(Teacher teacher)
        {
            foreach (var item in teachers)
            {
                if (teacher.Equals(item))
                    return OperationResult<Teacher>.Success(Messages.DuplicateNCodeOrPNamber);
            }
            return OperationResult<Teacher>.Success("",teacher);
        }
        internal void RemoveTeacher(Teacher teacher)
        {
            teachers.Remove(teacher);
        }
    }
}
