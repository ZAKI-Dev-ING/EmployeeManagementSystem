using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class LV : Form
    {
        ListViewItem Edititem;
        public LV(ListViewItem item)
        {
            InitializeComponent();
             Edititem = item;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cinfirm Information ?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {  Edititem.SubItems[1].Text=txtName.Text;
           
                Edititem.SubItems[2].Text=txtDateBirth.Text.ToString();
                Edititem.SubItems[3].Text = txtSalary.Text.ToString();
                this.Close();
            }

        }

      
    }
}
