using Application_GUI.Collections;
using Application_GUI.Models;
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

namespace Application_GUI.Form
{
    public partial class ReportsForm : System.Windows.Forms.Form
    {
        public bool editPost = false;
        private string existingReportId = "";

        public ReportsForm()
        {
            InitializeComponent();
        }
        public ReportsForm(Report R)
        {
            InitializeComponent();

            Title_input.Text = R.Title;
            Description_Input.Text = R.Description;
            Signup_Button.Text = "Edit Report";

            editPost = true;
            existingReportId = R.Id;
        }

        private void Signup_Button_Click(object sender, EventArgs e)
        {

            Report ThisReport = new Report();

            if (editPost)
            {
                ThisReport.Id = existingReportId;
            }
            else
            {
                ThisReport.Id = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }


            ThisReport.Title = Title_input.Text;
            ThisReport.Description = Description_Input.Text;
            ThisReport.Area = CurrentSession.Logined.Area;
            ThisReport.Status = "pending";
            ThisReport.CreatedBy = CurrentSession.Logined.Email;

            if (!editPost)
                ReportsCollection.AppendReport(ThisReport);
            else
                ReportsCollection.EditReport(ThisReport);

            Error_Message.ForeColor = Color.Green;
            Error_Message.Text = editPost ? "Report Updated" : "Report Added";

            this.Close();
            UserDashboard UserDashboardWindow = new UserDashboard();
            UserDashboardWindow.Show();
        }
    }
}
