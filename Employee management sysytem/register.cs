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
    public partial class register : Form
    {
        public register()
        {
            InitializeComponent();
            showtable();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;");

        private void showtable()
        {
            conn.Open();
            string query = "SELECT * FROM register";
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dgv.DataSource = ds.Tables[0];
            conn.Close();
           



        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into register ( Empname ,Addres,DOJ,Tell,Department,Degree,Gender)values (@em,@Ad,@DJ,@tell,@dp,@dg,@gd)", conn);
            cmd.Parameters.AddWithValue("@em", Empname.Text);
            cmd.Parameters.AddWithValue("@Ad", Address.Text);
            cmd.Parameters.AddWithValue("@DJ", DOJ.Value.Date);
            cmd.Parameters.AddWithValue("@tell", Telephone.Text);
            cmd.Parameters.AddWithValue("@dp", comboBox1.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@dg", comboBox2.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@gd", comboBox3.SelectedItem.ToString());
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data has been saved");



            conn.Close();
            showtable();
        }

        private void register_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'employeeDataSet.register' table. You can move, or remove it, as needed.
            this.registerTableAdapter.Fill(this.employeeDataSet.register);

        }
        //start for update
        int key = 0;
        private void dgv_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgv.SelectedRows.Count >= 0)
                {
                    Empname.Text = dgv.SelectedRows[0].Cells[1].Value.ToString();
                    Address.Text = dgv.SelectedRows[0].Cells[2].Value.ToString();
                    DOJ.Text = dgv.SelectedRows[0].Cells[3].Value.ToString();
                    Telephone.Text = dgv.SelectedRows[0].Cells[4].Value.ToString();
                    comboBox1.Text = dgv.SelectedRows[0].Cells[5].Value.ToString();
                    comboBox2.Text = dgv.SelectedRows[0].Cells[6].Value.ToString();
                    comboBox3.Text = dgv.SelectedRows[0].Cells[7].Value.ToString();

                    if (Empname.Text == "")
                    {
                        key = 0;

                    }
                    else
                    {
                        key = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value.ToString());
                    }
                }
                else
                {
                    // Handle the case where no rows are selected
                    MessageBox.Show("No rows selected.");
                }

            }
            catch (Exception ex)
            {

             MessageBox.Show("An error occurred while processing the selected row: " + ex.Message);

            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("update register set Empname= @em,Addres=@Ad,DOJ=@DJ,Tell=@tell,Department=@dp,Degree=@dg,Gender=@gd where EmpID=@ED", conn);
            cmd.Parameters.AddWithValue("@ED", key);
            cmd.Parameters.AddWithValue("@em", Empname.Text);
            cmd.Parameters.AddWithValue("@Ad", Address.Text);
            cmd.Parameters.AddWithValue("@DJ", DOJ.Value.Date);
            cmd.Parameters.AddWithValue("@tell", Telephone.Text);
            cmd.Parameters.AddWithValue("@dp", comboBox1.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@dg", comboBox2.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@gd", comboBox3.SelectedItem.ToString());
            
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data has been Updated");

            conn.Close();
            showtable();





        }

        private void button3_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(" delete from register where EmpID=@ED", conn );
            cmd.Parameters.AddWithValue("@ED", key);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data has been Deleted");
            conn.Close();
            showtable();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Clear the text of the TextBox controls
            Empname.Text = string.Empty;
            Address.Text = string.Empty;
            Telephone.Text = string.Empty;

            // Reset the DateTimePicker to the current date
            DOJ.Value = DateTime.Now;

            // Clear the selection of the ComboBox controls
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Dashboard ld = new Dashboard();
            this.Hide();
            ld.Show();

        }
    }
}
