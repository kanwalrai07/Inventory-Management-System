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
    public partial class generrate_bill : Form
    {
        int j;
        int tot = 0;
        SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True;Connect Timeout=30");

        public generrate_bill()
        {
            InitializeComponent();
        }

        public void get_value(int i)
        {
            j = i;
        }

        private void generrate_bill_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            con.Open();

            DataSet1 ds = new DataSet1();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Select * from order_user where id = @id";
            cmd.Parameters.AddWithValue("@id", j);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds.DataTable1);

            SqlCommand cmd2 = con.CreateCommand();
            cmd2.CommandType = CommandType.Text;
            cmd2.CommandText = "Select * from order_items where order_id = @order_id";
            cmd2.Parameters.AddWithValue("@order_id", j);

            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
            da2.Fill(ds.DataTable2);

            tot = 0;
            foreach (DataRow dr2 in ds.DataTable2.Rows)
            {
                tot = tot + Convert.ToInt32(dr2["total"].ToString());
            }

            CrystalReport1 myreport = new CrystalReport1();
            myreport.SetDataSource(ds);
            myreport.SetParameterValue("total", tot.ToString());
            crystalReportViewer1.ReportSource = myreport;
        }
    }
}
