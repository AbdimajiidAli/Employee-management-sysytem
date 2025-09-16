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

namespace Employee_management_sysytem
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            countempnumbers();
            Degree();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;");
        private void countempnumbers()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count (*) from register",conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            empnum.Text = dt.Rows[0][0].ToString();

            conn.Close();
        }

        string pass = "PHD" ;
        private void Degree()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count (*) from register where Degree='"+pass+"'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            Dnum.Text = dt.Rows[0][0].ToString();

            conn.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            register r = new register();
            this.Hide();
            r.Show();
        } private void pictureBox2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            this.Hide();
            dashboard.Show();   
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
      
        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Loginform b = new Loginform();
            this .Hide();
            b.Show();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Attendence t = new Attendence();
            this.Hide();
            t.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Salaryform salaryform = new Salaryform();
            this .Hide(); 
            salaryform.Show();    
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
