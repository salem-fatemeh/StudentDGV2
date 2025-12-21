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
        internal OperationResult Add(Teacher teacher)
        {
            var result = teacher.Validation();
            if (!result.IsSuccess)
                return result;
            else
            {
                teachers.Add(teacher);
                return result;
            }

        }
        public OperationResult isDuplicate(Teacher teacher)
        {
            foreach (var item in teachers)
            {
                if (teacher.Equals(item))
                    return OperationResult.Failed("کدملی یا شماره تلفن تکراری است!");
            }
            return OperationResult.Success();
        }
        internal void RemoveTeacher(Teacher teacher)
        {
            teachers.Remove(teacher);
        }
    }
}
