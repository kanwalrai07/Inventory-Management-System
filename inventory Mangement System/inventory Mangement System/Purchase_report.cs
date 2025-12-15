using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace inventory_Mangement_System
{
    public partial class Purchase_report : Form
    {
        SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True");
        String query = "";

        public Purchase_report()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int i = 0;
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from purcase_master";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            foreach (DataRow dr in dt.Rows)
            {
                int productTotal;
                if (int.TryParse(dr["Product_total"].ToString(), out productTotal))
                {
                    i += productTotal;
                }
                else
                {
                    // Handle or log the error if the conversion fails
                    MessageBox.Show("Error: Invalid value in Product_total column.");
                    return;
                }
            }
            label3.Text = i.ToString();
            query = "select * from purcase_master";
        }

        private void Purchase_report_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            con.Open();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string startdate;
            string enddate;

            startdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            enddate = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            int i = 0;
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from purcase_master where purchase_date >= @startdate AND purchase_date <= @enddate";
            cmd.Parameters.AddWithValue("@startdate", startdate);
            cmd.Parameters.AddWithValue("@enddate", enddate);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            foreach (DataRow dr in dt.Rows)
            {
                int productTotal;
                if (int.TryParse(dr["Product_total"].ToString(), out productTotal))
                {
                    i += productTotal;
                }
                else
                {
                    // Handle or log the error if the conversion fails
                    MessageBox.Show("Error: Invalid value in Product_total column.");
                    return;
                }
            }
            label3.Text = i.ToString();
            query = $"select * from purcase_master where purchase_date >= '{startdate}' AND purchase_date <= '{enddate}'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            generate_Purchase_report gpr = new generate_Purchase_report();
            gpr.get_value(query.ToString());
            gpr.Show();
        }
    }
}
