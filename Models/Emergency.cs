using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_GUI.Collections
{
    internal class Emergency
    {
        public string DepartmentName;
        public string PhoneNumber;

        public Emergency(string departmentName, string phoneNumber)
        {
            DepartmentName = departmentName;
            PhoneNumber = phoneNumber;
        }

    }
}
