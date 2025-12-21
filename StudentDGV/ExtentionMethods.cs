using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDGV
{
    internal static class ExtentionMethods
    {
        public static OperationResult NcodeValidation(this string nationalCode)
        {
            OperationResult valid;
            if (nationalCode.Length != 10)
                valid = OperationResult.Failed("کدملی نامعتبر است");
            else
                valid = OperationResult.Success();

                foreach (var item in nationalCode)
                {
                    if (!char.IsDigit(item))
                    {
                        valid = OperationResult.Failed("کدملی نامعتبر است");
                    }
                }

            return valid;
        }
        public static OperationResult StudentCodeValidation(this string studentCode)
        {
            OperationResult valid;
            if (studentCode.Length != 3)
                valid = OperationResult.Failed("کد دانش آموزی نامعتبر است");
            else
                valid = OperationResult.Success();

            foreach (var item in studentCode)
            {
                if (!char.IsDigit(item))
                {
                    valid = OperationResult.Failed("کد دانش آموزی نامعتبر است");
                }
            }

            return valid;
        }
        public static OperationResult TelNumberValidation(this string telNumber)
        {
            OperationResult valid;
            if (telNumber.Length != 11)
                valid = OperationResult.Failed("شماره موبایل نامعتبر است");
            else
                valid = OperationResult.Success();

            foreach (var item in telNumber)
            {
                if (!char.IsDigit(item))
                {
                    valid = OperationResult.Failed("شماره موبایل نامعتبر است");
                }
            }

            return valid;
        }
    }
}
