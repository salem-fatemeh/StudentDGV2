using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Student : Person
    {
        [Required(ErrorMessage = "لطفا کد دانش آموزی را وارد کنید")]
        [DgvDisplayName("کد دانش آموز")]
        public string StudentCode { get; set; }
        
        public Grade Grade { get; set; }
        [DgvDisplayName("مقطع تحصیلی")]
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
       
    }
}
