using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDGV
{
    public class OperationResult
    {
        private OperationResult()
        {
            
        }
        public  string Message { get; private set; }
        public  bool IsSuccess { get; private set; }
        public static OperationResult Failed (string message)
        {

            return new OperationResult
            {
                IsSuccess =false,
                Message = message
            };
        }
        public static OperationResult Success(string message="")
        {
            return new OperationResult
            {
                IsSuccess =true,
                Message = message
            };
        }
    }
}
