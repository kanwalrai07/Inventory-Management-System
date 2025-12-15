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
using System.Runtime.InteropServices;
using System.IO;

namespace inventory_Mangement_System
{
    public partial class add_new_user : Form
    {
        private const CommandType text = CommandType.Text;
        SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True;Connect Timeout=30;Encrypt=False");

        public add_new_user()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int i = 0;
            using (SqlConnection con = new SqlConnection($@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Application.StartupPath, "inventory.mdf")};Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                con.Open(); // Open the connection

                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO registration VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6)";
                    cmd.Parameters.AddWithValue("@Value1", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Value2", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Value3", textBox3.Text);
                    cmd.Parameters.AddWithValue("@Value4", textBox4.Text);
                    cmd.Parameters.AddWithValue("@Value5", textBox5.Text);
                    cmd.Parameters.AddWithValue("@Value6", textBox6.Text);

                    i = cmd.ExecuteNonQuery();
                }
            } // Connection will be closed automatically when leaving the using block

            if (i > 0)
            {
                MessageBox.Show("User Record inserted successfully.");
                Display();
            }
           
        

            
        
    
            else
            {

                SqlCommand cmd1 = con.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "insert into registration values('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "')";
                cmd1.ExecuteNonQuery();
                Display();


                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";

                MessageBox.Show("User Record insert Successfully");

            }

        }

        private void add_new_user_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            con.Open();
            Display();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public void Display()
        {

            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from registration";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

            private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


            int id;

            
            id=Convert.ToInt32(dataGridView1.SelectedCells[0].Value.ToString());

            SqlCommand cmd =con.CreateCommand();
            cmd.CommandType = text;
            cmd.CommandText = " Delete from registration where id = "+ id +"";
            cmd.ExecuteNonQuery();
            Display();
        }
    }
}
