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
    public partial class FrmPerson : Form
    {
        PersomManager persomManager;
        public Person Person { get; set; }
        public FrmPerson()
        {
            InitializeComponent();
            persomManager=new PersomManager();
        }
        private void FrmPerson_Load(object sender, EventArgs e)
        {
            if(Person!=null)
            {
                txtName.Text = Person.FirstName;
                txtLastName.Text= Person.LastName;
                txtNationalCode.Text= Person.NationalCode;

                if (Person.Gender == Genders.man)
                    rbtnMan.Checked = true;
                else if(Person.Gender==Genders.woman)
                    rbtnWoman.Checked=true;
                else
                    rbtnUnknown.Checked=true;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool isEdit=false;
            if (Person == null)
            {
                Person = new Person();
            }
            else
            { 
                isEdit = true;
            }
           
            Person.FirstName = txtName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = txtNationalCode.Text;  
            var result=Person.Validation(); //اعتبارسنجی

            if(result.IsSuccess)
            { 
                var nCode = txtNationalCode.Text.Ncodevalidation(); //اعتبارسنجی کدملی
                if (!nCode.IsSuccess)
                {
                    MessageBox.Show(nCode.Message);
                    Person = null;
                    return;
                }
            }

            else
            {
                MessageBox.Show(result.Message);
                Person=null;
                return;
            }
            
            if (rbtnMan.Checked)
                Person.Gender = Genders.man;
            else if (rbtnWoman.Checked)
                Person.Gender = Genders.woman;
            else
                Person.Gender = Genders.unknown;

            if(!isEdit)
                persomManager.Add(Person);
            DialogResult = DialogResult.OK;
        }

        
    }
}
