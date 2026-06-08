using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_GUI.Models
{
    public interface IUser
    {
        // Using Properties { get; set; } instead of raw fields
        string Email { get; set; }
        string Password { get; set; }
        string CNIC { get; set; }
        string Name { get; set; }
        int Age { get; set; }
        string PhoneNumber { get; set; }
        string Area { get; set; }
        string Role { get; set; }
    }
}
