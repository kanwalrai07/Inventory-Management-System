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
    public partial class Dealer_info : Form
    {


        SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True;Connect Timeout=30");
        public Dealer_info()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "  insert into Dealer_info Values('"+ textBox1.Text+"','"+textBox2.Text +"','"+textBox3.Text +"','"+textBox4.Text +"','"+textBox5.Text+"')   ";
            cmd.ExecuteNonQuery();

            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";


            dg();
            MessageBox.Show("Insert Record Succussfully");
        }

        private void Dealer_info_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open)
            {

                con.Close();

            }
             con.Open();
            dg();

        }
        public void dg()
        {

            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "  Select * from Dealer_info ";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;




        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id;
            id = Convert.ToInt32(dataGridView1.SelectedCells[0].Value.ToString());
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "  delete from  Dealer_info where id = '"+ id +"' ";
            cmd.ExecuteNonQuery();

            dg();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;

            int id;

            id = Convert.ToInt32(dataGridView1.SelectedCells[0].Value.ToString());

            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "  Select * from Dealer_info where id = '" + id + "' ";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {


                textBox6.Text = dr["Dealer_Name"].ToString();
                textBox7.Text = dr["Dealer_Company_Name"].ToString();
                textBox8.Text = dr["Contact"].ToString();
                textBox9.Text = dr["Address"].ToString();
                textBox10.Text = dr["City"].ToString();


            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            int id;

            id = Convert.ToInt32(dataGridView1.SelectedCells[0].Value.ToString());


            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "  update Dealer_info  set  Dealer_Name ='"+textBox6.Text +"',Dealer_Company_Name ='"+textBox7.Text +"' ,contact = '"+textBox8.Text +"', Address = '"+textBox9.Text +"' ,city ='"+textBox10.Text +"'  where id = '" + id + "' ";
            cmd.ExecuteNonQuery();


            panel2.Visible = false;
            dg();
        }
    }
}
