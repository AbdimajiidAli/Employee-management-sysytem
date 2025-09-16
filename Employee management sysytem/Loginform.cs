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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Employee_management_sysytem
{
    public partial class Loginform : Form
    {
        SqlConnection conn;
        public Loginform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;"))
                {
                    string query = "SELECT * FROM Signup WHERE Username = @Username AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", textBox3.Text); // Username from signup form
                        cmd.Parameters.AddWithValue("@Password", textBox4.Text); // Password from signup form

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count == 1)
                        {
                            Dashboard d = new Dashboard();
                            this.Hide();
                            d.Show();
                        }
                        else
                        {
                            MessageBox.Show("Incorrect username and password");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during login: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            signup signup = new signup();
            this.Hide();
            signup.Show();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
