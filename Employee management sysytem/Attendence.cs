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


namespace Employee_management_sysytem
{
    public partial class Attendence : Form
    {

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;");
        private void getemploye()
        {
            conn.Open();
            string query = "SELECT * FROM Attendance";
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dgv.DataSource = ds.Tables[0];
            conn.Close();
        }
     
        public Attendence()
        {
            InitializeComponent();
            LoadEmployees();
            ShowAttendance();
        }

        private void LoadEmployees()
        {
            conn.Open();
            string query = "SELECT EmpID, Empname FROM register";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            // Bind EmpID ComboBox
            cbEmpID.DataSource = dt;
            cbEmpID.DisplayMember = "EmpID";
            cbEmpID.ValueMember = "EmpID";

            // Bind Empname ComboBox
            cbEmpname.DataSource = dt;
            cbEmpname.DisplayMember = "Empname";
            cbEmpname.ValueMember = "EmpID";

            conn.Close();
        }
        private void ShowAttendance()
        {
            conn.Open();
            string query = @"
                SELECT A.AttendanceID, A.EmpID, A.Empname, A.Date, A.Status 
                FROM Attendance A
                JOIN register R ON A.EmpID = R.EmpID";
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            dgv.DataSource = ds.Tables[0];
            conn.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
        }





        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Attendance (EmpID, Date, Status) VALUES (@EmpID, @Date, @Status)", conn);
            cmd.Parameters.AddWithValue("@EmpID", (int)cbEmpID.SelectedValue);
            cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date);
            cmd.Parameters.AddWithValue("@Status", cbStatus.SelectedItem.ToString());
            cmd.ExecuteNonQuery();
            MessageBox.Show("Attendance has been added");
            conn.Close();

            ShowAttendance();
        }

        private void Attendence_Load(object sender, EventArgs e)
        {
          

        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Attendance SET Date=@Date, Status=@Status WHERE AttendanceID=@AttendanceID", conn);
            cmd.Parameters.AddWithValue("@AttendanceID", int.Parse(txtAttendanceID.Text));
            cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date);
            cmd.Parameters.AddWithValue("@Status", cbStatus.SelectedItem.ToString());
            cmd.ExecuteNonQuery();
            MessageBox.Show("Attendance has been updated");
            conn.Close();
        
            ShowAttendance();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Attendance WHERE AttendanceID=@AttendanceID", conn);
            cmd.Parameters.AddWithValue("@AttendanceID", int.Parse(txtAttendanceID.Text));
            cmd.ExecuteNonQuery();
            MessageBox.Show("Attendance has been deleted");
            conn.Close();
           
            ShowAttendance();

        }

        private void dgvAttendance_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgv.SelectedRows.Count >= 0)
                {
                    txtAttendanceID.Text = dgv.SelectedRows[0].Cells[0].Value.ToString();
                    cbEmpID.SelectedValue = dgv.SelectedRows[0].Cells[1].Value;
                    cbEmpname.SelectedValue = dgv.SelectedRows[0].Cells[1].Value; // Update Empname ComboBox
                    dtpDate.Text = dgv.SelectedRows[0].Cells[3].Value.ToString();
                    cbStatus.Text = dgv.SelectedRows[0].Cells[4].Value.ToString();
                }
                else
                {
                    MessageBox.Show("No rows selected.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while processing the selected row: " + ex.Message);
            }
        }
        private void Attendance_Load(object sender, EventArgs e)
        {
            // This line of code loads data into the 'employeeDataSet1.Attendance' table. You can move, or remove it, as needed.
            this.attendanceTableAdapter.Fill(this.employeeDataSet1.Attendance);
        }
        private void cbEmpID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbEmpID.SelectedValue != null)
            {
                cbEmpname.SelectedValue = cbEmpID.SelectedValue;
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Dashboard ld = new Dashboard();
            this.Hide();
            ld.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
