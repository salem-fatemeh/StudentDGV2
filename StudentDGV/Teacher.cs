using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Teacher:Person
    {
        public string TelNumber { get; set; }
        public string Address { get; set; }
        public TeachingField teachingField { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Teacher other)
                return other.TelNumber == TelNumber || other.NationalCode == NationalCode;
            return false;
        }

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
        public OperationResult Validation()
        {
            var isNotNameValid = string.IsNullOrEmpty(FirstName);
            var isNotLastNameValid = string.IsNullOrEmpty(LastName);
            var isNotNCodeValid = string.IsNullOrEmpty(NationalCode);
            var isTelNumber = string.IsNullOrEmpty(TelNumber);
            var isAddress = string.IsNullOrEmpty(Address);


            if (isNotNameValid || isNotLastNameValid || isNotNCodeValid || isTelNumber|| isAddress)
                return OperationResult.Failed("لطفا تمامی اطلاعات را وارد کنید");
            else
                return OperationResult.Success();
        }
    }
}
