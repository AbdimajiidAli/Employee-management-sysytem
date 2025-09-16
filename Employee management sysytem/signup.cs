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
    public partial class signup : Form
    {
        public signup()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;"))
                {
                    string insertQuery = @"INSERT INTO [dbo].[Signup]
                               ([Firstname],[Lastname],[Gender],[Questions],[Answers],[Username],[Password])
                               VALUES (@Firstname, @Lastname, @Gender, @Questions, @Answers, @Username, @Password)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Firstname", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Lastname", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Gender", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Questions", comboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Answers", textBox6.Text);
                        cmd.Parameters.AddWithValue("@Username", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Password", textBox4.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Signup Successfully");

                        // After signup, move to the login part
                        Loginform l=new Loginform();
                        this.Hide ();
                        l.Show ();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Loginform l=new Loginform(); 
            this.Hide ();
            l.Show ();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

