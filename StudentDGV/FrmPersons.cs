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
    public partial class FrmPersons : Form
    {
        PersomManager personManager = new PersomManager();
        public FrmPersons()
        {
            InitializeComponent();
        }

        private void FrmPersons_Load(object sender, EventArgs e)
        {
            FillDGV();
        }

        private void FillDGV()
        {
            dgvPersons.DataSource = personManager.GetPersons().ToList();
        }

        private void dgvPersons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == dgvPersons.Columns[ColDelete.Name].Index)
            {
                var result = AlertHelper.Question("Are you sure to delete this person?");
                if (result == DialogResult.No)
                    return;

                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                if (person != null)
                {
                    personManager.RemovePerson(person);
                    FillDGV();
                }
            }
            else if (e.ColumnIndex == dgvPersons.Columns[ColEdit.Name].Index)
            {
                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                var frmNewPerson = new FrmPerson()
                {
                    Text = $"ویرایش{person.FullName}",
                    Person=person
                };
                if (frmNewPerson.ShowDialog() == DialogResult.OK)
                {
                    FillDGV();
                }
            }
        }
        private void btnNewPerson_Click(object sender, EventArgs e)
        {
            var frmNewPerson = new FrmPerson()
            {
                Text = "شخص جدید"
            };
            if(frmNewPerson.ShowDialog()==DialogResult.OK)
            {
                FillDGV();
            }
        }
    }
}
