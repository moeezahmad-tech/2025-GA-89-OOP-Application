using Application_GUI.Collections;
using Application_GUI.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Application_GUI.FileHandler
{
    internal class UsersHandeling
    {

        public static void LoadAllUsers()
        {
            CitizenCollection.UserList.Clear();

            using (MySqlConnection conn = DBConnection.Connect())
            {
                string query = "SELECT * FROM user";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        Citizen user = new Citizen
                        {
                            Email = reader["Email"].ToString(),
                            Password = reader["Password"].ToString(),
                            CNIC = reader["CNIC"].ToString(),
                            Name = reader["Name"].ToString(),
                            Age = int.Parse(reader["Age"].ToString()),
                            PhoneNumber = reader["PhoneNumber"].ToString(),
                            Area = reader["Area"].ToString(),
                            Role = reader["Role"].ToString()
                        };

                        CitizenCollection.UserList.Add(user);
                    }
                }
            }

        }
        public static List<Citizen> GetAllUsers()
        {
            List<Citizen> CitizesList = new List<Citizen>();

            using (MySqlConnection conn = DBConnection.Connect())
            {
                string query = "SELECT * FROM user";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Citizen user = new Citizen();

                        user.Email = reader["Email"].ToString();
                        user.Password = reader["Password"].ToString();
                        user.CNIC = reader["CNIC"].ToString();
                        user.Name = reader["Name"].ToString();
                        user.Age = int.Parse(reader["Age"].ToString());
                        user.PhoneNumber = reader["PhoneNumber"].ToString();
                        user.Area = reader["Area"].ToString();
                        user.Role = reader["Role"].ToString();

                        CitizesList.Add(user);
                    }
                }
            }
            return CitizesList;

        }
        public static void UpdateUser(Citizen user)
        {

            using (MySqlConnection conn = DBConnection.Connect())
            {
                string query = @"UPDATE user SET 
                    Password = @password, 
                    CNIC = @cnic, 
                    Name = @name, 
                    Age = @age, 
                    PhoneNumber = @phone, 
                    Area = @area, 
                    Role = @role 
                 WHERE Email = @email";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@password", user.Password);
                cmd.Parameters.AddWithValue("@cnic", user.CNIC);
                cmd.Parameters.AddWithValue("@name", user.Name);
                cmd.Parameters.AddWithValue("@age", user.Age);
                cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@area", user.Area);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@role", user.Role);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

        }
        public static void AppendUser(Citizen user)
        {
            using (MySqlConnection conn = DBConnection.Connect())
            {
                string query = @"INSERT INTO user (Email, Password, CNIC, Name, Age, PhoneNumber, Area, Role) 
                         VALUES (@email, @password, @cnic, @name, @age, @phone, @area, @role)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@password", user.Password);
                cmd.Parameters.AddWithValue("@cnic", user.CNIC);
                cmd.Parameters.AddWithValue("@name", user.Name);
                cmd.Parameters.AddWithValue("@age", user.Age);
                cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@area", user.Area);
                cmd.Parameters.AddWithValue("@role", user.Role);

                conn.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("User successfully saved to database.");

            }

        }

        public static Citizen GetUser(string email, string password)
        {
            using (MySqlConnection conn = DBConnection.Connect())
            {
                string query = "SELECT * FROM user WHERE Email = @email AND Password = @password";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Citizen
                            {
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                CNIC = reader["CNIC"].ToString(),
                                Name = reader["Name"].ToString(),
                                Age = int.Parse(reader["Age"].ToString()),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                Area = reader["Area"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error during login: " + ex.Message);
                }
            }

            return null;

        }
    }
}
