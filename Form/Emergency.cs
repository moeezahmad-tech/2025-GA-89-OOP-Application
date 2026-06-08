using Application_GUI.FileHandler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Application_GUI.Form
{
    public partial class Emergency : System.Windows.Forms.Form
    {
        public Emergency()
        {
            InitializeComponent();
            List<Collections.Emergency> EmergencyList =  EmergencyHandling.LoadAllEmergency();
            foreach (Collections.Emergency item in EmergencyList)
            {
                EmergencyContactTable.Rows.Add(item.DepartmentName, item.PhoneNumber);
            }

        }
    }
}
