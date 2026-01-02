using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDGV
{
    internal static class DgvExtentions
    {
        public static void BuildColumn<T>(this DataGridView dgv)
        {
            
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();
            
            var properties=typeof(T).GetProperties();
            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColEdit",
                HeaderText = "ویرایش",
                UseColumnTextForButtonValue = true,
            });
            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColDelete",
                HeaderText = "حذف",
                UseColumnTextForButtonValue = true,
            });
            foreach ( var p in properties )
            {
                var attr = p.GetCustomAttribute<DgvDisplayNameAttribute>(true);
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = p.Name,
                    HeaderText = attr? .DisplayName??p.Name,
                    Name = p.Name,
                });
                dgv.Columns[p.Name].Visible = !string.IsNullOrEmpty(attr?.DisplayName);
            }
            

        }
    }
}
