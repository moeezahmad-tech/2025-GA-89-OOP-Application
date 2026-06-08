using Application_GUI.Collections;
using Application_GUI.FileHandler;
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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Application_GUI.Form
{
    public partial class ResetMenu : System.Windows.Forms.Form
    {
        public ResetMenu()
        {
            InitializeComponent();
        }

        private void Login_Button_Click(object sender, EventArgs e)
        {
            List<Citizen> CitizenList = UsersHandeling.GetAllUsers();
            foreach (Citizen item in CitizenList)
            {
                if (
                    item.CNIC == CNIC_Field.Text &&
                    item.Email == Email_Input.Text &&
                    item.PhoneNumber == PhoneNumber_Field.Text &&
                    Password_Field.Text != ""
                  )
                {
                    Citizen updatedCitizen = new Citizen(
                       item.Email,
                       Password_Field.Text,
                       item.CNIC,
                       item.Name,
                       item.Age,
                       item.PhoneNumber,
                       item.Area);

                    UsersHandeling.UpdateUser(updatedCitizen);

                    Error_Message.ForeColor = Color.Green;
                    Error_Message.Text = "Login Successful".ToUpper();
                    CurrentSession.SetoginedUser(updatedCitizen);
                    CurrentSession.SetLoginState(true);

                    this.Close();
                    UserDashboard UserDahboardWindow = new UserDashboard();
                    UserDahboardWindow.Show();
                }
                else
                {
                    Error_Message.Text = "Fill all the Fields Properly & Correctly";
                }
            }
        }


    }
}
