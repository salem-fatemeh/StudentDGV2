using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Teacher:Person
    {
        [Required(ErrorMessage ="لطفا شماره تلفن را وارد کنید")]
        [DgvDisplayName("شماره تلفن")]
        public string TelNumber { get; set; }
        [Required(ErrorMessage ="لطفا آدرس را وارد کنید")]
        [DgvDisplayName("آدرس")]
        public string Address { get; set; }
        public TeachingField teachingField { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Teacher other)
                return other.TelNumber == TelNumber || other.NationalCode == NationalCode;
            return false;
        }
        [DgvDisplayName("رشته")]
        public string TeachingFieldText
        {
            get
            {
                switch (teachingField)
                {
                    case TeachingField.computer:
                        return "کامپیوتر";
                    case TeachingField.graphics:
                        return "گرافیک";
                    case TeachingField.accounting:
                        return "حسابداری";
                    default:
                        return "نامشخص";
                }
            }
        }
       
    }
}
