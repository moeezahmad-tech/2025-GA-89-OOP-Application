using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Application_GUI.Models;
using Application_GUI.Collections;

namespace Application_GUI.FileHandler
{
    internal class EmergencyHandling
    {
        public static void AppendEmergency(Emergency emergency)
        {
            string query = @"INSERT INTO emergency
                            (DepartmentName, PhoneNumber)
                             VALUES
                            (@departmentName, @phoneNumber)";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentName", emergency.DepartmentName);
                        cmd.Parameters.AddWithValue("@phoneNumber", emergency.PhoneNumber);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            "Emergency contact added successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to insert emergency contact: {ex.Message}",
                    "Insertion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static List<Emergency> LoadAllEmergency()
        {
            List<Emergency> emergencyList = new List<Emergency>();

            string query = "SELECT DepartmentName, PhoneNumber FROM emergency";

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
                                string DepartmentName = reader["DepartmentName"].ToString();
                                string PhoneNumber = reader["PhoneNumber"].ToString();
                                Emergency emergency = new Emergency(DepartmentName, PhoneNumber);

                                emergencyList.Add(emergency);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load emergency contacts: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return emergencyList;
        }

        public static void UpdateEmergency(Emergency emergency)
        {
            string query = @"UPDATE emergency SET
                             PhoneNumber = @phoneNumber
                             WHERE DepartmentName = @departmentName";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentName", emergency.DepartmentName);
                        cmd.Parameters.AddWithValue("@phoneNumber", emergency.PhoneNumber);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            "Emergency contact updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to update emergency contact: {ex.Message}",
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static void DeleteEmergency(string departmentName)
        {
            string query = @"DELETE FROM emergency
                             WHERE DepartmentName = @departmentName";

            try
            {
                using (MySqlConnection conn = DBConnection.Connect())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentName", departmentName);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            "Emergency contact deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to delete emergency contact: {ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}