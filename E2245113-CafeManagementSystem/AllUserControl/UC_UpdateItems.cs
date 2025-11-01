using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace E2245113_CafeManagementSystem.AllUserControl
{   
    
    public partial class UC_UpdateItems : UserControl
    {   
        function fn = new function();
        String query;
        public UC_UpdateItems()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Make sure an item is selected
            if (id == 0)
            {
                MessageBox.Show("Please select an item to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Make sure all fields are filled
            if (txtName.Text == "" || txtCategory.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields before updating.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build the query like the tutorial (simple version)
            query = "UPDATE items SET name='" + txtName.Text +
                    "', category='" + txtCategory.Text +
                    "', price='" + txtPrice.Text +
                    "' WHERE iid=" + id;

            // Execute update
            fn.setData(query);

            // Optional: reload the table after update
            query = "SELECT * FROM items";
            loadData(query);

            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();

        }

        private void UC_UpdateItems_Load(object sender, EventArgs e)
        {
            // optional DataGridView polish
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // like the image: load everything on open
            query = "SELECT * FROM items";
            loadData(query);

        }

        public void loadData(string qur)
        {
            query = qur;
            DataSet ds = fn.getData(query);          // uses your MySQL helper
            dataGridView1.DataSource = ds.Tables[0];

            // Optional: nicer headers (if your columns are iid, name, category, price)
            if (dataGridView1.Columns.Count > 0)
            {
                if (dataGridView1.Columns["iid"] != null) dataGridView1.Columns["iid"].HeaderText = "ID";
                if (dataGridView1.Columns["name"] != null) dataGridView1.Columns["name"].HeaderText = "Item Name";
                if (dataGridView1.Columns["category"] != null) dataGridView1.Columns["category"].HeaderText = "Category";
                if (dataGridView1.Columns["price"] != null) dataGridView1.Columns["price"].HeaderText = "Unit Price";
            }
        }

        private void txtSearchItem_TextChanged(object sender, EventArgs e)
        {
            query = "SELECT * FROM items WHERE name LIKE '" + txtSearchItem.Text + "%'";
            loadData(query);
        }

        int id;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Get the id (first column)
            id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());

            // Get other values
            string name = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            string category = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            string price = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            // Assign to controls
            txtName.Text = name;
            txtCategory.Text = category;     // works if txtCategory is ComboBox
            txtPrice.Text = price;
        }
    }
}
