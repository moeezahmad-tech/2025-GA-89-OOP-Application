using Application_GUI.Collections;
using Application_GUI.FileHandler;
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
    public partial class UserDashboard : System.Windows.Forms.Form
    {
        public UserDashboard()
        {
            InitializeComponent();
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            //label1.Text = $"Hi, {CurrentSession.GetoginedUser().Name}! " + label1.Text;
            Reports_Table.Rows.Clear();
            List<Report> AllReports = ReportsCollection.ShowReportsByEmail(CurrentSession.GetoginedUser().Email);
            foreach (Report report in AllReports)
                Reports_Table.Rows.Add(report.Id, report.Title, report.Description, report.Area, report.Status, report.CreatedBy);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            ReportsForm ReportsWindow = new ReportsForm();
            ReportsWindow.Show();
        }

        private void Edit_Button_Click(object sender, EventArgs e)
        {
            if (Reports_Table.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = Reports_Table.SelectedRows[0];

                if (selectedRow.Cells["Id"].Value == null)
                {
                    MessageBox.Show("Selected row contains no valid data.", "Empty Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Report selectedReport = new Report
                {
                    Id = selectedRow.Cells["Id"].Value?.ToString(),
                    Title = selectedRow.Cells["Title"].Value?.ToString(),
                    Description = selectedRow.Cells["Description"].Value?.ToString(),
                    Area = selectedRow.Cells["Area"].Value?.ToString(),
                    Status = selectedRow.Cells["Status"].Value?.ToString(),
                    CreatedBy = selectedRow.Cells["CreatedBy"].Value?.ToString()
                };

                ReportsForm editForm = new ReportsForm(selectedReport);

                editForm.ShowDialog();
                UserDashboard_Load(this, null);
            }
            else
            {
                MessageBox.Show("Please click on the far left edge of a row to select the entire report first!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CurrentSession.SetLoginState(false);
            CurrentSession.SetoginedUser(null);
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Text = "Delete Report";
            DataGridViewRow selectedRow = Reports_Table.SelectedRows[0];

            if (selectedRow.Cells["Id"].Value == null)
            {
                MessageBox.Show("Selected row contains no valid data.", "Empty Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            ReportsHandeling.DeleteReport(selectedRow.Cells["Id"].Value?.ToString());


            Reports_Table.Rows.Clear();
            List<Report> AllReports = ReportsCollection.ShowReportsByEmail(CurrentSession.GetoginedUser().Email);
            foreach (Report report in AllReports)
                Reports_Table.Rows.Add(report.Id, report.Title, report.Description, report.Area, report.Status, report.CreatedBy);



        }
    }
}
