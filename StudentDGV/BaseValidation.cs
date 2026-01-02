using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public abstract class BaseValidation
    {
        public bool IsValid
        {
            get
            {
                var validationResults = new List<ValidationResult>();
                bool isValid = Validator.TryValidateObject(this, new ValidationContext(this), validationResults, true);
                if (!isValid)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var validationResult in validationResults)
                    {
                        sb.AppendLine(validationResult.ErrorMessage);
                    }
                    Error = sb.ToString();
                    return false;
                }
                return true;
            }
        }
        public string Error { get;private set; }
    }
}
