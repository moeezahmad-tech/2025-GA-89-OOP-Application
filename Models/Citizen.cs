using Application_GUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Application_GUI
{
    internal class Citizen : IUser
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string CNIC { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public string Area { get; set; }
        public string Role { get; set; }

        public Citizen()
        {
            Role = "citizen";
        }

        public Citizen(string email, string password)
        {
            Email = email;
            Password = password;
            Role = "citizen"; 
        }

        public Citizen(string email, string password, string cnic, string name, int age, string phoneNumber, string area)
        {
            Email = email;
            Password = password;
            CNIC = cnic;
            Name = name;
            Age = age;
            PhoneNumber = phoneNumber;
            Area = area;
            Role = "citizen"; 
        }
    }
}