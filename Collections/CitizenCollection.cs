using Application_GUI.FileHandler;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application_GUI.Collections
{
    internal class CitizenCollection
    {
        public static List<Citizen> UserList = new List<Citizen>();

        public static Citizen CheckUser(Citizen user)
        {
            UsersHandeling.LoadAllUsers();

            Citizen mulluser = null;
            foreach (Citizen item in UserList)
            {
                if (item.Password == user.Password && item.Email == user.Email)
                {
                    return item;
                }
            }
            return mulluser;
        }

        public static bool isEmailUnique(string email)
        {
            UsersHandeling.LoadAllUsers();
            foreach (Citizen item in UserList)
            {
                if (item.Email == email)
                    return false;
            }
            return true;
        }

        public static bool isCnicUnique(string cnic)
        {
            UsersHandeling.LoadAllUsers();
            foreach (Citizen item in UserList)
            {
                if (item.CNIC == cnic)
                    return false;
            }
            return true;
        }

        public static bool isPhoneNumberUnique(string pn)
        {
            UsersHandeling.LoadAllUsers();
            foreach (Citizen item in UserList)
            {
                if (item.PhoneNumber == pn)
                    return false;
            }
            return true;
        }

        public static string GetValidCNIC(string CNIC)
        {
            while (true)
            {

                bool Digit = true;
                for (int i = 0; i < CNIC.Length; i++)
                {
                    if (!char.IsDigit(CNIC[i]))
                    {
                        Digit = false;
                    }
                }

                if (CNIC.Length == 13 && Digit)
                {
                    if (CitizenCollection.isCnicUnique(CNIC))
                    {
                        return null;
                    }
                    else
                    {
                        Console.Write("Enter Unique CNIC: ");
                    }
                }
                else
                {
                    Console.Write("Enter Valid Input (Length 13 & Only Numbers): ");
                }

            }
        }

        public static string GetValidPhoneNumber(string pn)
        {
            while (true)
            {

                bool Digit = true;
                for (int i = 0; i < pn.Length; i++)
                {
                    if (!char.IsDigit(pn[i]))
                    {
                        Digit = false;
                    }
                }

                if (pn.Length == 11 && Digit)
                {
                    if (CitizenCollection.isPhoneNumberUnique(pn)) return null;
                    else
                        return "Phone Number is already in use";
                }
                else
                {
                    return ("Enter Valid Input (Length 11 & Only Numbers - 03210123456 ): ");
                }

            }
        }

        public static string GetValidName(string Name)
        {
            while (true)
            {
                bool noDigit = true;
                for (int i = 0; i < Name.Length; i++)
                {
                    if (char.IsDigit(Name[i]))
                    {
                        noDigit = false;
                    }
                }

                if (noDigit && Name.Length > 3)
                    return null;

                else
                    return ("Enter Valid Input (Only Chracter & Length Greater then 3): ");

            }
        }
        
        public static string GetValidArea(string area)
        {
            while (true)
            {
                
                bool noDigit = true;
                for (int i = 0; i < area.Length; i++)
                {
                    if (char.IsDigit(area[i]))
                    {
                        noDigit = false;
                    }
                }

                if (noDigit && area.Length > 3) return null;
                
                return ("Enter Valid Input (Only Chracter & Length Greater then 3): ");
            }
        }

        public static string GetValidPassword(string Password)
        {
            while (true)
            {
                
                if (Password.Length > 7) return null;

                return ("Enter Valid Input (Length Greater then 7): ");
            }
        }

        public static string GetValidEmail(string Email)
        {
            while (true)
            {
                

                if (Email.Contains('@') && Email.Contains('.'))
                    if (Email.IndexOf('@') < Email.IndexOf('.'))
                        if (CitizenCollection.isEmailUnique(Email))
                            return null;
                        else
                            return ("Email Already in use. Enter Valid Email: ");


                return ("Enter Valid Input (email@companyname.com): ");
            }
        }

        public static string GetValidAge(string input)
        {
            while (true)
            {

                try
                {

                    int age = int.Parse(input);

                    if (age >= 10 && age <= 100)
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    return ("Enter Valid Input (Between 10 and 90)");
                }
            }
        }

    }
}
