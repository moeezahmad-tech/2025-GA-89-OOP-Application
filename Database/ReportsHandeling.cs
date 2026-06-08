using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Application_GUI.Models;
using Application_GUI.Collections;

namespace Application_GUI.FileHandler
{
    internal class ReportsHandeling
    {
        // no option for deleting
       
        public static void LoadAllReports()
        {
            ReportsCollection.ReportList.Clear();

            string query = "SELECT Id, Title, Description, Area, Status, CreatedBy FROM reports";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        conn.Open();
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Report report = new Report
                                {
                                    Id = reader["Id"].ToString(),
                                    Title = reader["Title"].ToString(),
                                    Description = reader["Description"].ToString(),
                                    Area = reader["Area"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    CreatedBy = reader["CreatedBy"].ToString()
                                };

                                ReportsCollection.ReportList.Add(report);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to pull report profiles from database: {ex.Message}", "Database Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        public static void AppendReport(Report report)
        {
            string query = @"INSERT INTO reports (Id, Title, Description, Area, Status, CreatedBy) 
                             VALUES (@id, @title, @description, @area, @status, @createdBy)";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", report.Id);
                        cmd.Parameters.AddWithValue("@title", report.Title);
                        cmd.Parameters.AddWithValue("@description", report.Description);
                        cmd.Parameters.AddWithValue("@area", report.Area);
                        cmd.Parameters.AddWithValue("@status", report.Status);
                        cmd.Parameters.AddWithValue("@createdBy", report.CreatedBy);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Critical database writing failure: {ex.Message}", "Insertion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void DeleteReport(string id)
        {
            string query = $"DELETE FROM reports where id ='{id}' ";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        conn.Open();

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Critical database writing failure: {ex.Message}", "Insertion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void UpdateReports(Report report)
        {
            string query = @"UPDATE reports SET 
                                Title = @title, 
                                Description = @description, 
                                Area = @area, 
                                Status = @status, 
                                CreatedBy = @createdBy 
                             WHERE Id = @id";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", report.Id);
                        cmd.Parameters.AddWithValue("@title", report.Title);
                        cmd.Parameters.AddWithValue("@description", report.Description);
                        cmd.Parameters.AddWithValue("@area", report.Area);
                        cmd.Parameters.AddWithValue("@status", report.Status);
                        cmd.Parameters.AddWithValue("@createdBy", report.CreatedBy);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to execute structural data updates: {ex.Message}", "Query Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}