using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Person:BaseValidation
    {
        //public int Id { get; set; }
        [Required(ErrorMessage ="لطفا نام را وارد کنید")]
        public string FirstName { get; set; }
        [Required(ErrorMessage ="لطفا نام خانوادگی را وارد کنید")]
        public string LastName { get; set; }
        [DgvDisplayName("نام دانش آموز")]
        public virtual string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
        [NationalCodeValidation]
        [DgvDisplayName("کدملی")]
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        [DgvDisplayName("جنسیت")]
        public string GenderText
        {
            get
            {
                switch(Gender)
                {
                    case Genders.Man:
                        return "آقا";
                    case Genders.Woman:
                        return "خانم";
                        default:
                        return "نامشخص";
                }
            }
        }
        
    }
}
