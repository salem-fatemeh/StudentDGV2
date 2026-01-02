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

        OperationResult result  ,studentCode;
        OperationResult<Student> duplicate;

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
                btnAdd_Return.Text = Messages.Save;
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
                duplicate = studentManager.isDuplicate(student);
                if (duplicate.IsSuccess && duplicate.Data==null)
                {
                    MessageBox.Show(duplicate.Message);
                    return;
                }

                if (student.IsValid)
                {
                    studentCode = txtStudentCode.Text.StudentCodeValidation();

                    if (!studentCode.IsSuccess)
                    {
                        MessageBox.Show(studentCode.Message);
                        studentManager.RemoveStudent(student);
                        return;
                    }
                    studentManager.Add(student);

                }
                else
                {
                    MessageBox.Show(student.Error);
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
            if (student.IsValid && studentCode.IsSuccess)
            {
                _action();

                student = null;
                if (duplicate.IsSuccess && duplicate.Data == null)
                    return;
                ClearTxtsAndRbtns();
            }
            else
            {
                student = null;
                return;
            }
        }
        private void btnAdd_Return_Click(object sender, EventArgs e)
        {
            Save();
            if (student.IsValid && studentCode.IsSuccess)
            {
                if (!isEdit)
                    _action?.Invoke();
                else
                {
                    DialogResult = DialogResult.OK;
                    return;
                }
                student = null;
                if (duplicate.IsSuccess && duplicate.Data == null)
                    return;
                this.Close();
            }
            else
            {
                student = null;
                return;
            }
        }
    }
}
