using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_management_sysytem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            crp.Value = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            crp.Value += 1;
            crp.Text=crp.Value.ToString() + "%";
            if (crp.Value == 100)
            {
                timer1.Stop();
                signup signup = new signup();
                this.Hide();
                signup.Show();
            }
        }
    }
}
