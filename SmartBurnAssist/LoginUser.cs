using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    public static class LoginUser
    {
        private static User _user = null;

        public static User User => _user;
        public static bool IsLogin => _user != null;
        public static DateTime LoginTime { get;  private set; }
        public static DateTime LastActiveTime { get; private set; }

        public static int RoleLevel
        {
            get
            {
                if (!IsLogin) return -1;
                if (User.SystemRole == 1) return 2;
                else if (User.AdminRole == 1) return 1;
                else return 0;
            }
        }

        public static void Login(User user)
        {
            _user = user;
            LoginTime = DateTime.Now;
            LastActiveTime = DateTime.Now;
        }

        public static void Logout()
        {
            _user = null;
        }

        public static void Activate()
        {
            if (!IsLogin) return;
            LastActiveTime = DateTime.Now;
        }

        public static bool HasAdminRole()
        {
            if (!IsLogin) return false;

            return User.SystemRole == 1 || User.AdminRole == 1;
        }
    }
}
