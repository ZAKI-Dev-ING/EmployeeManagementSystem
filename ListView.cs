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
    public partial class ListView : Form
    {
        public ListView()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(txtName.Text)
                ||!txtDateBirth.MaskCompleted )
              return;
            if (MessageBox.Show("Cinfirm Information ?", "Confirm", MessageBoxButtons.OKCancel, 
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
           ListViewItem item = new ListViewItem(txtId.Text);
            
            if(radMale.Checked)
                item.ImageIndex = 0;

            else
                item.ImageIndex = 1;

            item.SubItems.Add(txtName.Text.Trim());
            item.SubItems.Add((txtDateBirth.Text.Trim()));
            item.SubItems.Add(txtSalary.Text.Trim());
            listView1.Items.Add(item);
            txtId.Clear();
            txtName.Clear();
            txtDateBirth.Clear();
            txtSalary.Clear();

                txtId.Focus();
            }
            
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0 &&listView1.SelectedItems.Count>0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
            
        }

     

        private void btnFillRandom_Click(object sender, EventArgs e)
        {
            int Count = listView1.Items.Count;
            for (int i =( Count+1); i <= (Count+10); i++)
            {
                ListViewItem item = new ListViewItem(i.ToString());
                if(i%2==0)
                    item.ImageIndex = 0;
                else
                    item.ImageIndex = 1;
                item.SubItems.Add("Prsonne"+i);
                item.SubItems.Add("1/1/2026");
                item.SubItems.Add(2000.ToString());
                listView1.Items.Add(item);

            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                Form frm = new LV(listView1.SelectedItems[0]);
                frm.Show();
            }
        }

      



        private void btnSearch_Click(object sender, EventArgs e)
        {
            ListViewItem itemSearch = new ListViewItem();
            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Text==txtSearchId.Text)
                {
                    itemSearch = item;
                }
            }
            lbIDSearch.Text = itemSearch.Text;
            lbNameSearch.Text = itemSearch.SubItems[1].Text;
            lbDateSearch.Text = itemSearch.SubItems[2].Text;
            lbSalarySearch.Text = itemSearch.SubItems[3].Text;

            int index = itemSearch.ImageIndex;
            pbImageSearch.BackgroundImage = listView1.SmallImageList.Images[index];


        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                lbID.Text = listView1.SelectedItems[0].Text;
                lbName.Text = listView1.SelectedItems[0].SubItems[1].Text;
                lbDate.Text = listView1.SelectedItems[0].SubItems[2].Text;
                lbSalary.Text = listView1.SelectedItems[0].SubItems[3].Text;

                int index = listView1.SelectedItems[0].ImageIndex;
                pbImage.BackgroundImage = listView1.SmallImageList.Images[index];

            }
        }
    }
}
