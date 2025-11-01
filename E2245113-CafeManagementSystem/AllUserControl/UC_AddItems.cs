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
    public partial class UC_AddItems : UserControl
    {
        function fn = new function();
        String query;
        public UC_AddItems()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // Validate inputs first (optional)
            if (txtItemName.Text == "" || txtCategory.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields before adding the item.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build the SQL query (like in the video)
            query = "INSERT INTO items (name, category, price) VALUES ('"
                    + txtItemName.Text + "', '"
                    + txtCategory.Text + "', '"
                    + txtPrice.Text + "')";

            // Call your function class
            fn.setData(query);

            // Optional: clear the input fields
            clearAll();

        }
        public void clearAll()
        {
            txtItemName.Clear();
            txtCategory.SelectedIndex = -1;
            txtPrice.Clear();
        }

        private void UC_AddItems_Leave(object sender, EventArgs e)
        {
            clearAll();
        }

        private void UC_AddItems_Load(object sender, EventArgs e)
        {

        }
    }
}
