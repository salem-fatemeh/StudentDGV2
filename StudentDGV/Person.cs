using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public class Person
    {
        //public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        public string GenderText
        {
            get
            {
                switch(Gender)
                {
                    case Genders.man:
                        return "آقا";
                    case Genders.woman:
                        return "خانم";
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

            if (isNotNameValid || isNotLastNameValid || isNotNCodeValid)
                return OperationResult.Failed("لطفا تمامی اطلاعات را وارد کنید");
            else
                return OperationResult.Success();
            


        }

    }
}
