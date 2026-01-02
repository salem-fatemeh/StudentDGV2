using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDGV
{
    public static class Messages
    {
        public static string DuplicateNCodeOrSCode
        {
            get
            {
                return "کدملی یا کد دانش آموزی تکراری است!";
            }
        }
        public static string DuplicateNCodeOrPNamber
        {
            get
            {
                return "کدملی یا شماره تلفن تکراری است!";
            }
        }
        public static string CompleteFirstName
        {
            get
            {
                return "لطفا نام را وارد کنید";
            }
        }
        public static string SystemError
        {
            get
            {
                return "خطای سیستمی";
            }
        }
        public static string NewStudent
        {
            get
            {
                return "شخص جدید";
            }
        }
        public static string Edit
        {
            get
            {
                return "ویرایش";
            }
        }
        public static string Save
        {
            get
            {
                return "ذخیره";
            }
        }

    }
}
