using Application_GUI.Collections;
using Application_GUI.Form;
using Application_GUI.Validator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Application_GUI.Forms
{
    public partial class Login : System.Windows.Forms.Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Button_Click(object sender, EventArgs e)
        {
            if (Email_Input.Text == "" || Password_Input.Text == "")
            {
                Error_Message.Text = "Fill all the fields to contiue".ToUpper();
            }
            else
            {
                Error_Message.Text = "";

                Citizen Tried_User = new Citizen(Email_Input.Text, Password_Input.Text);
                Tried_User = CitizenCollection.CheckUser(Tried_User);
                if (Tried_User == null)
                {
                    Error_Message.Text = "Login Failed, Please Try Correct Details".ToUpper();
                }
                else
                {
                    Error_Message.ForeColor = Color.Green;
                    Error_Message.Text = "Login Successful".ToUpper();
                    CurrentSession.SetoginedUser(Tried_User);
                    CurrentSession.SetLoginState(true);

                    this.Close();
                    UserDashboard UserDahboardWindow = new UserDashboard();
                    UserDahboardWindow.Show();
                }
            }
        }
    }
}
