using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDGV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            var FrmStudent = new FrmStudents();
            FrmStudent.ShowDialog();
        }
        private void btnTeachers_Click(object sender, EventArgs e)
        {
            var FrmTeacher=new FrmTeachers();
            FrmTeacher.ShowDialog();
        }
    }
}
