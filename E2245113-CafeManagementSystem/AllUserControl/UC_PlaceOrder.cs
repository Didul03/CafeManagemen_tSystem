using DGVPrinterHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E2245113_CafeManagementSystem.AllUserControl
{
    public partial class UC_PlaceOrder : UserControl
    {
        function fn = new function();
        String query;

        public UC_PlaceOrder()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

            string category = comboCategory.Text?.Trim() ?? "";

            if (string.Equals(category, "All", StringComparison.OrdinalIgnoreCase) || category == "")
            {
                query = "SELECT name FROM items ORDER BY name";
            }
            else
            {
                query = "SELECT name FROM items WHERE category = '" + category + "' ORDER BY name";
            }

            showItems(query);

        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {

            string category = comboCategory.Text?.Trim() ?? "";
            string term = textSearch.Text?.Trim() ?? "";

            // base query + filters
            if (string.Equals(category, "All", StringComparison.OrdinalIgnoreCase) || category == "")
            {
                // no category filter
                query = "SELECT name FROM items WHERE name LIKE '%" + term + "%' ORDER BY name";
            }
            else
            {
                // filter by category + search term
                query = "SELECT name FROM items " +
                        "WHERE category = '" + category + "' AND name LIKE '%" + term + "%' " +
                        "ORDER BY name";
            }
            showItems(query);
     
        }

        private void showItems(String query)
        {
            listBox1.Items.Clear();

            DataSet ds = fn.getData(query);
            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    listBox1.Items.Add(ds.Tables[0].Rows[i][0].ToString());
                }
            }

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtQuantityUpDown.ResetText();
            txtTotal.Clear();

            try
            {
                // Get selected item text
                string selectedItem = listBox1.GetItemText(listBox1.SelectedItem);
                txtItemName.Text = selectedItem;

                // Query item price from database
                query = "SELECT price FROM items WHERE name = '" + selectedItem + "'";
                DataSet ds = fn.getData(query);

                // Update price field
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    txtPrice.Text = ds.Tables[0].Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading item price: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtQuantityUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrice.Text, out decimal unitPrice))
            {
                decimal lineTotal = unitPrice * txtQuantityUpDown.Value;
                txtTotal.Text = lineTotal.ToString("0.##");
            }
            else
            {
                txtTotal.Clear();
            }
        }

        decimal grandTotal = 0m;
        private int selectedRowIndex = -1;
        private decimal selectedLineTotal = 0m;
        
        private void btnAddtoCart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Please select an item first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtQuantityUpDown.Value < 1)
            {
                MessageBox.Show("Minimum quantity needs to be 1.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal unitPrice))
            {
                MessageBox.Show("Invalid price.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int qty = (int)txtQuantityUpDown.Value;
            decimal lineTotal = unitPrice * qty;
            txtTotal.Text = lineTotal.ToString("0.##");

            // add row: [0]=Item, [1]=Unit Price, [2]=Qty, [3]=Line Total
            int idx = dataGridView1.Rows.Add();
            var row = dataGridView1.Rows[idx];
            row.Cells[0].Value = txtItemName.Text;
            row.Cells[1].Value = unitPrice.ToString("0.##");
            row.Cells[2].Value = qty;
            row.Cells[3].Value = lineTotal.ToString("0.##");

            // update grand total from grid (robust)
            RecalculateGrandTotal();

            // clear inputs for next add
            ClearOrderInputs();
        }

        private void ClearOrderInputs()
        {
            txtItemName.Clear();
            txtPrice.Clear();
            txtTotal.Clear();
            txtQuantityUpDown.Value = 1;
            listBox1.ClearSelected(); // if you use the list for picking items
        }

        int amount = 0;
        int total = 0;



        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= dataGridView1.Rows.Count)
            {
                MessageBox.Show("Please select a row to remove.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!dataGridView1.Rows[selectedRowIndex].IsNewRow)
                dataGridView1.Rows.RemoveAt(selectedRowIndex);

            RecalculateGrandTotal();   // keeps total correct even for multiple selections/edits
            selectedRowIndex = -1;
        }

        private void RecalculateGrandTotal()
        {
            decimal sum = 0m;
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if (r.IsNewRow) continue;
                if (decimal.TryParse(Convert.ToString(r.Cells[3].Value), out var lt))
                    sum += lt;
            }
            labelTotalAmount.Text = "Rs. " + sum.ToString("0.##");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRowIndex = -1;
            selectedLineTotal = 0m;

            // ignore header/new row clicks
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            var cellVal = row.Cells[3].Value;  // column 3 = Line Total
            if (cellVal != null && decimal.TryParse(Convert.ToString(cellVal), out var lt))
            {
                selectedRowIndex = e.RowIndex;
                selectedLineTotal = lt;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var printer = new DGVPrinter();
            printer.Title = "Customer Bill";
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Total Payable Amount : " + labelTotalAmount.Text;
            printer.FooterSpacing = 15;

            // Print your grid
            printer.PrintDataGridView(dataGridView1);

            // Clear after printing
            dataGridView1.Rows.Clear();
            grandTotal = 0m;
            labelTotalAmount.Text = "Rs. 0.00";


        }
    }
}
