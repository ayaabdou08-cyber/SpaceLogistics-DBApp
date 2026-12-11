using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBapplication
{
    public static class CurrentUser
    {
        public static int UserID;
        public static string FullName;
        public static string Role;      // ADMIN, PLANNER or OUTPOST_OFFICER

        public static void Clear()
        {
            UserID = 0; FullName = null; Role = null;
        }
        public static bool IsLoggedIn { get { return UserID != 0; } }
        public static bool IsAdmin { get { return Role == "ADMIN"; } }
        public static bool IsPlanner { get { return Role == "PLANNER"; } }
        public static bool IsOfficer { get { return Role == "OUTPOST_OFFICER"; } }
    }
}