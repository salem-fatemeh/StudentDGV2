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
    public partial class FrmStudents : Form
    {
        StudentManager studentManager = new StudentManager();
        public FrmStudents()
        {
            InitializeComponent();
        }

        private void FrmPersons_Load(object sender, EventArgs e)
        {
            FillDGV();
        }

        private void FillDGV()
        {
            dgvStudent.DataSource = studentManager.GetStudent().ToList();
            dgvStudent.BuildColumn<Student>();
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            

            if (e.ColumnIndex == dgvStudent.Columns[ColDelete.Name].Index)
            {
                var result = AlertHelper.Question("Are you sure to delete this student?");
                if (result == DialogResult.No)
                    return;

                var student = dgvStudent.Rows[e.RowIndex].DataBoundItem as Student;
                if (student != null)
                {
                    studentManager.RemoveStudent(student);
                    FillDGV();
                }
            }
            else if (e.ColumnIndex == dgvStudent.Columns[ColEdit.Name].Index)
            {
                var student = dgvStudent.Rows[e.RowIndex].DataBoundItem as Student;
                var frmNewStudent = new FrmStudent(FillDGV)
                {
                    Text = $"{Messages.Edit}{student.FullName}",
                    student = student
                };
                if (frmNewStudent.ShowDialog() == DialogResult.OK)
                {
                    FillDGV();
                }
            }
        }
        private void btnNewStudent_Click(object sender, EventArgs e)
        {
            var frmNewStudent = new FrmStudent(FillDGV)
            {
                Text = Messages.NewStudent
                
            };
            frmNewStudent.Show();
        }
    }
}
