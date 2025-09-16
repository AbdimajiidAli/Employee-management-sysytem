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
    public partial class Salaryform : Form
    {
        public Salaryform()
        {
            InitializeComponent();
            LoadEmployees();
            ShowSalary();
        }

        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-DJGQ8FF;Initial Catalog=Employee;Integrated Security=True;");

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
        private void ShowSalary()
        {
            conn.Open();
            string query = "SELECT SalaryID, EmpID, Month, Year, SalaryAmount FROM Salary";
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dgvSalary.DataSource = dt;
            conn.Close();
        }


        private void Salaryform_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'employeeDataSet4.Salary' table. You can move, or remove it, as needed.
            this.salaryTableAdapter1.Fill(this.employeeDataSet4.Salary);
            // TODO: This line of code loads data into the 'employeeDataSet3.Salary' table. You can move, or remove it, as needed.
            this.salaryTableAdapter.Fill(this.employeeDataSet3.Salary);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int empID = (int)cbEmpID.SelectedValue;
            int month = dtpMonth.Value.Month;
            int year = dtpMonth.Value.Year;

            try
            {
                conn.Open();
                string query = @"
                    SELECT COUNT(*) 
                    FROM Attendance 
                    WHERE EmpID = @EmpID AND Status = 'Absent' AND MONTH(Date) = @Month AND YEAR(Date) = @Year";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpID", empID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                int absenceCount = (int)cmd.ExecuteScalar();

                if (absenceCount > 3)
                {
                    MessageBox.Show("No salary due to more than 3 absences.");
                    return;
                }

                decimal baseSalary = 3000.00m;
                decimal salaryAmount = baseSalary - (absenceCount * 100); // Deduct 100 for each absence

                cmd = new SqlCommand("INSERT INTO Salary (EmpID, Month, Year, SalaryAmount) VALUES (@EmpID, @Month, @Year, @SalaryAmount)", conn);
                cmd.Parameters.AddWithValue("@EmpID", empID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@SalaryAmount", salaryAmount);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Salary calculated and saved.");
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
                ShowSalary();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtSalaryID.Text) || !int.TryParse(txtSalaryID.Text, out int salaryID))
            {
                MessageBox.Show("Please select a salary record to update.");
                return;
            }

            if (cbEmpID.SelectedValue == null || !int.TryParse(cbEmpID.SelectedValue.ToString(), out int empID))
            {
                MessageBox.Show("Please select a valid Employee ID.");
                return;
            }

            int month = dtpMonth.Value.Month;
            int year = dtpMonth.Value.Year;

            if (string.IsNullOrEmpty(txtSalaryAmount.Text) || !decimal.TryParse(txtSalaryAmount.Text, out decimal salaryAmount))
            {
                MessageBox.Show("Please enter a valid salary amount.");
                return;
            }

            try
            {
                conn.Open();
                string query = "UPDATE Salary SET EmpID = @EmpID, Month = @Month, Year = @Year, SalaryAmount = @SalaryAmount WHERE SalaryID = @SalaryID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SalaryID", salaryID);
                cmd.Parameters.AddWithValue("@EmpID", empID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@SalaryAmount", salaryAmount);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Salary record updated successfully.");

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
                ShowSalary();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSalaryID.Text) || !int.TryParse(txtSalaryID.Text, out int salaryID))
            {
                MessageBox.Show("Please select a salary record to delete.");
                return;
            }

            try
            {
                conn.Open();
                string query = "DELETE FROM Salary WHERE SalaryID = @SalaryID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SalaryID", salaryID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Salary record deleted.");
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
                ShowSalary();
            }
        }
        private void dgvSalary_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSalary.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSalary.SelectedRows[0];
                txtSalaryID.Text = row.Cells["SalaryID"].Value.ToString();
                cbEmpID.SelectedValue = row.Cells["EmpID"].Value;
                dtpMonth.Value = new DateTime((int)row.Cells["Year"].Value, (int)row.Cells["Month"].Value, 1);
                txtSalaryAmount.Text = row.Cells["SalaryAmount"].Value.ToString();
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Dashboard ld = new Dashboard();
            this.Hide();
            ld.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }

}

