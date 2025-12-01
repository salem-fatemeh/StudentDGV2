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
        public static OperationResult Ncodevalidation(this string nationalCode)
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
    }
}
