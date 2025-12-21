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
        public virtual string FullName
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
