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

        OperationResult result, nCode,telNumber, Duplicate;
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
                btnAdd_Return.Text = "ذخیره";
                btnAdd_Return.Location = label6.Location;
                btnCancel.Location = label7.Location;
            }
        }
        private void Save()
        {
            Duplicate = null;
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
                Duplicate = teacherManager.isDuplicate(teacher);
                if (!Duplicate.IsSuccess)
                {
                    MessageBox.Show(Duplicate.Message);
                    return;
                }
                result = teacherManager.Add(teacher);


                if (result.IsSuccess)
                {
                    nCode = txtNationalCode.Text.NcodeValidation(); //اعتبارسنجی کدملی
                    telNumber = txtTelNumber.Text.TelNumberValidation();
                    if (!nCode.IsSuccess)
                    {
                        MessageBox.Show(nCode.Message);
                        teacherManager.RemoveTeacher(teacher);
                        return;
                    }
                    if (!telNumber.IsSuccess)
                    {
                           MessageBox.Show(telNumber.Message);
                           teacherManager.RemoveTeacher(teacher);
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
            _action();

            teacher = null;
            if (!Duplicate.IsSuccess)
                return;

            if (result.IsSuccess && nCode.IsSuccess &&telNumber.IsSuccess)
                ClearTxtsAndRbtns();
        }
        private void btnAdd_Return_Click(object sender, EventArgs e)
        {
            Save();
            teacher = null;
            if (!Duplicate.IsSuccess)
                return;
            if (!isEdit)
                _action?.Invoke();
            else
            {
                DialogResult = DialogResult.OK;
                return;
            }
            
            if (result.IsSuccess && nCode.IsSuccess && telNumber.IsSuccess)
                this.Close();
        }
    }
}
