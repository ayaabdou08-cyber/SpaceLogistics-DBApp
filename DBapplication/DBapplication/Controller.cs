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
        public DataTable GetAllManifests()
        {
            string query = "SELECT Manifest_ID,Manifest_Code,Issue_Date,Shipment_Status,Total_Mass_Kg,Mission_Name FROM SUPPLY_MANIFEST,MISSION WHERE SUPPLY_MANIFEST.Mission_ID = MISSION.Mission_ID";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionsForManifest()
        {
            string query = "SELECT Mission_ID, Mission_Name FROM MISSION";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetManifestByID(int manifestID)
        {
            string query =
                "SELECT SUPPLY_MANIFEST.Manifest_ID, " +
                "SUPPLY_MANIFEST.Manifest_Code, " +
                "SUPPLY_MANIFEST.Mission_ID, " +
                "MISSION.Mission_Name, " +
                "SUPPLY_MANIFEST.Issue_Date, " +
                "SUPPLY_MANIFEST.Shipment_Status, " +
                "SUPPLY_MANIFEST.Total_Mass_Kg " +
                "FROM SUPPLY_MANIFEST, MISSION " +
                "WHERE SUPPLY_MANIFEST.Mission_ID = MISSION.Mission_ID " +
                "AND SUPPLY_MANIFEST.Manifest_ID = " + manifestID;

            return dbMan.ExecuteReader(query);
        }
        public int AddManifest(string manifestCode, DateTime issueDate, string shipmentStatus, int missionID)
        {
            string query = "INSERT INTO SUPPLY_MANIFEST (Manifest_Code, Issue_Date, Shipment_Status, Mission_ID) VALUES ('" + manifestCode + "', '" + issueDate.ToString("yyyy-MM-dd") + "', '" + shipmentStatus + "', "+ missionID + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateManifest(int manifestID, string manifestCode, DateTime issueDate, string shipmentStatus, int missionID)
        {
            string query = "UPDATE SUPPLY_MANIFEST SET Manifest_Code = '" + manifestCode + "', Issue_Date = '" + issueDate.ToString("yyyy-MM-dd") + "', Shipment_Status = '" + shipmentStatus + "', Mission_ID = " + missionID + " WHERE Manifest_ID = " + manifestID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteManifest(int manifestID)
        {
            string query = "DELETE FROM SUPPLY_MANIFEST WHERE Manifest_ID = " + manifestID;
            return dbMan.ExecuteNonQuery(query);
        }
        public DataTable GetManifestCargo(int manifestID)
        {
            string query = "SELECT MANIFEST_CONTAINS.Cargo_ID, Item_Name, Required_Qty, Received_Qty FROM MANIFEST_CONTAINS,CARGO_ITEM WHERE MANIFEST_CONTAINS.Cargo_ID = CARGO_ITEM.Cargo_ID AND Manifest_ID = " + manifestID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCargoItemsForManifest()
        {
            string query = "SELECT Cargo_ID, Item_Name FROM CARGO_ITEM";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetManifestCargoByID(int manifestID, int cargoID)
        {
            string query = "SELECT MANIFEST_CONTAINS.Cargo_ID, Item_Name, Required_Qty, Received_Qty FROM MANIFEST_CONTAINS,CARGO_ITEM WHERE MANIFEST_CONTAINS.Cargo_ID = CARGO_ITEM.Cargo_ID AND Manifest_ID = " + manifestID + " AND MANIFEST_CONTAINS.Cargo_ID = " + cargoID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionCrewReport(int missionID)
        {
            string query =
                "SELECT " +
                "a.Astronaut_ID, " +
                "CONCAT(a.Fname, ' ', ISNULL(a.Minit + ' ', ''), a.Lname) AS Astronaut_Name, " +
                "at.Mission_Role, " +
                "at.Assignment_Date " +
                "FROM ASSIGNED_TO at " +
                "INNER JOIN ASTRONAUT a ON at.Astronaut_ID = a.Astronaut_ID " +
                "WHERE at.Mission_ID = " + missionID + " " +
                "ORDER BY a.Lname, a.Fname";

            return dbMan.ExecuteReader(query);
        }
        public int AddCargoToManifest(int manifestID, int cargoID, int requiredQty, int receivedQty)
        {
            string query = "INSERT INTO MANIFEST_CONTAINS (Manifest_ID, Cargo_ID, Required_Qty, Received_Qty) VALUES (" + manifestID + ", " + cargoID + ", " + requiredQty + ", " + receivedQty + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateManifestCargo(int manifestID, int cargoID, int requiredQty, int receivedQty)
        {
            string query = "UPDATE MANIFEST_CONTAINS SET Required_Qty = " + requiredQty + ", Received_Qty = " + receivedQty + " WHERE Manifest_ID = " + manifestID + " AND Cargo_ID = " + cargoID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteManifestCargo(int manifestID, int cargoID)
        {
            string query = "DELETE FROM MANIFEST_CONTAINS WHERE Manifest_ID = " + manifestID + " AND Cargo_ID = " + cargoID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsManifestCodeAvailable(string code, int? manifestID = null)
        {
            string query;

            if (manifestID == null)
                query = "SELECT COUNT(*) FROM SUPPLY_MANIFEST WHERE Manifest_Code = '" + code + "'";
            else
                query = "SELECT COUNT(*) FROM SUPPLY_MANIFEST WHERE Manifest_Code = '" + code +
                        "' AND Manifest_ID <> " + manifestID;

            int count = Convert.ToInt32(dbMan.ExecuteScalar(query));

            return count == 0;
        }
        public bool IsManifestDataValid(string code, string status, int missionID)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length > 20)
                return false;

            if (string.IsNullOrWhiteSpace(status))
                return false;

            if (missionID <= 0)
                return false;

            string[] validStatuses =
            {
              "Pending",
              "Loaded",
             "In Transit",
             "Partially Received",
             "Delivered"
            };

            if (!validStatuses.Contains(status))
                return false;

            return true;
        }
        public bool IsCargoInManifest(int manifestID, int cargoID)
        {
            string query =
                "SELECT COUNT(*) FROM MANIFEST_CONTAINS " +
                "WHERE Manifest_ID = " + manifestID +
                " AND Cargo_ID = " + cargoID;

            int count = Convert.ToInt32(dbMan.ExecuteScalar(query));

            return count > 0;
        }
        public bool IsManifestCargoDataValid(int cargoID, int requiredQty, int receivedQty)
        {
            if (cargoID <= 0)
                return false;

            if (requiredQty <= 0)
                return false;

            if (receivedQty < 0 || receivedQty > requiredQty)
                return false;

            return true;
        }
        public DataTable GetAllCargoItems()
        {
            string query = "SELECT Cargo_ID, Item_Name, Category, Unit_Mass_Kg, Storage_Req FROM CARGO_ITEM";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCargoItemByID(int cargoID)
        {
            string query = "SELECT Cargo_ID, Item_Name, Category, Unit_Mass_Kg, Storage_Req FROM CARGO_ITEM WHERE Cargo_ID = " + cargoID;
            return dbMan.ExecuteReader(query);
        }
        public int AddCargoItem(string name, string category, decimal unitMass, string storageReq)
        {
            string query = "INSERT INTO CARGO_ITEM (Item_Name, Category, Unit_Mass_Kg, Storage_Req) VALUES ('" +
                           name + "', '" + category + "', " + unitMass + ", '" + storageReq + "')";

            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateCargoItem(int cargoID, string name, string category, decimal unitMass, string storageReq)
        {
            string query = "UPDATE CARGO_ITEM SET Item_Name = '" + name +
                           "', Category = '" + category +
                           "', Unit_Mass_Kg = " + unitMass +
                           ", Storage_Req = '" + storageReq +
                           "' WHERE Cargo_ID = " + cargoID;

            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteCargoItem(int cargoID)
        {
            string query = "DELETE FROM CARGO_ITEM WHERE Cargo_ID = " + cargoID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsCargoNameAvailable(string name, int? cargoID = null)
        {
            string query;

            if (cargoID == null)
                query = "SELECT COUNT(*) FROM CARGO_ITEM WHERE Item_Name = '" + name + "'";
            else
                query = "SELECT COUNT(*) FROM CARGO_ITEM WHERE Item_Name = '" + name +
                        "' AND Cargo_ID <> " + cargoID;

            int count = Convert.ToInt32(dbMan.ExecuteScalar(query));

            return count == 0;
        }
        public bool IsCargoItemDataValid(string name, string category, decimal unitMass, string storageReq)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                return false;

            if (string.IsNullOrWhiteSpace(category) || category.Length > 40)
                return false;

            if (unitMass <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(storageReq))
                return false;

            string[] validStorage =
            {
               "Ambient",
              "Pressurized",
              "Refrigerated",
              "Hazardous"
            };

            if (!validStorage.Contains(storageReq))
                return false;

            return true;
        }
        
        public DataTable GetMissionStatistics()
        {
            string query =
                "SELECT " +
                "COUNT(*) AS Total_Missions, " +
                "SUM(CASE WHEN Mission_Status = 'Planned' THEN 1 ELSE 0 END) AS Planned_Missions, " +
                "SUM(CASE WHEN Mission_Status = 'Scheduled' THEN 1 ELSE 0 END) AS Scheduled_Missions, " +
                "SUM(CASE WHEN Mission_Status = 'In Progress' THEN 1 ELSE 0 END) AS InProgress_Missions, " +
                "SUM(CASE WHEN Mission_Status = 'Completed' THEN 1 ELSE 0 END) AS Completed_Missions, " +
                "SUM(CASE WHEN Mission_Status = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled_Missions " +
                "FROM MISSION";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAllMissionReports()
        {
            string query =
                "SELECT * FROM vw_MissionReport " +
                "ORDER BY Planned_Launch DESC";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionsByStatus()
        {
            string query =
                "SELECT Mission_Status, Mission_Count " +
                "FROM vw_MissionsByStatus " +
                "ORDER BY Mission_Status";

            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchMissionReports(string searchText)
        {
            string query =
                "SELECT * FROM vw_MissionReport " +
                "WHERE Mission_Code LIKE '%" + searchText + "%' " +
                "OR Mission_Name LIKE N'%" + searchText + "%' " +
                "ORDER BY Planned_Launch DESC";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetMissionReportsByFilters(
    string status,
    string classification,
    DateTime? fromDate,
    DateTime? toDate)
        {
            string query =
                "SELECT * FROM vw_MissionReport WHERE 1=1 ";

            if (status != "All Statuses" && status != "")
            {
                query += "AND Mission_Status = '" + status + "' ";
            }

            if (classification != "All Classifications" && classification != "")
            {
                query += "AND Classification = '" + classification + "' ";
            }

            if (fromDate.HasValue)
            {
                query += "AND Planned_Launch >= CONVERT(DATE, '" +
                         fromDate.Value.ToString("yyyyMMdd") + "', 112) ";
            }

            if (toDate.HasValue)
            {
                query += "AND Planned_Launch < DATEADD(DAY, 1, CONVERT(DATE, '" +
                         toDate.Value.ToString("yyyyMMdd") + "', 112)) ";
            }

            query += "ORDER BY Planned_Launch DESC";

            return dbMan.ExecuteReader(query);
        }
    }
}
