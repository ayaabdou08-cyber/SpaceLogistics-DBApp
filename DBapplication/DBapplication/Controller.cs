using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
    public class Controller
    {
        DBManager dbMan;
        public Controller()
        {
            dbMan = new DBManager();
        }
        public DataTable GetSpacecraft()
        {
            string query = "SELECT Spacecraft_ID, Spacecraft_Name FROM SPACECRAFT";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetLaunchpads()
        {
            string query= "SELECT Pad_ID,Pad_Name FROM LAUNCHPAD";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCelestialBodies()
        {
            string query= "SELECT Body_ID,Body_Name FROM CELESTIAL_BODY";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetPlanners()
        {
            string query = "SELECT User_ID,Planning_Division FROM PLANNER";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetOutposts()
        {
            string query= "SELECT Outpost_ID,Outpost_Name FROM OUTPOST";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissions()
        {
            string query = "SELECT * FROM MISSION";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionByID(int ID)
        {
            string query = "SELECT * FROM MISSION WHERE Mission_ID = " + ID;
            return dbMan.ExecuteReader(query);
        }
        public int AddMission(string missionCode, string missionName, string classification, string objective, DateTime plannedLaunch, DateTime plannedReturn, DateTime actualLaunch, string missionStatus, string launchWindow, int spacecraftID, int launchpadID, int bodyID, int plannerID, int outpostID)
        {
            string query = "INSERT INTO MISSION (Mission_Code, Mission_Name, Classification, Objective, Planned_Launch, Planned_Return, Actual_Launch, Mission_Status, Launch_Window, Spacecraft_ID, Pad_ID, Body_ID, Planner_ID, Outpost_ID) VALUES ('" + missionCode + "', '" + missionName + "', '" + classification + "', '" + objective + "', '" + plannedLaunch.ToString("yyyy-MM-dd") + "', '" + plannedReturn.ToString("yyyy-MM-dd") + "', '" + actualLaunch.ToString("yyyy-MM-dd") + "', '" + missionStatus + "', '" + launchWindow + "', " + spacecraftID + ", " + launchpadID + ", " + bodyID + ", " + plannerID + ", " + outpostID + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateMission(int missionID, string missionCode, string missionName, string classification, string objective, DateTime plannedLaunch, DateTime plannedReturn, DateTime actualLaunch, string missionStatus, string launchWindow, int spacecraftID, int launchpadID, int bodyID, int plannerID, int outpostID)
        {
            string query = "UPDATE MISSION SET Mission_Code = '" + missionCode + "', Mission_Name = '" + missionName + "', Classification = '" + classification + "', Objective = '" + objective + "', Planned_Launch = '" + plannedLaunch.ToString("yyyy-MM-dd") + "', Planned_Return = '" + plannedReturn.ToString("yyyy-MM-dd") + "', Actual_Launch = '" + actualLaunch.ToString("yyyy-MM-dd") + "', Mission_Status = '" + missionStatus + "', Launch_Window = '" + launchWindow + "', Spacecraft_ID = " + spacecraftID + ", Pad_ID = " + launchpadID + ", Body_ID = " + bodyID + ", Planner_ID = " + plannerID + ", Outpost_ID = " + outpostID + " WHERE Mission_ID = " + missionID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteMission(int missionID)
        {
            string query = "DELETE FROM MISSION WHERE Mission_ID = " + missionID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsMissionCodeAvailable(string code, int? missionID = null)
        {
            string query;

            if (missionID == null)
            {
                query = "SELECT COUNT(*) FROM MISSION WHERE Mission_Code = '" + code + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM MISSION WHERE Mission_Code = '" + code +
                        "' AND Mission_ID <> " + missionID;
            }

            object result = dbMan.ExecuteScalar(query);

            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public DataTable GetAllAssignments()
        {
            string query = "SELECT * FROM ASSIGNED_TO";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionForAssignment()
        {
            string query = "SELECT Mission_ID, Mission_Name FROM MISSION";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAstronautForAssignment()
        {
            string query = "SELECT Astronaut_ID, Fname + ' '+Minit+ ' ' + Lname AS Astronaut_Name FROM ASTRONAUT";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAssignmentByID(int missionID, int astronautID)
        {
            string query = "SELECT * FROM ASSIGNED_TO WHERE Mission_ID = " + missionID + " AND Astronaut_ID = " + astronautID;
            return dbMan.ExecuteReader(query);
        }
        public int AddAssignment(int missionID, int astronautID, string role, DateTime assignmentDate)
        {
            string query = "INSERT INTO ASSIGNED_TO (Mission_ID, Astronaut_ID, Mission_Role, Assignment_Date) VALUES (" + missionID + ", " + astronautID + ", '" + role + "', '" + assignmentDate.ToString("yyyy-MM-dd") + "')";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateAssignment(int missionID, int astronautID, string role, DateTime assignmentDate)
        {
            string query = "UPDATE ASSIGNED_TO SET Mission_Role = '" + role + "', Assignment_Date = '" + assignmentDate.ToString("yyyy-MM-dd") + "' WHERE Mission_ID = " + missionID + " AND Astronaut_ID = " + astronautID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteAssignment(int missionID, int astronautID)
        {
            string query = "DELETE FROM ASSIGNED_TO WHERE Mission_ID = " + missionID + " AND Astronaut_ID = " + astronautID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsAssignmentAvailable(int astronautID, int missionID)
        {
            if (astronautID <= 0 || missionID <= 0)
                return false;

            string query = "SELECT COUNT(*) FROM ASSIGNED_TO WHERE Astronaut_ID = "
                + astronautID + " AND Mission_ID = " + missionID;

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsAssignmentDataValid(int missionID, int astronautID, string missionRole)
        {
            if (missionID <= 0)
            {
                MessageBox.Show("Please select a mission.");
                return false;
            }

            if (astronautID <= 0)
            {
                MessageBox.Show("Please select an astronaut.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(missionRole))
            {
                MessageBox.Show("Please select a mission role.");
                return false;
            }

            if (missionRole.Length > 40)
            {
                MessageBox.Show("Mission role cannot exceed 40 characters.");
                return false;
            }

            return true;
        }
        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }
      
    }
}
