using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Student : Person
    {
        public string StudentCode { get; set; }
        public Grade Grade { get; set; }
        public string GradeText
        {
            get
            {
                switch (Grade)
                {
                    case Grade.ten:
                        return "10";
                    case Grade.eleven:
                        return "11";
                    case Grade.twelve:
                        return "12";
                    default:
                        return "نامشخص";
                }
            }
        }
        public override string FullName 
            {
                get
                {
                    return $"{FirstName} {LastName}";
                }
            }
        public override string ToString()
        {
            return $"{FullName} {StudentCode} {NationalCode}";
        }
        public override bool Equals(object obj)
        {
            if(obj is Student other)
                return other.StudentCode == StudentCode || other.NationalCode==NationalCode;
            return false;
        }
        public OperationResult Validation()
        {
            var isNotNameValid = string.IsNullOrEmpty(FirstName);
            var isNotLastNameValid = string.IsNullOrEmpty(LastName);
            var isNotNCodeValid = string.IsNullOrEmpty(NationalCode);
            var isStudentCode = string.IsNullOrEmpty(StudentCode);


            if (isNotNameValid || isNotLastNameValid || isNotNCodeValid || isStudentCode)
                return OperationResult.Failed("لطفا تمامی اطلاعات را وارد کنید");
            else
                return OperationResult.Success();
        }
    }
}
