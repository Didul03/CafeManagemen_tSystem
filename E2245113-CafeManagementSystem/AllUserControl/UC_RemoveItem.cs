using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E2245113_CafeManagementSystem.AllUserControl
{
    public partial class UC_RemoveItem : UserControl
    {
        function fn = new function();
        String query;
        int id;
        public UC_RemoveItem()
        {
            InitializeComponent();
        }

        private void UC_RemoveItem_Load(object sender, EventArgs e)
        {
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // initial load
            loadData();
        }
        public void loadData()
        {
            query = "SELECT iid, name, category, price FROM items ORDER BY iid DESC";
            DataSet ds = fn.getData(query);
            dataGridView1.DataSource = ds.Tables[0];

            // optional: nicer headers
            if (dataGridView1.Columns["iid"] != null) dataGridView1.Columns["iid"].HeaderText = "ID";
            if (dataGridView1.Columns["name"] != null) dataGridView1.Columns["name"].HeaderText = "Item Name";
            if (dataGridView1.Columns["category"] != null) dataGridView1.Columns["category"].HeaderText = "Category";
            if (dataGridView1.Columns["price"] != null) dataGridView1.Columns["price"].HeaderText = "Unit Price";
        }

        public void loadData(string qur)
        {
            query = qur;
            DataSet ds = fn.getData(query);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void txtSearchItem_TextChanged(object sender, EventArgs e)
        {
            query = "SELECT iid, name, category, price FROM items " +
        "WHERE name LIKE '" + txtSearchItem.Text + "%' ORDER BY iid DESC";
            loadData(query);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // ignore header clicks
            if (e.RowIndex < 0) return;

            // read the id from first column
            id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);

            if (MessageBox.Show("Delete item?", "Important Message",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                query = "DELETE FROM items WHERE iid = " + id;
                fn.setData(query);   //  helper shows the success MessageBox
                loadData();          // refresh the grid
            }
        }
    }
}
