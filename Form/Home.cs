using Application_GUI.Collections;
using Application_GUI.Form;
using Application_GUI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Application_GUI
{
    public partial class Home : System.Windows.Forms.Form
    {
        public Home()
        {
            InitializeComponent();
            try
            {
                FileHandler.DBConnection.Connect();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while connecting with databae: "+ ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login LoginWindow = new Login();
            LoginWindow.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Admin AdminWindow = new Admin();
            AdminWindow.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Signup SignupWindow = new Signup();
            SignupWindow.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form.Emergency FormWindow = new Form.Emergency();
            FormWindow.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ResetMenu ResetWindow = new ResetMenu();
            ResetWindow.Show();
        }
    }
}
