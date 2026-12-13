using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBapplication
{
    //hana
    // Remembers who is signed in. Every form can read it: Session.UserID, Session.FullName, Session.Role
    public static class Session
    {
        public static int UserID = -1;
        public static string FullName = "";
        public static string Role = "";

        public static bool IsLoggedIn
        {
            get { return UserID > 0; }
        }

        public static void Start(int userID, string fullName, string role)
        {
            UserID = userID;
            FullName = fullName;
            Role = role;
        }

        public static void Clear()
        {
            UserID = -1;
            FullName = "";
            Role = "";
        }

        // ADMIN -> Admin, PLANNER -> Planner, OUTPOST_OFFICER -> Outpost officer
        public static string RoleName(string role)
        {
            if (role == "ADMIN")
                return "Admin";
            if (role == "PLANNER")
                return "Planner";
            if (role == "OUTPOST_OFFICER")
                return "Outpost officer";
            return role;
        }
    }
}

