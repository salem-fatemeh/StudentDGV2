using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDGV
{
    public partial class FrmStudent : Form
    {
        StudentManager studentManager;
        public Student student { get; set; }

        OperationResult result , nCode ,studentCode, Duplicate;
        bool isEdit=false;

        Action _action;
        public FrmStudent(Action action)
        {
            InitializeComponent();
            studentManager=new StudentManager();
            _action = action;
        }
        private void FrmPerson_Load(object sender, EventArgs e)
        {
            if(student!=null)
            {
                txtName.Text = student.FirstName;
                txtLastName.Text= student.LastName;
                txtNationalCode.Text= student.NationalCode;
                txtStudentCode.Text= student.StudentCode;

                if (student.Gender == Genders.Man)
                    rbtnMan.Checked = true;
                else if(student.Gender==Genders.Woman)
                    rbtnWoman.Checked=true;

                btnAdd.Visible = false;
                btnAdd_Return.Text = "ذخیره";
                btnAdd_Return.Location = label6.Location;
                btnCancel.Location = label7.Location;
            }
        }
        private void Save()
        {
            result = null;
            if (student == null)
            {
                student = new Student();
            }
            else
            {
                isEdit = true;
            }
            student.FirstName = txtName.Text;
            student.LastName = txtLastName.Text;
            student.NationalCode = txtNationalCode.Text;
            student.StudentCode = txtStudentCode.Text;

            if (!isEdit)
            {
                Duplicate=studentManager.isDuplicate(student);
                if (!Duplicate.IsSuccess)
                {
                    MessageBox.Show(Duplicate.Message);
                    return;
                }
                result = studentManager.Add(student);

                
                    if (result.IsSuccess)
                    {
                        nCode = txtNationalCode.Text.NcodeValidation(); //اعتبارسنجی کدملی
                        studentCode = txtStudentCode.Text.StudentCodeValidation();
                        if (!nCode.IsSuccess)
                        {
                            MessageBox.Show(nCode.Message);
                            studentManager.RemoveStudent(student);
                            return;
                        }
                        if (!studentCode.IsSuccess)
                        {
                            MessageBox.Show(studentCode.Message);
                            studentManager.RemoveStudent(student);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show(result.Message);

                        return;
                    }
               
            }
            
            if (rbtnMan.Checked)
                student.Gender = Genders.Man;
            else if (rbtnWoman.Checked)
                student.Gender = Genders.Woman;
            else
                student.Gender = Genders.Unknown;

            if (rbtn10.Checked)
                student.Grade = Grade.ten;
            else if (rbtn11.Checked)
                student.Grade = Grade.eleven;
            else if (rbtn12.Checked)
                student.Grade = Grade.twelve;
            else
                student.Grade = Grade.gradeUnknown;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void ClearTxtsAndRbtns()
        {
            foreach (Control item in this.Controls)
            {
                if (item is TextBox)
                    item.Text = "";
                if (item is GroupBox)
                {
                    foreach (Control GB in item.Controls)
                    {
                        if (GB is RadioButton rbtn)
                            rbtn.Checked = false;
                    }
                }
            }
        }
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Save();
            _action();
            
            student = null;
            if (!Duplicate.IsSuccess)
                return;

            if (result.IsSuccess && nCode.IsSuccess && studentCode.IsSuccess)
                ClearTxtsAndRbtns();
        }
        private void btnAdd_Return_Click(object sender, EventArgs e)
        {
            Save();
            if (!isEdit)
                _action?.Invoke();
            else
            {
                DialogResult = DialogResult.OK;
                return;
            }
                student = null;
            if (!Duplicate.IsSuccess)
                return;
            if (result.IsSuccess && nCode.IsSuccess && studentCode.IsSuccess) 
                this.Close();
        }
    }
}
