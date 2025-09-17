using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hardware
{
    public partial class items : Form
    {
        Myprojectcontext database = new Myprojectcontext();
        public items()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            item i = new item();
         //   i.ItemId= txtid.Text;
            i.name = txtitem.Text;
            i.price = double.Parse(txtprice.Text);
            database.items.Add(i);
            database.SaveChanges();
            FillGrid();
            MessageBox.Show("item added");

        }

        private void items_Load(object sender, EventArgs e)
        {
            FillCombo();
            FillGrid();
        }

        private void FillCombo()
        {
            cbcat.DataSource = database.items.ToList();
            cbcat.DisplayMember = "name";
            cbcat.ValueMember = "Id";
        }

        private void FillGrid()
        {
            dataGridView1.DataSource = database.items.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(cbcat.SelectedValue.ToString());
            var item = database.items.Where(a => a.Id == id).FirstOrDefault();
            item.name = txtitem.Text;
            item.price = double.Parse(txtprice.Text);
            database.SaveChanges();
            FillGrid();
            FillCombo();
            MessageBox.Show("item updated");


        }

        private void cbcat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbcat_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int id=int.Parse(cbcat.SelectedValue.ToString());
            var item = database.items.Where(a => a.Id == id).FirstOrDefault();
            txtitem.Text = item.name;
            txtprice.Text = item.price.ToString();


        }
    }
}
