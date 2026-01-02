using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    internal class NationalCodeValidationAttribute:ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var nationalCode = (string)value;
            if (nationalCode == "")
            {
                ErrorMessage = "لطفا کدملی را وارد کنید";
                return false;
            }
            var res = nationalCode.NcodeValidation();
            if(!res.IsSuccess)
            {
                ErrorMessage = res.Message;
                return false;
            }
            return true;
        }
    }
}
