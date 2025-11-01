using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E2245113_CafeManagementSystem
{
    internal class function
    {
        // use your actual settings here
        private readonly string _conn =
            "Server=localhost;Port=3306;Database=restro;User Id=root;Password=;";

        // ---- same as tutorial: returns a connection
        protected MySqlConnection getConnection()
        {
            MySqlConnection con = new MySqlConnection();
            con.ConnectionString = _conn;     // tutorial uses .ConnectionString assignment
            return con;
        }

        // ---- same as tutorial: getData(string query) -> DataSet
        public DataSet getData(string query)
        {
            MySqlConnection con = getConnection();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        // ---- same as tutorial: setData(string query) -> void + MessageBox
        public void setData(string query)
        {
            MySqlConnection con = getConnection();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;
            con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Data Processed Successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}
