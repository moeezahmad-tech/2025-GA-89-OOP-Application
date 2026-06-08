using Application_GUI.Collections;
using Application_GUI.FileHandler;
using Application_GUI.Form;
using Application_GUI.Models;
using MySql.Data.MySqlClient;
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
    public partial class Admin : System.Windows.Forms.Form
    {
        public Admin()
        {
            InitializeComponent();

        }

        private void Admin_Load(object sender, EventArgs e)
        {
            List<Citizen> AllUser = UsersHandeling.GetAllUsers();
            foreach (Citizen user in AllUser)
                Users_Table.Rows.Add(user.Email, user.Password, user.CNIC, user.Name, user.Age, user.PhoneNumber, user.Area);

            List<Report> AllReports = ReportsCollection.ShowAllReports();
            foreach (Report report in AllReports)
                Reports_Table.Rows.Add(report.Id, report.Title, report.Description, report.Area, report.Status, report.CreatedBy);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Reports_Table.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = Reports_Table.SelectedRows[0];

                if (selectedRow.Cells[0].Value == null)
                {
                    MessageBox.Show("Selected row contains no valid data.",
                        "Empty Selection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                Report selectedReport = new Report
                {
                    Id = selectedRow.Cells[0].Value?.ToString(),
                    Title = selectedRow.Cells[1].Value?.ToString(),
                    Description = selectedRow.Cells[2].Value?.ToString(),
                    Area = selectedRow.Cells[3].Value?.ToString(),
                    Status = "Completed",
                    CreatedBy = selectedRow.Cells[5].Value?.ToString()
                };

                ReportsHandeling.UpdateReports(selectedReport);

                MessageBox.Show("Report updated successfully!");
                Reports_Table.Rows.Clear();


                List<Report> AllReports = ReportsCollection.ShowAllReports();
                foreach (Report report in AllReports)
                    Reports_Table.Rows.Add(report.Id, report.Title, report.Description, report.Area, report.Status, report.CreatedBy);

            }
            else
            {
                MessageBox.Show(
                    "Please select a row first!",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
