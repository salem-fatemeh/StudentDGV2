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
        protected OperationResult(bool isSuccess,string message)
        {
            IsSuccess = isSuccess;
            Message = message;
        }
        public  string Message { get;  set; }
        public  bool IsSuccess { get;  set; }
       
        public static OperationResult Failed (string message=null)
        {
            return new OperationResult(false, message);
        }
        public static OperationResult Success(string message=null)
        {
            return new OperationResult(true, message);
        }
    }
    public class OperationResult<T>:OperationResult
    {
        private OperationResult(bool  isSuccess ,string message,T data):base(isSuccess,message)
        {
            Data = data;
        }
        public T Data { get; set; }
        public static OperationResult<T> Failed(string message = null )
        {
            return new OperationResult<T>(false, message, default);
        }
        public static OperationResult<T> Success(string message = null,T data=default)
        {
            return new OperationResult<T>(true, message, data);
        }
    }
}
