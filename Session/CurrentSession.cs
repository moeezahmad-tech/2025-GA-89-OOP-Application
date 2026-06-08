using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Application_GUI.Validator
{
    internal class CurrentSession
    {
        public static Citizen Logined = null;
        public static bool LoginState;

        public static Citizen GetoginedUser()
        {
            if (Logined == null)
            {
                MessageBox.Show("User is not logined");

            }
            return Logined;

        }

        public static void SetoginedUser(Citizen SetLogined)
        {
            Logined = SetLogined;
        }


        public static bool GetLoginState()
        {
            return LoginState;
        }
        public static void SetLoginState(bool loginState)
        {
            LoginState = loginState;
            if (!loginState) Logined = null;
        }

    }
}
