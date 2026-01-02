using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentDGV
{
    public partial class FrmTeacher : Form
    {
        TeacherManager teacherManager;
        public Teacher teacher { get; set; }

        OperationResult result, nCode,telNumber;
        OperationResult<Teacher> duplicate;
        bool isEdit = false;

        Action _action;
        public FrmTeacher(Action action)
        {
            InitializeComponent();
            teacherManager = new TeacherManager();
            _action = action;
        }

        private void FrmTeacher_Load(object sender, EventArgs e)
        {
            if (teacher != null)
            {
                txtName.Text = teacher.FirstName;
                txtLastName.Text = teacher.LastName;
                txtNationalCode.Text = teacher.NationalCode;
                txtTelNumber.Text = teacher.TelNumber;
                txtAddress.Text= teacher.Address;

                if (teacher.Gender == Genders.Man)
                    rbtnMan.Checked = true;
                else if (teacher.Gender == Genders.Woman)
                    rbtnWoman.Checked = true;

                btnAdd.Visible = false;
                btnAdd_Return.Text = Messages.Save;
                btnAdd_Return.Location = label6.Location;
                btnCancel.Location = label7.Location;
            }
        }
        private void Save()
        {
            result = null;
            if (teacher == null)
            {
                teacher = new Teacher();
            }
            else
            {
                isEdit = true;
            }
            teacher.FirstName = txtName.Text;
            teacher.LastName = txtLastName.Text;
            teacher.NationalCode = txtNationalCode.Text;
            teacher.TelNumber = txtTelNumber.Text;
            teacher.Address = txtAddress.Text;

            if (!isEdit)
            {
                duplicate = teacherManager.isDuplicate(teacher);
                if (duplicate.IsSuccess && duplicate.Data == null)
                {
                    MessageBox.Show(duplicate.Message);
                    return;
                }

                if (teacher.IsValid)
                {
                    telNumber = txtTelNumber.Text.TelNumberValidation();
                    if (!telNumber.IsSuccess)
                    {
                           MessageBox.Show(telNumber.Message);
                           teacherManager.RemoveTeacher(teacher);
                           return;
                    }
                    teacherManager.Add(teacher);
                }
                else
                {
                    MessageBox.Show(teacher.Error);
                    return;
                }

            }

            if (rbtnMan.Checked)
                teacher.Gender = Genders.Man;
            else if (rbtnWoman.Checked)
                teacher.Gender = Genders.Woman;
            else
                teacher.Gender = Genders.Unknown;

            if (rbtnAccounting.Checked)
                teacher.teachingField = TeachingField.accounting;
            else if (rbtnComputer.Checked)
                teacher.teachingField = TeachingField.computer;
            else if (rbtnGraphic.Checked)
                teacher.teachingField = TeachingField.graphics;
            else
                teacher.teachingField = TeachingField.unknown;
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
            if (teacher.IsValid && telNumber.IsSuccess)
            {
                _action();

                teacher = null;
                if (duplicate.IsSuccess && duplicate.Data == null)
                    return;
                ClearTxtsAndRbtns();
            }
            else
            {
                teacher = null;
                return;
            }
        }
        private void btnAdd_Return_Click(object sender, EventArgs e)
        {
            Save();

            if (teacher.IsValid && telNumber.IsSuccess)
            {
                if (!isEdit)
                    _action?.Invoke();
                else
                {
                    DialogResult = DialogResult.OK;
                    return;
                }

                teacher = null;
                if (duplicate.IsSuccess && duplicate.Data == null)
                    return;
                this.Close();
            }
            else
            {
                teacher = null;
                return;
            }
                
        }
    }
}
