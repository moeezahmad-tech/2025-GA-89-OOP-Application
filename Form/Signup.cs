using Application_GUI.Collections;
using Application_GUI.FileHandler;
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
    public partial class Signup : System.Windows.Forms.Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void Signup_Button_Click(object sender, EventArgs e)
        {
            Error_Message.ForeColor = System.Drawing.Color.Red;
            Error_Message.Text = "";

            string name = Name_Input.Text;
            string email = Email_Input.Text;
            string password = Password_Input.Text;
            string cnic = CNIC_Input.Text;
            string ageText = Age_Input.Text;
            string area = Area_Input.Text;
            string phoneNumber = PN_Input.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(cnic) || string.IsNullOrEmpty(ageText) || string.IsNullOrEmpty(area) || string.IsNullOrEmpty(phoneNumber))
            {
                Error_Message.Text = "Fill all fields to continue".ToUpper();
                return;
            }

            string errorMessage;

            if ((errorMessage = CitizenCollection.GetValidName(name)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidEmail(email)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidEmail(email)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidPassword(password)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidCNIC(cnic)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidAge(ageText)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidArea(area)) != null) ;
            else if ((errorMessage = CitizenCollection.GetValidPhoneNumber(phoneNumber)) != null) ;

            if (errorMessage != null)
            {
                Error_Message.Text = errorMessage;
                return;
            }

            if (!CitizenCollection.isPhoneNumberUnique(phoneNumber))
            {
                Error_Message.Text = "Phone number is already in use".ToUpper();
                return;
            }

            if (!CitizenCollection.isEmailUnique(email))
            {
                Error_Message.Text = "Email is already registered".ToUpper();
                return;
            }

            if (!CitizenCollection.isCnicUnique(cnic))
            {
                Error_Message.Text = "This CNIC is already in use".ToUpper();
                return;
            }

            try
            {
                Citizen newCitizen = new Citizen
                {
                    Name = name,
                    Email = email,
                    Password = password,
                    CNIC = cnic,
                    Age = int.Parse(ageText),
                    Area = area,
                    PhoneNumber = phoneNumber,
                    Role = "Citizen"
                };


                Error_Message.ForeColor = System.Drawing.Color.Green;
                Error_Message.Text = "Registration Successful!".ToUpper();

                CurrentSession.SetoginedUser(newCitizen);
                CurrentSession.SetLoginState(true);

                UsersHandeling.AppendUser(newCitizen);

                this.Close();
                UserDashboard userDashboardWindow = new UserDashboard();
                userDashboardWindow.Show();

            }
            catch (Exception ex)
            {
                Error_Message.Text = $"Database Insertion Error: {ex.Message}".ToUpper();
            }
        }
    }
}
