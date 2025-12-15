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



    public partial class generate_Purchase_report : Form
    {
        SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True;Connect Timeout=30");
        string j;
        int tot = 0;
        public void get_value(string i)
        {
            j = i;
        }
        public generate_Purchase_report()
        {
            InitializeComponent();
        }



        private void generate_Purchase_report_Load(object sender, EventArgs e)
        {
            if (con.State == System.Data.ConnectionState.Open) { 
            
              con.Close();
            
            }
            con.Open();

            DataSet2 ds = new DataSet2();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =  j ;
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds.DataTable1);
            da.Fill(dt);
            tot = 0;
            foreach (DataRow dr in dt.Rows)
            {
                tot = tot + Convert.ToInt32(dr["Product_total"].ToString());
            }
            CrystalReport2 myreport = new CrystalReport2();
            myreport.SetDataSource(ds);
            myreport.SetParameterValue("total", tot.ToString());
            crystalReportViewer1.ReportSource = myreport;
        }
    }
}
