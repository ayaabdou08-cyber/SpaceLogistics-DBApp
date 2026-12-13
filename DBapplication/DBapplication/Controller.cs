using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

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
            string query = "SELECT Pad_ID,Pad_Name FROM LAUNCHPAD";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCelestialBodies()
        {
            string query = "SELECT Body_ID,Body_Name FROM CELESTIAL_BODY";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetPlanners()
        {
            string query = "SELECT User_ID,Planning_Division FROM PLANNER";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetOutposts()
        {
            string query = "SELECT Outpost_ID,Outpost_Name FROM OUTPOST";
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
            string query = "SELECT Astronaut_ID, Fname + ' ' + ISNULL(Minit + ' ', '') + Lname AS Astronaut_Name FROM ASTRONAUT";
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
            string query = "INSERT INTO SUPPLY_MANIFEST (Manifest_Code, Issue_Date, Shipment_Status, Mission_ID) VALUES ('" + manifestCode + "', '" + issueDate.ToString("yyyy-MM-dd") + "', '" + shipmentStatus + "', " + missionID + ")";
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
        public DataTable GetCargoStatistics()
        {
            string query =
                "SELECT " +
                "(SELECT COUNT(*) FROM CARGO_ITEM) AS Total_Cargo_Types, " +
                "(SELECT COUNT(*) FROM SUPPLY_MANIFEST) AS Total_Manifests, " +
                "(SELECT ISNULL(SUM(Required_Qty), 0) FROM MANIFEST_CONTAINS) AS Total_Required_Qty, " +
                "(SELECT ISNULL(SUM(Received_Qty), 0) FROM MANIFEST_CONTAINS) AS Total_Received_Qty, " +
                "(SELECT ISNULL(SUM(Total_Mass_Kg), 0) FROM SUPPLY_MANIFEST) AS Total_Cargo_Mass, " +
                "(SELECT COUNT(*) FROM SUPPLY_MANIFEST WHERE Shipment_Status = 'Pending') AS Pending_Manifests";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetManifestStatusStatistics()
        {
            string query =
                "SELECT Shipment_Status, COUNT(*) AS Manifest_Count " +
                "FROM SUPPLY_MANIFEST " +
                "GROUP BY Shipment_Status";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCargoByCategory()
        {
            string query =
                "SELECT " +
                "ci.Category, " +
                "ISNULL(SUM(mc.Required_Qty), 0) AS Total_Required_Qty, " +
                "ISNULL(SUM(mc.Received_Qty), 0) AS Total_Received_Qty, " +
                "ISNULL(SUM(mc.Required_Qty * ci.Unit_Mass_Kg), 0) AS Total_Mass_Kg " +
                "FROM CARGO_ITEM ci " +
                "LEFT JOIN MANIFEST_CONTAINS mc ON ci.Cargo_ID = mc.Cargo_ID " +
                "GROUP BY ci.Category " +
                "ORDER BY ci.Category";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCargoByStorage()
        {
            string query =
                "SELECT " +
                "ci.Storage_Req, " +
                "ISNULL(SUM(mc.Required_Qty), 0) AS Total_Required_Qty, " +
                "ISNULL(SUM(mc.Received_Qty), 0) AS Total_Received_Qty, " +
                "ISNULL(SUM(mc.Required_Qty * ci.Unit_Mass_Kg), 0) AS Total_Mass_Kg " +
                "FROM CARGO_ITEM ci " +
                "LEFT JOIN MANIFEST_CONTAINS mc ON ci.Cargo_ID = mc.Cargo_ID " +
                "GROUP BY ci.Storage_Req " +
                "ORDER BY ci.Storage_Req";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAllCargoReports()
        {
            string query =
                "SELECT " +
                "sm.Manifest_ID, " +
                "sm.Manifest_Code, " +
                "m.Mission_Code, " +
                "sm.Shipment_Status, " +
                "ci.Cargo_ID, " +
                "ci.Item_Name, " +
                "ci.Category, " +
                "ci.Storage_Req, " +
                "ci.Unit_Mass_Kg, " +
                "mc.Required_Qty, " +
                "mc.Received_Qty, " +
                "(mc.Required_Qty * ci.Unit_Mass_Kg) AS Total_Mass_Kg " +
                "FROM MANIFEST_CONTAINS mc " +
                "INNER JOIN SUPPLY_MANIFEST sm ON mc.Manifest_ID = sm.Manifest_ID " +
                "INNER JOIN CARGO_ITEM ci ON mc.Cargo_ID = ci.Cargo_ID " +
                "INNER JOIN MISSION m ON sm.Mission_ID = m.Mission_ID " +
                "ORDER BY sm.Manifest_Code, ci.Item_Name";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetCargoReportsByFilters(
    string status,
    string category,
    string storage)
        {
            string query =
                "SELECT " +
                "sm.Manifest_ID, " +
                "sm.Manifest_Code, " +
                "m.Mission_Code, " +
                "sm.Shipment_Status, " +
                "ci.Cargo_ID, " +
                "ci.Item_Name, " +
                "ci.Category, " +
                "ci.Storage_Req, " +
                "ci.Unit_Mass_Kg, " +
                "mc.Required_Qty, " +
                "mc.Received_Qty, " +
                "(mc.Required_Qty * ci.Unit_Mass_Kg) AS Total_Mass_Kg " +
                "FROM MANIFEST_CONTAINS mc " +
                "INNER JOIN SUPPLY_MANIFEST sm ON mc.Manifest_ID = sm.Manifest_ID " +
                "INNER JOIN CARGO_ITEM ci ON mc.Cargo_ID = ci.Cargo_ID " +
                "INNER JOIN MISSION m ON sm.Mission_ID = m.Mission_ID " +
                "WHERE 1=1 ";

            if (status != "All Statuses" && status != "")
            {
                query += "AND sm.Shipment_Status = '" + status + "' ";
            }

            if (category != "All Categories" && category != "")
            {
                query += "AND ci.Category = '" + category + "' ";
            }

            if (storage != "All Storage Requirements" && storage != "")
            {
                query += "AND ci.Storage_Req = '" + storage + "' ";
            }

            query += "ORDER BY sm.Manifest_Code, ci.Item_Name";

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
        // =====================================================================
        //salma 
        // =====================================================================

        //helping functions
        private string EscapeText(string text)
        {
            return (text ?? "").Replace("'", "''");
        }
        private string ToSqlNumber(decimal value)
        {
            return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        private string ToSqlDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        // ---------- ASTRONAUTS ----------
        public DataTable GetSpecializations()
        {
            string query = "SELECT Spec_ID, Spec_Title FROM SPECIALIZATION ORDER BY Spec_Title";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAllAstronauts()
        {
            string query = "SELECT * FROM vw_AstronautList ORDER BY Full_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAstronautByID(int astronautID)
        {
            string query = "SELECT * FROM vw_AstronautList WHERE Astronaut_ID = " + astronautID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchAstronauts(string name, int specID, string status, int minExperience)
        {
            string query = "SELECT * FROM vw_AstronautList WHERE Full_Name LIKE '%" + EscapeText(name) + "%'";

            if (specID > 0)
                query += " AND Spec_ID = " + specID;
            if (!string.IsNullOrWhiteSpace(status))
                query += " AND Availability_Status = '" + EscapeText(status) + "'";
            if (minExperience > 0)
                query += " AND Years_Experience >= " + minExperience;

            query += " ORDER BY Full_Name";
            return dbMan.ExecuteReader(query);
        }
        // Add and Update both save the astronaut AND the qualifications in ONE transaction
        // (all or nothing). Plain SQL, no stored procedure.
        private int SaveAstronaut(int astronautID, string fname, string minit, string lname, DateTime dob, string nationality, int experience, string status, int specID, string qualifications)
        {
            // ----- checks that are easier in C# -----
            int age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age))
                age--;
            if (age < 21)
            {
                MessageBox.Show("An astronaut must be at least 21 years old.");
                return 0;
            }
            if (experience < 0 || experience > age - 18)
            {
                MessageBox.Show("Years of experience is not possible for this age.");
                return 0;
            }

            // qualifications are typed as: EVA Certified; PhD Physics
            System.Collections.Generic.List<string> quals = new System.Collections.Generic.List<string>();
            foreach (string part in (qualifications ?? "").Split(';'))
            {
                string q = part.Trim();
                if (q == "")
                    continue;
                if (q.Length > 80)
                {
                    MessageBox.Show("Each qualification must be 80 characters or less.");
                    return 0;
                }
                bool exists = false;
                foreach (string old in quals)
                {
                    if (string.Equals(old, q, StringComparison.OrdinalIgnoreCase))
                        exists = true;
                }
                if (!exists)
                    quals.Add(q);
            }

            string middle = string.IsNullOrWhiteSpace(minit) ? "NULL" : "'" + EscapeText(minit.Trim().Substring(0, 1)) + "'";

            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; ";
            if (astronautID > 0)
            {
                query += "UPDATE ASTRONAUT SET Fname = N'" + EscapeText(fname) + "', Minit = " + middle
                    + ", Lname = N'" + EscapeText(lname) + "', DOB = '" + ToSqlDate(dob) + "'"
                    + ", Nationality = '" + EscapeText(nationality) + "', Years_Experience = " + experience
                    + ", Availability_Status = '" + EscapeText(status) + "', Spec_ID = " + specID
                    + " WHERE Astronaut_ID = " + astronautID + "; ";
                query += "DECLARE @id INT = " + astronautID + "; ";
                query += "DELETE FROM ASTRONAUT_QUALIFICATION WHERE Astronaut_ID = @id; ";
            }
            else
            {
                query += "INSERT INTO ASTRONAUT (Fname, Minit, Lname, DOB, Nationality, Years_Experience, Availability_Status, Spec_ID) VALUES (N'"
                    + EscapeText(fname) + "', " + middle + ", N'" + EscapeText(lname) + "', '" + ToSqlDate(dob) + "', '"
                    + EscapeText(nationality) + "', " + experience + ", '" + EscapeText(status) + "', " + specID + "); ";
                query += "DECLARE @id INT = SCOPE_IDENTITY(); ";
            }

            foreach (string q in quals)
                query += "INSERT INTO ASTRONAUT_QUALIFICATION (Astronaut_ID, Qualification) VALUES (@id, '" + EscapeText(q) + "'); ";

            query += "COMMIT TRANSACTION; SELECT @id AS Astronaut_ID;";

            DataTable dt = dbMan.ExecuteReader(query);
            if (dt == null || dt.Rows.Count == 0)
                return 0;
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public int AddAstronaut(string fname, string minit, string lname, DateTime dob, string nationality, int experience, string status, int specID, string qualifications)
        {
            return SaveAstronaut(-1, fname, minit, lname, dob, nationality, experience, status, specID, qualifications);
        }
        public int UpdateAstronaut(int astronautID, string fname, string minit, string lname, DateTime dob, string nationality, int experience, string status, int specID, string qualifications)
        {
            return SaveAstronaut(astronautID, fname, minit, lname, dob, nationality, experience, status, specID, qualifications);
        }
        public int DeleteAstronaut(int astronautID)
        {
            object history = dbMan.ExecuteScalar("SELECT COUNT(*) FROM ASSIGNED_TO WHERE Astronaut_ID = " + astronautID);
            if (Convert.ToInt32(history) > 0)
            {
                MessageBox.Show("This astronaut has mission history. Set the status to Retired instead of deleting.");
                return 0;
            }
            string query = "DELETE FROM ASTRONAUT WHERE Astronaut_ID = " + astronautID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsAstronautDataValid(string fname, string lname, string nationality, int specID, string status)
        {
            if (string.IsNullOrWhiteSpace(fname))
            {
                MessageBox.Show("Please enter the First Name.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(lname))
            {
                MessageBox.Show("Please enter the Last Name.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(nationality))
            {
                MessageBox.Show("Please enter the Nationality.");
                return false;
            }
            if (specID <= 0)
            {
                MessageBox.Show("Please select a Specialization.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please select the Availability.");
                return false;
            }
            return true;
        }

        // ---------- SPACECRAFT ----------
        public DataTable GetAllSpacecraft()
        {
            string query = "SELECT * FROM SPACECRAFT ORDER BY Spacecraft_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetSpacecraftByID(int spacecraftID)
        {
            string query = "SELECT * FROM SPACECRAFT WHERE Spacecraft_ID = " + spacecraftID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchSpacecraft(string searchText, string status)
        {
            string query = "SELECT * FROM SPACECRAFT WHERE Spacecraft_Name LIKE '%" + EscapeText(searchText) + "%'";

            if (!string.IsNullOrWhiteSpace(status))
                query += " AND Op_Status = '" + EscapeText(status) + "'";

            query += " ORDER BY Spacecraft_Name";
            return dbMan.ExecuteReader(query);
        }
        public int AddSpacecraft(string name, string modelType, int crewCapacity, decimal cargoCapacity, string status)
        {
            string query = "INSERT INTO SPACECRAFT (Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status) VALUES (N'" + EscapeText(name) + "', '" + EscapeText(modelType) + "', " + crewCapacity + ", " + ToSqlNumber(cargoCapacity) + ", '" + EscapeText(status) + "')";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateSpacecraft(int spacecraftID, string name, string modelType, int crewCapacity, decimal cargoCapacity, string status)
        {
            string query = "UPDATE SPACECRAFT SET Spacecraft_Name = N'" + EscapeText(name) + "', Model_Type = '" + EscapeText(modelType) + "', Crew_Capacity = " + crewCapacity + ", Cargo_Cap_Kg = " + ToSqlNumber(cargoCapacity) + ", Op_Status = '" + EscapeText(status) + "' WHERE Spacecraft_ID = " + spacecraftID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteSpacecraft(int spacecraftID)
        {
            object used = dbMan.ExecuteScalar("SELECT COUNT(*) FROM MISSION WHERE Spacecraft_ID = " + spacecraftID);
            if (Convert.ToInt32(used) > 0)
            {
                MessageBox.Show("This spacecraft is used by missions. Set its status to Retired instead of deleting.");
                return 0;
            }
            string query = "DELETE FROM SPACECRAFT WHERE Spacecraft_ID = " + spacecraftID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsSpacecraftNameAvailable(string name, int? spacecraftID = null)
        {
            string query;

            if (spacecraftID == null)
            {
                query = "SELECT COUNT(*) FROM SPACECRAFT WHERE Spacecraft_Name = N'" + EscapeText(name) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM SPACECRAFT WHERE Spacecraft_Name = N'" + EscapeText(name) +
                        "' AND Spacecraft_ID <> " + spacecraftID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsSpacecraftDataValid(string name, string modelType, string status, decimal cargoCapacity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the Spacecraft Name.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(modelType))
            {
                MessageBox.Show("Please enter the Model Type.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please select the Operational Status.");
                return false;
            }
            if (cargoCapacity <= 0)
            {
                MessageBox.Show("Cargo capacity must be greater than zero.");
                return false;
            }
            return true;
        }

        // ---------- LAUNCHPADS ----------
        public DataTable GetAllLaunchpads()
        {
            string query = "SELECT * FROM LAUNCHPAD ORDER BY Pad_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetLaunchpadByID(int padID)
        {
            string query = "SELECT * FROM LAUNCHPAD WHERE Pad_ID = " + padID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchLaunchpads(string searchText, string status)
        {
            string query = "SELECT * FROM LAUNCHPAD WHERE (Pad_Name LIKE '%" + EscapeText(searchText) + "%' OR Spaceport_Loc LIKE '%" + EscapeText(searchText) + "%')";

            if (!string.IsNullOrWhiteSpace(status))
                query += " AND Avail_Status = '" + EscapeText(status) + "'";

            query += " ORDER BY Pad_Name";
            return dbMan.ExecuteReader(query);
        }
        public int AddLaunchpad(string name, string location, string payloadClass, string status)
        {
            string query = "INSERT INTO LAUNCHPAD (Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status) VALUES (N'" + EscapeText(name) + "', N'" + EscapeText(location) + "', '" + EscapeText(payloadClass) + "', '" + EscapeText(status) + "')";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateLaunchpad(int padID, string name, string location, string payloadClass, string status)
        {
            string query = "UPDATE LAUNCHPAD SET Pad_Name = N'" + EscapeText(name) + "', Spaceport_Loc = N'" + EscapeText(location) + "', Max_Payload_Cls = '" + EscapeText(payloadClass) + "', Avail_Status = '" + EscapeText(status) + "' WHERE Pad_ID = " + padID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteLaunchpad(int padID)
        {
            object used = dbMan.ExecuteScalar("SELECT COUNT(*) FROM MISSION WHERE Pad_ID = " + padID);
            if (Convert.ToInt32(used) > 0)
            {
                MessageBox.Show("This launchpad is used by missions. Set its status to Decommissioned instead of deleting.");
                return 0;
            }
            string query = "DELETE FROM LAUNCHPAD WHERE Pad_ID = " + padID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsLaunchpadNameAvailable(string name, int? padID = null)
        {
            string query;

            if (padID == null)
            {
                query = "SELECT COUNT(*) FROM LAUNCHPAD WHERE Pad_Name = N'" + EscapeText(name) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM LAUNCHPAD WHERE Pad_Name = N'" + EscapeText(name) +
                        "' AND Pad_ID <> " + padID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsLaunchpadDataValid(string name, string location, string payloadClass, string status)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the Launchpad Name.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show("Please enter the Spaceport Location.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(payloadClass))
            {
                MessageBox.Show("Please select the Max Payload Class.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please select the Availability.");
                return false;
            }
            return true;
        }

        // excludeMissionID: pass the mission being edited so it does not conflict with itself (use -1 if none)
        // Busy rule used for every resource: a Planned, Scheduled or In Progress mission
        // overlaps the dates (Planned_Launch <= end AND Planned_Return >= start).
        // Astronauts are also busy on ANY Scheduled / In Progress mission (same rule as Aya's trigger).
        private string PayloadRankSql(string column)
        {
            return "CASE " + column + " WHEN 'Light' THEN 1 WHEN 'Medium' THEN 2 WHEN 'Heavy' THEN 3 WHEN 'Super Heavy' THEN 4 ELSE 0 END";
        }
        private string OverlapSql(DateTime start, DateTime end, int excludeMissionID)
        {
            string text = " AND m.Planned_Launch <= '" + ToSqlDate(end) + "'"
                + " AND ISNULL(m.Planned_Return, m.Planned_Launch) >= '" + ToSqlDate(start) + "'";
            if (excludeMissionID > 0)
                text += " AND m.Mission_ID <> " + excludeMissionID;
            return text;
        }
        public DataTable GetAvailableAstronauts(DateTime start, DateTime end, int specID, int excludeMissionID, bool onlyAvailable)
        {
            string exclude = excludeMissionID > 0 ? " AND m.Mission_ID <> " + excludeMissionID : "";

            string query = "SELECT * FROM (SELECT a.Astronaut_ID, a.Full_Name, a.Spec_ID, a.Spec_Title, a.Years_Experience, a.Availability_Status, "
                + "c.Mission_Code AS Conflicting_Mission, "
                + "CAST(CASE WHEN a.Availability_Status = 'Available' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available, "
                + "CASE WHEN a.Availability_Status <> 'Available' THEN a.Availability_Status "
                + "WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code ELSE 'Available' END AS Availability_Note "
                + "FROM vw_AstronautList a "
                + "OUTER APPLY (SELECT TOP (1) m.Mission_Code FROM ASSIGNED_TO t JOIN MISSION m ON m.Mission_ID = t.Mission_ID "
                + "WHERE t.Astronaut_ID = a.Astronaut_ID "
                + "AND (m.Mission_Status IN ('Scheduled', 'In Progress') "
                + "OR (m.Mission_Status = 'Planned' AND m.Planned_Launch <= '" + ToSqlDate(end) + "' "
                + "AND ISNULL(m.Planned_Return, m.Planned_Launch) >= '" + ToSqlDate(start) + "')) "
                + exclude + " ORDER BY m.Planned_Launch) c "
                + "WHERE 1 = 1 " + (specID > 0 ? "AND a.Spec_ID = " + specID + " " : "")
                + ") x ";

            if (onlyAvailable)
                query += "WHERE x.Is_Available = 1 ";

            query += "ORDER BY x.Is_Available DESC, x.Years_Experience DESC, x.Full_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAvailableSpacecraft(DateTime start, DateTime end, int minCrew, decimal minCargo, int excludeMissionID, bool onlyAvailable)
        {
            string query = "SELECT * FROM (SELECT s.Spacecraft_ID, s.Spacecraft_Name, s.Model_Type, s.Crew_Capacity, s.Cargo_Cap_Kg, s.Op_Status, "
                + "c.Mission_Code AS Conflicting_Mission, "
                + "CAST(CASE WHEN s.Op_Status = 'Active' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available, "
                + "CASE WHEN s.Op_Status <> 'Active' THEN s.Op_Status "
                + "WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code ELSE 'Available' END AS Availability_Note "
                + "FROM SPACECRAFT s "
                + "OUTER APPLY (SELECT TOP (1) m.Mission_Code FROM MISSION m "
                + "WHERE m.Spacecraft_ID = s.Spacecraft_ID AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')"
                + OverlapSql(start, end, excludeMissionID) + " ORDER BY m.Planned_Launch) c "
                + "WHERE 1 = 1 "
                + (minCrew > 0 ? "AND s.Crew_Capacity >= " + minCrew + " " : "")
                + (minCargo > 0 ? "AND s.Cargo_Cap_Kg >= " + ToSqlNumber(minCargo) + " " : "")
                + ") x ";

            if (onlyAvailable)
                query += "WHERE x.Is_Available = 1 ";

            query += "ORDER BY x.Is_Available DESC, x.Spacecraft_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAvailableLaunchpads(DateTime start, DateTime end, string minPayloadClass, int excludeMissionID, bool onlyAvailable)
        {
            string query = "SELECT * FROM (SELECT p.Pad_ID, p.Pad_Name, p.Spaceport_Loc, p.Max_Payload_Cls, p.Avail_Status, "
                + "c.Mission_Code AS Conflicting_Mission, "
                + "CAST(CASE WHEN p.Avail_Status = 'Available' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available, "
                + "CASE WHEN p.Avail_Status <> 'Available' THEN p.Avail_Status "
                + "WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code ELSE 'Available' END AS Availability_Note "
                + "FROM LAUNCHPAD p "
                + "OUTER APPLY (SELECT TOP (1) m.Mission_Code FROM MISSION m "
                + "WHERE m.Pad_ID = p.Pad_ID AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')"
                + OverlapSql(start, end, excludeMissionID) + " ORDER BY m.Planned_Launch) c "
                + "WHERE 1 = 1 "
                + (string.IsNullOrWhiteSpace(minPayloadClass) ? "" : "AND " + PayloadRankSql("p.Max_Payload_Cls") + " >= " + PayloadRankSql("'" + EscapeText(minPayloadClass) + "'") + " ")
                + ") x ";

            if (onlyAvailable)
                query += "WHERE x.Is_Available = 1 ";

            query += "ORDER BY x.Is_Available DESC, x.Pad_Name";
            return dbMan.ExecuteReader(query);
        }

        // ---------- CREW AND FLEET REPORTS ----------
        public DataTable GetAstronautRosterBySpecialization()
        {
            string query = "SELECT * FROM vw_AstronautExperienceBands ORDER BY Spec_Title";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAstronautRoster()
        {
            string query = "SELECT * FROM vw_AstronautRoster ORDER BY Spec_Title, Years_Experience DESC";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetFleetStatus()
        {
            string query = "SELECT * FROM vw_FleetStatus ORDER BY Spacecraft_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetLaunchpadUtilization()
        {
            string query = "SELECT * FROM vw_LaunchpadUtilization ORDER BY Pad_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetFleetStatusSummary()
        {
            string query = "SELECT * FROM vw_FleetStatusSummary ORDER BY Asset_Type, Status_Value";
            return dbMan.ExecuteReader(query);
        }
        // =====================================================================
        // larin part
        // =====================================================================
        private string ToSqlDateTime(DateTime date)
        {
            return date.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        }

        // ---------- OUTPOSTS ----------
        public DataTable GetAllOutposts()
        {
            string query = "SELECT * FROM vw_OutpostList ORDER BY Outpost_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetOutpostByID(int outpostID)
        {
            string query = "SELECT * FROM vw_OutpostList WHERE Outpost_ID = " + outpostID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchOutposts(string name, string status, string facilityType)
        {
            string query = "SELECT * FROM vw_OutpostList WHERE Outpost_Name LIKE N'%" + EscapeText(name) + "%'";

            if (!string.IsNullOrWhiteSpace(status))
                query += " AND Op_Status = '" + EscapeText(status) + "'";
            if (!string.IsNullOrWhiteSpace(facilityType))
                query += " AND Facility_Type = '" + EscapeText(facilityType) + "'";

            query += " ORDER BY Outpost_Name";
            return dbMan.ExecuteReader(query);
        }
        public int AddOutpost(string name, string facilityType, string coordinates, int maxCapacity, string status, int bodyID)
        {
            string query = "INSERT INTO OUTPOST (Outpost_Name, Facility_Type, Coordinates, Max_Capacity, Op_Status, Body_ID) VALUES (N'" + EscapeText(name) + "', '" + EscapeText(facilityType) + "', '" + EscapeText(coordinates) + "', " + maxCapacity + ", '" + EscapeText(status) + "', " + bodyID + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateOutpost(int outpostID, string name, string facilityType, string coordinates, int maxCapacity, string status, int bodyID)
        {
            string query = "UPDATE OUTPOST SET Outpost_Name = N'" + EscapeText(name) + "', Facility_Type = '" + EscapeText(facilityType) + "', Coordinates = '" + EscapeText(coordinates) + "', Max_Capacity = " + maxCapacity + ", Op_Status = '" + EscapeText(status) + "', Body_ID = " + bodyID + " WHERE Outpost_ID = " + outpostID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteOutpost(int outpostID)
        {
            object used = dbMan.ExecuteScalar("SELECT (SELECT COUNT(*) FROM MISSION WHERE Outpost_ID = " + outpostID + ") + (SELECT COUNT(*) FROM HARVESTED_RESOURCE WHERE Outpost_ID = " + outpostID + ")");
            if (Convert.ToInt32(used) > 0)
            {
                MessageBox.Show("This outpost has missions or recorded resources. Set its status to Decommissioned instead of deleting.");
                return 0;
            }
            // life-support logs and protocol assignments are deleted by the database (ON DELETE CASCADE)
            string query = "DELETE FROM OUTPOST WHERE Outpost_ID = " + outpostID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsOutpostNameAvailable(string name, int? outpostID = null)
        {
            string query;

            if (outpostID == null)
            {
                query = "SELECT COUNT(*) FROM OUTPOST WHERE Outpost_Name = N'" + EscapeText(name) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM OUTPOST WHERE Outpost_Name = N'" + EscapeText(name) +
                        "' AND Outpost_ID <> " + outpostID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsOutpostDataValid(string name, string facilityType, string coordinates, int maxCapacity, string status, int bodyID)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the Outpost Name.");
                return false;
            }
            if (name.Trim().Length > 100)
            {
                MessageBox.Show("Outpost name cannot exceed 100 characters.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(facilityType))
            {
                MessageBox.Show("Please select the Facility Type.");
                return false;
            }
            if (bodyID <= 0)
            {
                MessageBox.Show("Please select the Celestial Body.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(coordinates))
            {
                MessageBox.Show("Please enter the Coordinates.");
                return false;
            }
            if (coordinates.Trim().Length > 60)
            {
                MessageBox.Show("Coordinates cannot exceed 60 characters.");
                return false;
            }
            if (maxCapacity <= 0)
            {
                MessageBox.Show("Max capacity must be greater than zero.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please select the Operational Status.");
                return false;
            }
            return true;
        }

        // ---------- HARVESTED RESOURCES ----------
        public DataTable GetOutpostOfficers()
        {
            string query = "SELECT User_ID, Full_Name FROM vw_OfficerPicker ORDER BY Full_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetAllHarvestedResources()
        {
            string query = "SELECT * FROM vw_ResourceLog ORDER BY Collection_Dt DESC";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetHarvestedResourceByID(int resourceID)
        {
            string query = "SELECT * FROM vw_ResourceLog WHERE Resource_ID = " + resourceID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchHarvestedResources(int outpostID, string resourceType)
        {
            string query = "SELECT * FROM vw_ResourceLog WHERE 1 = 1";

            if (outpostID > 0)
                query += " AND Outpost_ID = " + outpostID;
            if (!string.IsNullOrWhiteSpace(resourceType))
                query += " AND Resource_Type = '" + EscapeText(resourceType) + "'";

            query += " ORDER BY Collection_Dt DESC";
            return dbMan.ExecuteReader(query);
        }
        public int AddHarvestedResource(string resourceType, decimal quantity, string unit, string site, DateTime collectedOn, int outpostID, int recordedBy)
        {
            string query = "INSERT INTO HARVESTED_RESOURCE (Resource_Type, Quantity, Unit_Measure, Collection_Site, Collection_Dt, Outpost_ID, Recorded_By) VALUES ('" + EscapeText(resourceType) + "', " + ToSqlNumber(quantity) + ", '" + EscapeText(unit) + "', N'" + EscapeText(site) + "', '" + ToSqlDateTime(collectedOn) + "', " + outpostID + ", " + recordedBy + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateHarvestedResource(int resourceID, string resourceType, decimal quantity, string unit, string site, DateTime collectedOn, int outpostID, int recordedBy)
        {
            string query = "UPDATE HARVESTED_RESOURCE SET Resource_Type = '" + EscapeText(resourceType) + "', Quantity = " + ToSqlNumber(quantity) + ", Unit_Measure = '" + EscapeText(unit) + "', Collection_Site = N'" + EscapeText(site) + "', Collection_Dt = '" + ToSqlDateTime(collectedOn) + "', Outpost_ID = " + outpostID + ", Recorded_By = " + recordedBy + " WHERE Resource_ID = " + resourceID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteHarvestedResource(int resourceID)
        {
            string query = "DELETE FROM HARVESTED_RESOURCE WHERE Resource_ID = " + resourceID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsHarvestedResourceDataValid(int outpostID, string resourceType, decimal quantity, string unit, string site, int recordedBy)
        {
            if (outpostID <= 0)
            {
                MessageBox.Show("Please select an Outpost.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(resourceType))
            {
                MessageBox.Show("Please select the Resource Type.");
                return false;
            }
            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Please select the Unit.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(site))
            {
                MessageBox.Show("Please enter the Collection Site.");
                return false;
            }
            if (site.Trim().Length > 100)
            {
                MessageBox.Show("Collection site cannot exceed 100 characters.");
                return false;
            }
            if (recordedBy <= 0)
            {
                MessageBox.Show("Please select who recorded the harvest.");
                return false;
            }

            object active = dbMan.ExecuteScalar("SELECT COUNT(*) FROM [SYSTEM_USER] WHERE User_ID = " + recordedBy + " AND Account_Status = 'Active'");
            if (Convert.ToInt32(active) == 0)
            {
                MessageBox.Show("The selected officer account is inactive. Please choose an active officer.");
                return false;
            }
            return true;
        }

        // ---------- RECEIVE INCOMING CARGO (shared with Member 3: MANIFEST_CONTAINS) ----------
        public DataTable GetIncomingCargo(int outpostID, bool openOnly)
        {
            string query = "SELECT * FROM vw_IncomingCargo WHERE Outpost_ID = " + outpostID;

            if (openOnly)
                query += " AND Required_Qty > Received_Qty";

            query += " ORDER BY Manifest_Code, Item_Name";
            return dbMan.ExecuteReader(query);
        }
        // One transaction: lock the cargo line, check the shipment and the quantity,
        // add to Received_Qty and set the shipment to 'Partially Received' or 'Delivered'.
        // If anything is wrong the whole transaction is rolled back and the message is shown.
        public int ReceiveCargo(int manifestID, int cargoID, int quantity)
        {
            string query =
                "BEGIN TRY " +
                "BEGIN TRANSACTION; " +
                "DECLARE @Req INT, @Rec INT, @St VARCHAR(20); " +
                "SELECT @Req = mc.Required_Qty, @Rec = mc.Received_Qty, @St = sm.Shipment_Status " +
                "FROM MANIFEST_CONTAINS mc WITH (UPDLOCK, ROWLOCK) " +
                "JOIN SUPPLY_MANIFEST sm ON sm.Manifest_ID = mc.Manifest_ID " +
                "WHERE mc.Manifest_ID = " + manifestID + " AND mc.Cargo_ID = " + cargoID + "; " +
                "IF @Req IS NULL THROW 50001, 'This cargo line was not found.', 1; " +
                "IF @St NOT IN ('In Transit', 'Partially Received') THROW 50002, 'Cargo can only be received while the shipment is In Transit or Partially Received.', 1; " +
                "IF " + quantity + " <= 0 OR " + quantity + " > @Req - @Rec THROW 50003, 'The quantity is more than the amount still expected.', 1; " +
                "UPDATE MANIFEST_CONTAINS SET Received_Qty = Received_Qty + " + quantity + " WHERE Manifest_ID = " + manifestID + " AND Cargo_ID = " + cargoID + "; " +
                "UPDATE SUPPLY_MANIFEST SET Shipment_Status = CASE WHEN NOT EXISTS (SELECT 1 FROM MANIFEST_CONTAINS WHERE Manifest_ID = " + manifestID + " AND Received_Qty < Required_Qty) THEN 'Delivered' ELSE 'Partially Received' END WHERE Manifest_ID = " + manifestID + "; " +
                "COMMIT TRANSACTION; " +
                "END TRY " +
                "BEGIN CATCH " +
                "IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; " +
                "THROW; " +
                "END CATCH";

            return dbMan.ExecuteNonQuery(query);
        }

        // ---------- LIFE SUPPORT ----------
        // outpostID <= 0 means all outposts
        public DataTable GetLifeSupportLogs(int outpostID, bool alertsOnly)
        {
            string query = "SELECT * FROM vw_LifeSupportLogList WHERE 1 = 1";

            if (outpostID > 0)
                query += " AND Outpost_ID = " + outpostID;
            if (alertsOnly)
                query += " AND Alert_Flag = 1";

            query += " ORDER BY Log_Timestamp DESC, Outpost_Name";
            return dbMan.ExecuteReader(query);
        }
        // Alert_Flag is not sent: the trigger trg_LifeSupportLog_Alert sets it automatically
        public int AddLifeSupportReading(int outpostID, DateTime readingTime, decimal oxygen, decimal pressure, decimal temperature, decimal water)
        {
            string query = "INSERT INTO LIFE_SUPPORT_LOG (Outpost_ID, Log_Timestamp, O2_Level_Pct, Pressure_kPa, Temperature_C, Water_Liters) VALUES (" + outpostID + ", '" + ToSqlDateTime(readingTime) + "', " + ToSqlNumber(oxygen) + ", " + ToSqlNumber(pressure) + ", " + ToSqlNumber(temperature) + ", " + ToSqlNumber(water) + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public bool GetLifeSupportAlertFlag(int outpostID, DateTime readingTime)
        {
            string query = "SELECT COUNT(*) FROM LIFE_SUPPORT_LOG WHERE Outpost_ID = " + outpostID + " AND Log_Timestamp = '" + ToSqlDateTime(readingTime) + "' AND Alert_Flag = 1";
            object result = dbMan.ExecuteScalar(query);
            return Convert.ToInt32(result) > 0;
        }
        public bool IsLifeSupportDataValid(int outpostID, decimal oxygen, decimal pressure, decimal temperature, decimal water)
        {
            if (outpostID <= 0)
            {
                MessageBox.Show("Please select an Outpost.");
                return false;
            }
            if (oxygen < 0 || oxygen > 100)
            {
                MessageBox.Show("Oxygen level must be between 0 and 100 %.");
                return false;
            }
            if (pressure < 0 || pressure > 200)
            {
                MessageBox.Show("Pressure must be between 0 and 200 kPa.");
                return false;
            }
            if (temperature < -100 || temperature > 100)
            {
                MessageBox.Show("Temperature must be between -100 and 100 C.");
                return false;
            }
            if (water < 0)
            {
                MessageBox.Show("Water cannot be negative.");
                return false;
            }
            return true;
        }

        // ---------- EMERGENCY PROTOCOLS ----------
        public DataTable GetProtocolLibrary(string hazard, string severity)
        {
            string query = "SELECT * FROM vw_ProtocolList WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(hazard))
                query += " AND Hazard_Cat = '" + EscapeText(hazard) + "'";
            if (!string.IsNullOrWhiteSpace(severity))
                query += " AND Severity_Level = '" + EscapeText(severity) + "'";

            query += " ORDER BY Protocol_Code";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetOutpostProtocols(int outpostID)
        {
            string query = "SELECT * FROM vw_OutpostProtocols WHERE Outpost_ID = " + outpostID +
                           " ORDER BY CASE Activation_Status WHEN 'Active' THEN 0 WHEN 'Standby' THEN 1 ELSE 2 END, Protocol_Code";
            return dbMan.ExecuteReader(query);
        }
        public bool IsProtocolAssigned(int outpostID, int protocolID)
        {
            string query = "SELECT COUNT(*) FROM APPLIES_TO WHERE Outpost_ID = " + outpostID + " AND Protocol_ID = " + protocolID;
            object result = dbMan.ExecuteScalar(query);
            return Convert.ToInt32(result) > 0;
        }
        public int AssignProtocolToOutpost(int outpostID, int protocolID)
        {
            string query = "INSERT INTO APPLIES_TO (Outpost_ID, Protocol_ID, Activation_Status) VALUES (" + outpostID + ", " + protocolID + ", 'Standby')";
            return dbMan.ExecuteNonQuery(query);
        }
        // status: Standby / Active / Resolved. The trigger trg_Applies_StatusSync updates the outpost status.
        public int SetProtocolActivation(int outpostID, int protocolID, string status)
        {
            string query = "UPDATE APPLIES_TO SET Activation_Status = '" + EscapeText(status) + "' WHERE Outpost_ID = " + outpostID + " AND Protocol_ID = " + protocolID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int RemoveProtocolFromOutpost(int outpostID, int protocolID)
        {
            object status = dbMan.ExecuteScalar("SELECT Activation_Status FROM APPLIES_TO WHERE Outpost_ID = " + outpostID + " AND Protocol_ID = " + protocolID);
            if (Convert.ToString(status) == "Active")
            {
                MessageBox.Show("This protocol is Active. Mark it Resolved or set it to Standby before removing it.");
                return 0;
            }
            string query = "DELETE FROM APPLIES_TO WHERE Outpost_ID = " + outpostID + " AND Protocol_ID = " + protocolID;
            return dbMan.ExecuteNonQuery(query);
        }
        public string GetOutpostStatus(int outpostID)
        {
            object result = dbMan.ExecuteScalar("SELECT Op_Status FROM OUTPOST WHERE Outpost_ID = " + outpostID);
            return Convert.ToString(result);
        }

        // ---------- OUTPOST REPORTS ----------
        public DataTable GetResourceAvailabilityReport()
        {
            string query = "SELECT * FROM vw_ResourceAvailability ORDER BY Outpost_Name, Resource_Type";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetResourcesByTypeReport()
        {
            string query = "SELECT * FROM vw_ResourceByType ORDER BY Resource_Type";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetSupplyConsumptionReport()
        {
            string query = "SELECT * FROM vw_SupplyConsumption ORDER BY Outpost_Name, Item_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetLifeSupportConditionsReport()
        {
            string query = "SELECT * FROM vw_LifeSupportLatest ORDER BY Outpost_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetLifeSupportAlertsReport()
        {
            string query = "SELECT * FROM vw_LifeSupportAlerts ORDER BY Log_Timestamp DESC, Outpost_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetEmergencyProtocolReport()
        {
            string query = "SELECT * FROM vw_OutpostProtocols ORDER BY Outpost_Name, Protocol_Code";
            return dbMan.ExecuteReader(query);
        }
        // =====================================================================
        // HANA: SECURITY, ADMIN AND APP SHELL
        // Paste this whole block inside the Controller class, just before the
        // closing brace of the class (the second-to-last } in Controller.cs).
        // =====================================================================

        // ---------- PASSWORDS AND VALIDATION ----------
        // SHA-256, written as 64 lowercase hex letters (same as the hashes in the sample data)
        public string HashPassword(string password)
        {
            using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password ?? ""));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
        public bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                MessageBox.Show("The password must have at least 8 characters.");
                return false;
            }
            bool hasLetter = false;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c))
                    hasLetter = true;
                if (char.IsDigit(c))
                    hasDigit = true;
            }
            if (!hasLetter || !hasDigit)
            {
                MessageBox.Show("The password must contain at least one letter and one digit.");
                return false;
            }
            return true;
        }
        public bool IsEmailAvailable(string email, int? userID = null)
        {
            string query;

            if (userID == null)
            {
                query = "SELECT COUNT(*) FROM [SYSTEM_USER] WHERE Email = '" + EscapeText(email.Trim()) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM [SYSTEM_USER] WHERE Email = '" + EscapeText(email.Trim()) +
                        "' AND User_ID <> " + userID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsUserDataValid(string fullName, string email, string role, string detail)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the Full Name.");
                return false;
            }
            if (fullName.Trim().Length > 100)
            {
                MessageBox.Show("Full name cannot exceed 100 characters.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(email) || email.Trim().Length > 120
                || !System.Text.RegularExpressions.Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid Email (up to 120 characters).");
                return false;
            }
            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Please select the Role.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(detail))
            {
                MessageBox.Show("Please fill in the " + RoleDetailName(role) + ".");
                return false;
            }
            if (detail.Trim().Length > RoleDetailLength(role))
            {
                MessageBox.Show("The " + RoleDetailName(role) + " cannot exceed " + RoleDetailLength(role) + " characters.");
                return false;
            }
            return true;
        }
        private string RoleTable(string role)
        {
            if (role == "ADMIN")
                return "ADMIN";
            if (role == "PLANNER")
                return "PLANNER";
            return "OUTPOST_OFFICER";
        }
        private string RoleDetailColumn(string role)
        {
            if (role == "ADMIN")
                return "Admin_Clearance";
            if (role == "PLANNER")
                return "Planning_Division";
            return "Assigned_Shift";
        }
        public string RoleDetailName(string role)
        {
            if (role == "ADMIN")
                return "Admin clearance";
            if (role == "PLANNER")
                return "Planning division";
            return "Assigned shift";
        }
        private int RoleDetailLength(string role)
        {
            if (role == "PLANNER")
                return 80;
            return 50;
        }

        // ---------- LOGIN ----------
        // Returns the user row if the email and password are right (empty table if not).
        // The password is hashed here, so the real password never goes to the database.
        public DataTable Login(string email, string password)
        {
            string query = "SELECT User_ID, Full_Name, Email, Role_Type, Account_Status FROM [SYSTEM_USER] WHERE Email = '"
                + EscapeText(email.Trim()) + "' AND Password_Hash = '" + HashPassword(password) + "'";
            return dbMan.ExecuteReader(query);
        }

        // ---------- ACCOUNTS ----------
        // The user row and the role row (ADMIN / PLANNER / OUTPOST_OFFICER) are saved in ONE transaction.
        private int CreateUserRecord(string fullName, string email, string password, string role, string detail)
        {
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; "
                + "INSERT INTO [SYSTEM_USER] (Full_Name, Email, Password_Hash, Role_Type, Account_Status) VALUES (N'"
                + EscapeText(fullName.Trim()) + "', '" + EscapeText(email.Trim()) + "', '" + HashPassword(password) + "', '" + role + "', 'Active'); "
                + "DECLARE @id INT = SCOPE_IDENTITY(); "
                + "INSERT INTO " + RoleTable(role) + " (User_ID, " + RoleDetailColumn(role) + ") VALUES (@id, '" + EscapeText(detail.Trim()) + "'); "
                + "COMMIT TRANSACTION; SELECT @id AS User_ID;";

            DataTable dt = dbMan.ExecuteReader(query);
            if (dt == null || dt.Rows.Count == 0)
                return 0;
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        // Public sign-up: only Planner and Outpost officer accounts. Admins are created by another admin.
        public int SignUp(string fullName, string email, string password, string role, string detail)
        {
            if (role != "PLANNER" && role != "OUTPOST_OFFICER")
            {
                MessageBox.Show("Only Planner and Outpost officer accounts can be created here.");
                return 0;
            }
            return CreateUserRecord(fullName, email, password, role, detail);
        }
        // Admin screen: any role
        public int CreateUser(string fullName, string email, string password, string role, string detail)
        {
            if (Session.Role != "ADMIN")
            {
                MessageBox.Show("Only an admin can create users.");
                return 0;
            }
            return CreateUserRecord(fullName, email, password, role, detail);
        }
        public int ChangePassword(int userID, string currentPassword, string newPassword)
        {
            object ok = dbMan.ExecuteScalar("SELECT COUNT(*) FROM [SYSTEM_USER] WHERE User_ID = " + userID
                + " AND Password_Hash = '" + HashPassword(currentPassword) + "'");
            if (Convert.ToInt32(ok) == 0)
            {
                MessageBox.Show("The current password is wrong.");
                return 0;
            }
            string query = "UPDATE [SYSTEM_USER] SET Password_Hash = '" + HashPassword(newPassword) + "' WHERE User_ID = " + userID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int ResetPassword(int userID, string newPassword)
        {
            if (Session.Role != "ADMIN")
            {
                MessageBox.Show("Only an admin can reset a password.");
                return 0;
            }
            string query = "UPDATE [SYSTEM_USER] SET Password_Hash = '" + HashPassword(newPassword) + "' WHERE User_ID = " + userID;
            return dbMan.ExecuteNonQuery(query);
        }
        public DataTable GetAllUsers()
        {
            string query = "SELECT * FROM vw_UserDirectory ORDER BY Full_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetUserByID(int userID)
        {
            string query = "SELECT * FROM vw_UserDirectory WHERE User_ID = " + userID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchUsers(string text, string role, string status)
        {
            string query = "SELECT * FROM vw_UserDirectory WHERE (Full_Name LIKE N'%" + EscapeText(text) + "%' OR Email LIKE '%" + EscapeText(text) + "%')";

            if (!string.IsNullOrWhiteSpace(role))
                query += " AND Role_Type = '" + EscapeText(role) + "'";
            if (!string.IsNullOrWhiteSpace(status))
                query += " AND Account_Status = '" + EscapeText(status) + "'";

            query += " ORDER BY Full_Name";
            return dbMan.ExecuteReader(query);
        }
        // The role itself cannot be changed here (the trigger trg_SystemUser_RoleUpdateGuard protects it too)
        public int UpdateUser(int userID, string fullName, string email, string role, string detail)
        {
            if (Session.Role != "ADMIN")
            {
                MessageBox.Show("Only an admin can update users.");
                return 0;
            }
            string query = "SET XACT_ABORT ON; BEGIN TRANSACTION; "
                + "UPDATE [SYSTEM_USER] SET Full_Name = N'" + EscapeText(fullName.Trim()) + "', Email = '" + EscapeText(email.Trim()) + "' WHERE User_ID = " + userID + "; "
                + "UPDATE " + RoleTable(role) + " SET " + RoleDetailColumn(role) + " = '" + EscapeText(detail.Trim()) + "' WHERE User_ID = " + userID + "; "
                + "COMMIT TRANSACTION;";
            return dbMan.ExecuteNonQuery(query);
        }
        // status: Active / Inactive
        public int SetAccountStatus(int userID, string status)
        {
            if (Session.Role != "ADMIN")
            {
                MessageBox.Show("Only an admin can activate or deactivate accounts.");
                return 0;
            }
            if (status == "Inactive")
            {
                if (userID == Session.UserID)
                {
                    MessageBox.Show("You cannot deactivate your own account.");
                    return 0;
                }
                object isAdmin = dbMan.ExecuteScalar("SELECT COUNT(*) FROM [SYSTEM_USER] WHERE User_ID = " + userID + " AND Role_Type = 'ADMIN'");
                object otherAdmins = dbMan.ExecuteScalar("SELECT COUNT(*) FROM [SYSTEM_USER] WHERE Role_Type = 'ADMIN' AND Account_Status = 'Active' AND User_ID <> " + userID);
                if (Convert.ToInt32(isAdmin) > 0 && Convert.ToInt32(otherAdmins) == 0)
                {
                    MessageBox.Show("This is the last active admin. It cannot be deactivated.");
                    return 0;
                }
            }
            string query = "UPDATE [SYSTEM_USER] SET Account_Status = '" + EscapeText(status) + "' WHERE User_ID = " + userID;
            return dbMan.ExecuteNonQuery(query);
        }

        // ---------- SPECIALIZATIONS ----------
        public DataTable GetAllSpecializations()
        {
            string query = "SELECT Spec_ID, Spec_Title, Description, Required_Cert FROM SPECIALIZATION ORDER BY Spec_Title";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetSpecializationByID(int specID)
        {
            string query = "SELECT Spec_ID, Spec_Title, Description, Required_Cert FROM SPECIALIZATION WHERE Spec_ID = " + specID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchSpecializations(string searchText)
        {
            string query = "SELECT Spec_ID, Spec_Title, Description, Required_Cert FROM SPECIALIZATION WHERE Spec_Title LIKE '%" + EscapeText(searchText) + "%' ORDER BY Spec_Title";
            return dbMan.ExecuteReader(query);
        }
        public int AddSpecialization(string title, string description, string cert)
        {
            string query = "INSERT INTO SPECIALIZATION (Spec_Title, Description, Required_Cert) VALUES ('" + EscapeText(title.Trim()) + "', N'" + EscapeText(description.Trim()) + "', " + (string.IsNullOrWhiteSpace(cert) ? "NULL" : "'" + EscapeText(cert.Trim()) + "'") + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateSpecialization(int specID, string title, string description, string cert)
        {
            string query = "UPDATE SPECIALIZATION SET Spec_Title = '" + EscapeText(title.Trim()) + "', Description = N'" + EscapeText(description.Trim()) + "', Required_Cert = " + (string.IsNullOrWhiteSpace(cert) ? "NULL" : "'" + EscapeText(cert.Trim()) + "'") + " WHERE Spec_ID = " + specID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteSpecialization(int specID)
        {
            object used = dbMan.ExecuteScalar("SELECT COUNT(*) FROM ASTRONAUT WHERE Spec_ID = " + specID);
            if (Convert.ToInt32(used) > 0)
            {
                MessageBox.Show("Astronauts use this specialization, so it cannot be deleted.");
                return 0;
            }
            string query = "DELETE FROM SPECIALIZATION WHERE Spec_ID = " + specID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsSpecializationTitleAvailable(string title, int? specID = null)
        {
            string query;

            if (specID == null)
            {
                query = "SELECT COUNT(*) FROM SPECIALIZATION WHERE Spec_Title = '" + EscapeText(title.Trim()) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM SPECIALIZATION WHERE Spec_Title = '" + EscapeText(title.Trim()) +
                        "' AND Spec_ID <> " + specID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsSpecializationDataValid(string title, string description, string cert)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter the Title.");
                return false;
            }
            if (title.Trim().Length > 80)
            {
                MessageBox.Show("Title cannot exceed 80 characters.");
                return false;
            }
            if (description != null && description.Trim().Length > 255)
            {
                MessageBox.Show("Description cannot exceed 255 characters.");
                return false;
            }
            if (cert != null && cert.Trim().Length > 100)
            {
                MessageBox.Show("Required certificate cannot exceed 100 characters.");
                return false;
            }
            return true;
        }

        // ---------- CELESTIAL BODIES ----------
        public DataTable GetAllBodies()
        {
            string query = "SELECT Body_ID, Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere FROM CELESTIAL_BODY ORDER BY Body_Name";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetBodyByID(int bodyID)
        {
            string query = "SELECT Body_ID, Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere FROM CELESTIAL_BODY WHERE Body_ID = " + bodyID;
            return dbMan.ExecuteReader(query);
        }
        public DataTable SearchBodies(string searchText, string bodyType)
        {
            string query = "SELECT Body_ID, Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere FROM CELESTIAL_BODY WHERE Body_Name LIKE '%" + EscapeText(searchText) + "%'";

            if (!string.IsNullOrWhiteSpace(bodyType))
                query += " AND Body_Type = '" + EscapeText(bodyType) + "'";

            query += " ORDER BY Body_Name";
            return dbMan.ExecuteReader(query);
        }
        public int AddBody(string name, string bodyType, decimal distanceAU, decimal gravity, string atmosphere)
        {
            string query = "INSERT INTO CELESTIAL_BODY (Body_Name, Body_Type, Orbital_Dist_AU, Surface_Gravity, Atmosphere) VALUES ('" + EscapeText(name.Trim()) + "', '" + EscapeText(bodyType) + "', " + ToSqlNumber(distanceAU) + ", " + ToSqlNumber(gravity) + ", " + (string.IsNullOrWhiteSpace(atmosphere) ? "NULL" : "'" + EscapeText(atmosphere.Trim()) + "'") + ")";
            return dbMan.ExecuteNonQuery(query);
        }
        public int UpdateBody(int bodyID, string name, string bodyType, decimal distanceAU, decimal gravity, string atmosphere)
        {
            string query = "UPDATE CELESTIAL_BODY SET Body_Name = '" + EscapeText(name.Trim()) + "', Body_Type = '" + EscapeText(bodyType) + "', Orbital_Dist_AU = " + ToSqlNumber(distanceAU) + ", Surface_Gravity = " + ToSqlNumber(gravity) + ", Atmosphere = " + (string.IsNullOrWhiteSpace(atmosphere) ? "NULL" : "'" + EscapeText(atmosphere.Trim()) + "'") + " WHERE Body_ID = " + bodyID;
            return dbMan.ExecuteNonQuery(query);
        }
        public int DeleteBody(int bodyID)
        {
            object used = dbMan.ExecuteScalar("SELECT (SELECT COUNT(*) FROM MISSION WHERE Body_ID = " + bodyID + ") + (SELECT COUNT(*) FROM OUTPOST WHERE Body_ID = " + bodyID + ")");
            if (Convert.ToInt32(used) > 0)
            {
                MessageBox.Show("Missions or outposts use this celestial body, so it cannot be deleted.");
                return 0;
            }
            string query = "DELETE FROM CELESTIAL_BODY WHERE Body_ID = " + bodyID;
            return dbMan.ExecuteNonQuery(query);
        }
        public bool IsBodyNameAvailable(string name, int? bodyID = null)
        {
            string query;

            if (bodyID == null)
            {
                query = "SELECT COUNT(*) FROM CELESTIAL_BODY WHERE Body_Name = '" + EscapeText(name.Trim()) + "'";
            }
            else
            {
                query = "SELECT COUNT(*) FROM CELESTIAL_BODY WHERE Body_Name = '" + EscapeText(name.Trim()) +
                        "' AND Body_ID <> " + bodyID;
            }

            object result = dbMan.ExecuteScalar(query);
            int count = Convert.ToInt32(result);

            return count == 0;
        }
        public bool IsBodyDataValid(string name, string bodyType, decimal distanceAU, decimal gravity, string atmosphere)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the Name.");
                return false;
            }
            if (name.Trim().Length > 80)
            {
                MessageBox.Show("Name cannot exceed 80 characters.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(bodyType))
            {
                MessageBox.Show("Please select the Type.");
                return false;
            }
            if (distanceAU < 0)
            {
                MessageBox.Show("Distance cannot be negative.");
                return false;
            }
            if (gravity < 0)
            {
                MessageBox.Show("Gravity cannot be negative.");
                return false;
            }
            if (atmosphere != null && atmosphere.Trim().Length > 150)
            {
                MessageBox.Show("Atmosphere cannot exceed 150 characters.");
                return false;
            }
            return true;
        }

        // ---------- ADMIN DASHBOARD ----------
        public DataTable GetUserSummary()
        {
            string query = "SELECT Role_Type, COUNT(*) AS Total_Users, " +
                           "SUM(CASE WHEN Account_Status = 'Active' THEN 1 ELSE 0 END) AS Active_Users, " +
                           "SUM(CASE WHEN Account_Status = 'Inactive' THEN 1 ELSE 0 END) AS Inactive_Users " +
                           "FROM [SYSTEM_USER] GROUP BY Role_Type ORDER BY Role_Type";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetSystemActivity()
        {
            string query =
                "SELECT 'Active user accounts' AS Metric, COUNT(*) AS Total FROM [SYSTEM_USER] WHERE Account_Status = 'Active' UNION ALL " +
                "SELECT 'Astronauts available', COUNT(*) FROM ASTRONAUT WHERE Availability_Status = 'Available' UNION ALL " +
                "SELECT 'Spacecraft active', COUNT(*) FROM SPACECRAFT WHERE Op_Status = 'Active' UNION ALL " +
                "SELECT 'Launchpads available', COUNT(*) FROM LAUNCHPAD WHERE Avail_Status = 'Available' UNION ALL " +
                "SELECT 'Missions in progress', COUNT(*) FROM MISSION WHERE Mission_Status = 'In Progress' UNION ALL " +
                "SELECT 'Missions planned or scheduled', COUNT(*) FROM MISSION WHERE Mission_Status IN ('Planned', 'Scheduled') UNION ALL " +
                "SELECT 'Shipments in transit', COUNT(*) FROM SUPPLY_MANIFEST WHERE Shipment_Status IN ('In Transit', 'Partially Received') UNION ALL " +
                "SELECT 'Outposts operational', COUNT(*) FROM OUTPOST WHERE Op_Status = 'Operational' UNION ALL " +
                "SELECT 'Outposts in emergency', COUNT(*) FROM OUTPOST WHERE Op_Status = 'Emergency' UNION ALL " +
                "SELECT 'Active emergency protocols', COUNT(*) FROM APPLIES_TO WHERE Activation_Status = 'Active' UNION ALL " +
                "SELECT 'Life-support alerts (all logs)', COUNT(*) FROM LIFE_SUPPORT_LOG WHERE Alert_Flag = 1";
            return dbMan.ExecuteReader(query);
        }
        public DataTable GetRecentMissions()
        {
            string query = "SELECT TOP (10) Mission_Code, Mission_Name, Mission_Status, Planned_Launch, Spacecraft_Name, Planner_Name FROM vw_MissionReport ORDER BY Planned_Launch DESC";
            return dbMan.ExecuteReader(query);
        }

    }

}