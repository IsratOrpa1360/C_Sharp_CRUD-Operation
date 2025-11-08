using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUDYT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=Orpa\\SQLEXPRESS;Initial Catalog=CarInfo;Integrated Security=True;TrustServerCertificate=True");
            con.Open();
            
            SqlCommand command = new SqlCommand(
    "INSERT INTO Car_Info values (" + int.Parse(textBox1.Text) + ",'" + textBox2.Text + "','" + comboBox1.Text + "','" + textBox3.Text + "', GETDATE() , GETDATE())", con);
             
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted.");
            con.Close();
            BindData();
        }
        
       
            void BindData()
            {
                SqlConnection con = new SqlConnection("Data Source=Orpa\\SQLEXPRESS;Initial Catalog=CarInfo;Integrated Security=True;TrustServerCertificate=True");
                SqlCommand command = new SqlCommand("select * from Car_Info", con);
                SqlDataAdapter sd = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;
            }


        

        private void Form1_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=Orpa\\SQLEXPRESS;Initial Catalog=CarInfo;Integrated Security=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand command = new SqlCommand("update Car_Info set Design = '"+textBox2.Text+ "',Color = '"+comboBox1.Text+ "', ElementName = '" + textBox3.Text+ "', UpdateDate = '"+DateTime.Parse(dateTimePicker1.Text)+ "' where CarId = '" + int.Parse ( textBox1.Text)+"' ", con);
            command.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Successfully Updated ");
            BindData();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (textBox1.Text != "")
            {
                if (MessageBox.Show("Are you Sure to Delete ?" , "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                    SqlConnection con = new SqlConnection("Data Source=Orpa\\SQLEXPRESS;Initial Catalog=CarInfo;Integrated Security=True;TrustServerCertificate=True");
                    con.Open();
                    SqlCommand command = new SqlCommand("Delete Car_Info where CarId = '" + int.Parse(textBox1.Text) + "'", con);
                    command.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Successfully Deleted ");
                    BindData();
                }
            }
            else {
                MessageBox.Show("Put Card Id");
            
            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=Orpa\\SQLEXPRESS;Initial Catalog=CarInfo;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand command = new SqlCommand("select * from Car_Info where CarId = '"+int.Parse(textBox1.Text)+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;

        }
    }
}
