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
    public partial class FrmTeachers : Form
    {
        TeacherManager teacherManager = new TeacherManager();
        private void FrmTeachers_Load(object sender, EventArgs e)
        {
            FillDGV();
        }
        public FrmTeachers()
        {
            InitializeComponent();
        }

        private void FillDGV()
        {
            dgvTeacher.DataSource = teacherManager.GetTeacher().ToList();
            dgvTeacher.BuildColumn<Teacher>();
        }
        private void dgvTeacher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == dgvTeacher.Columns[ColDelete.Name].Index)
            {
                var result = AlertHelper.Question("Are you sure to delete this teacher?");
                if (result == DialogResult.No)
                    return;

                var teacher = dgvTeacher.Rows[e.RowIndex].DataBoundItem as Teacher;
                if (teacher != null)
                {
                    teacherManager.RemoveTeacher(teacher);
                    FillDGV();
                }
            }
            else if (e.ColumnIndex == dgvTeacher.Columns[ColEdit.Name].Index)
            {
                var teacher = dgvTeacher.Rows[e.RowIndex].DataBoundItem as Teacher;
                var frmNewTeacher = new FrmTeacher(FillDGV)
                {
                    Text = $"ویرایش{teacher.FullName}",
                    teacher = teacher
                };
                if (frmNewTeacher.ShowDialog() == DialogResult.OK)
                {
                    FillDGV();
                }
            }
        }
        private void btnNewTeacher_Click(object sender, EventArgs e)
        {
            var frmNewTeacher = new FrmTeacher(FillDGV)
            {
                Text = "شخص جدید"

            };
            frmNewTeacher.Show();
        }

        
    }
}
