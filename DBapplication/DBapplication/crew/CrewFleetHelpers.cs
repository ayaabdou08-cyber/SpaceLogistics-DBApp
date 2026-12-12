// =====================================================================
// MEMBER 2 - Crew and Fleet module (C# WinForms, .NET Framework)
// Shared helpers: database access (views + parameterized SQL, NO stored procedures)
// and small UI helpers. No SQL text is ever typed by the user.
// Uses the project's own DBManager connection string, so nothing is duplicated.
// =====================================================================
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
    public static class CrewFleetDb
    {
        // Uses the team's shared connection string from DBManager (one place to change it).
        public static string ConnectionString
        {
            get { return DBManager.getConnectionString(); }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        // ---------------------------------------------------------------
        // The forms call Proc("name", parameters). There are no stored
        // procedures in the database: each "name" below is a parameterized
        // SQL command that lives in this C# file.
        // ---------------------------------------------------------------
        public static DataTable Proc(string name, params SqlParameter[] ps)
        {
            Dictionary<string, object> v = new Dictionary<string, object>();
            if (ps != null)
                foreach (SqlParameter p in ps) v[p.ParameterName] = p.Value;

            switch (name)
            {
                case "sp_SearchAstronauts": return SearchAstronauts(v);
                case "sp_SaveAstronaut": return SaveAstronaut(v);
                case "sp_DeleteAstronaut": return DeleteAstronaut(v);
                case "sp_SaveSpacecraft": return SaveSpacecraft(v);
                case "sp_DeleteSpacecraft": return DeleteSpacecraft(v);
                case "sp_SaveLaunchpad": return SaveLaunchpad(v);
                case "sp_DeleteLaunchpad": return DeleteLaunchpad(v);
                case "sp_AvailableAstronauts": return AvailableAstronauts(v);
                case "sp_AvailableSpacecraft": return AvailableSpacecraft(v);
                case "sp_AvailableLaunchpads": return AvailableLaunchpads(v);
                default: throw new ArgumentException("Unknown command: " + name);
            }
        }

        // ---- small helpers ----
        private static bool IsNull(object o) { return o == null || o == DBNull.Value; }

        private static SqlCommand Cmd(SqlConnection cn, SqlTransaction tx, string sql,
                                      Dictionary<string, object> v, string[] names)
        {
            SqlCommand cmd = new SqlCommand(sql, cn, tx);
            foreach (string n in names)
                cmd.Parameters.Add(new SqlParameter(n, IsNull(v[n]) ? DBNull.Value : v[n]));
            return cmd;
        }

        private static DataTable Query(string sql, Dictionary<string, object> v, params string[] names)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = Cmd(cn, null, sql, v, names))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private static object Scalar(SqlConnection cn, SqlTransaction tx, string sql,
                                     Dictionary<string, object> v, params string[] names)
        {
            using (SqlCommand cmd = Cmd(cn, tx, sql, v, names)) return cmd.ExecuteScalar();
        }

        private static int Exec(SqlConnection cn, SqlTransaction tx, string sql,
                                Dictionary<string, object> v, params string[] names)
        {
            using (SqlCommand cmd = Cmd(cn, tx, sql, v, names)) return cmd.ExecuteNonQuery();
        }

        private static DataTable IdTable(string column, int id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(column, typeof(int));
            dt.Rows.Add(id);
            return dt;
        }

        // ================= ASTRONAUTS =================
        private static DataTable SearchAstronauts(Dictionary<string, object> v)
        {
            return Query(@"
SELECT * FROM vw_AstronautList
WHERE (@Name           IS NULL OR Full_Name LIKE N'%' + @Name + N'%')
  AND (@Spec_ID        IS NULL OR Spec_ID = @Spec_ID)
  AND (@Nationality    IS NULL OR Nationality = @Nationality)
  AND (@Min_Experience IS NULL OR Years_Experience >= @Min_Experience)
  AND (@Status         IS NULL OR Availability_Status = @Status)
ORDER BY Full_Name",
                v, "@Name", "@Spec_ID", "@Nationality", "@Min_Experience", "@Status");
        }

        // One transaction: the astronaut AND the multivalued qualifications.
        private static DataTable SaveAstronaut(Dictionary<string, object> v)
        {
            DateTime dob = Convert.ToDateTime(v["@DOB"]).Date;
            int exp = Convert.ToInt32(v["@Years_Experience"]);
            DateTime today = DateTime.Today;
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;

            if (age < 21)
                throw new CrewFleetException("An astronaut must be at least 21 years old.");
            if (exp < 0 || exp > age - 18)
                throw new CrewFleetException("Years of experience is not consistent with the date of birth.");

            List<string> quals = new List<string>();
            string raw = IsNull(v["@Qualifications"]) ? "" : Convert.ToString(v["@Qualifications"]);
            foreach (string part in raw.Split(';'))
            {
                string q = part.Trim();
                if (q.Length == 0 || quals.Contains(q)) continue;
                if (q.Length > 80)
                    throw new CrewFleetException("A single qualification can be at most 80 characters.");
                quals.Add(q);
            }

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())   // rolls back automatically on any error
                {
                    if (IsNull(v["@Spec_ID"]) || Convert.ToInt32(Scalar(cn, tx,
                        "SELECT COUNT(*) FROM SPECIALIZATION WHERE Spec_ID = @Spec_ID", v, "@Spec_ID")) == 0)
                        throw new CrewFleetException("Please choose a specialization.");

                    bool isNew = IsNull(v["@Astronaut_ID"]);
                    if (!isNew) v["@Astronaut_ID"] = Convert.ToInt32(v["@Astronaut_ID"]);

                    int dup = Convert.ToInt32(Scalar(cn, tx, @"
SELECT COUNT(*) FROM ASTRONAUT
WHERE Fname = @Fname AND Lname = @Lname AND DOB = @DOB
  AND (@Astronaut_ID IS NULL OR Astronaut_ID <> @Astronaut_ID)",
                        v, "@Fname", "@Lname", "@DOB", "@Astronaut_ID"));
                    if (dup > 0)
                        throw new CrewFleetException("An astronaut with the same name and date of birth already exists.");

                    int id;
                    if (isNew)
                    {
                        id = Convert.ToInt32(Scalar(cn, tx, @"
INSERT INTO ASTRONAUT (Fname, Minit, Lname, DOB, Nationality, Years_Experience, Availability_Status, Spec_ID)
VALUES (@Fname, @Minit, @Lname, @DOB, @Nationality, @Years_Experience, @Availability_Status, @Spec_ID);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            v, "@Fname", "@Minit", "@Lname", "@DOB", "@Nationality",
                            "@Years_Experience", "@Availability_Status", "@Spec_ID"));
                    }
                    else
                    {
                        int rows = Exec(cn, tx, @"
UPDATE ASTRONAUT
SET Fname = @Fname, Minit = @Minit, Lname = @Lname, DOB = @DOB, Nationality = @Nationality,
    Years_Experience = @Years_Experience, Availability_Status = @Availability_Status, Spec_ID = @Spec_ID
WHERE Astronaut_ID = @Astronaut_ID",
                            v, "@Fname", "@Minit", "@Lname", "@DOB", "@Nationality",
                            "@Years_Experience", "@Availability_Status", "@Spec_ID", "@Astronaut_ID");
                        if (rows == 0) throw new CrewFleetException("Astronaut not found.");
                        id = Convert.ToInt32(v["@Astronaut_ID"]);
                    }

                    // replace the multivalued attribute
                    Dictionary<string, object> qv = new Dictionary<string, object>();
                    qv["@Astronaut_ID"] = id;
                    Exec(cn, tx, "DELETE FROM ASTRONAUT_QUALIFICATION WHERE Astronaut_ID = @Astronaut_ID",
                         qv, "@Astronaut_ID");
                    foreach (string q in quals)
                    {
                        qv["@Qualification"] = q;
                        Exec(cn, tx, "INSERT INTO ASTRONAUT_QUALIFICATION (Astronaut_ID, Qualification) VALUES (@Astronaut_ID, @Qualification)",
                             qv, "@Astronaut_ID", "@Qualification");
                    }

                    tx.Commit();
                    return IdTable("Astronaut_ID", id);
                }
            }
        }

        private static DataTable DeleteAstronaut(Dictionary<string, object> v)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                if (Convert.ToInt32(Scalar(cn, null, "SELECT COUNT(*) FROM ASSIGNED_TO WHERE Astronaut_ID = @Astronaut_ID",
                                           v, "@Astronaut_ID")) > 0)
                    throw new CrewFleetException("This astronaut has mission history. Set the status to Retired instead of deleting.");
                if (Exec(cn, null, "DELETE FROM ASTRONAUT WHERE Astronaut_ID = @Astronaut_ID", v, "@Astronaut_ID") == 0)
                    throw new CrewFleetException("Astronaut not found.");   // qualifications cascade
            }
            return new DataTable();
        }

        // ================= SPACECRAFT =================
        private static DataTable SaveSpacecraft(Dictionary<string, object> v)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                if (Convert.ToInt32(Scalar(cn, null, @"
SELECT COUNT(*) FROM SPACECRAFT
WHERE Spacecraft_Name = @Spacecraft_Name AND (@Spacecraft_ID IS NULL OR Spacecraft_ID <> @Spacecraft_ID)",
                        v, "@Spacecraft_Name", "@Spacecraft_ID")) > 0)
                    throw new CrewFleetException("A spacecraft with this name already exists.");

                int id;
                if (IsNull(v["@Spacecraft_ID"]))
                {
                    id = Convert.ToInt32(Scalar(cn, null, @"
INSERT INTO SPACECRAFT (Spacecraft_Name, Model_Type, Crew_Capacity, Cargo_Cap_Kg, Op_Status)
VALUES (@Spacecraft_Name, @Model_Type, @Crew_Capacity, @Cargo_Cap_Kg, @Op_Status);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        v, "@Spacecraft_Name", "@Model_Type", "@Crew_Capacity", "@Cargo_Cap_Kg", "@Op_Status"));
                }
                else
                {
                    if (Exec(cn, null, @"
UPDATE SPACECRAFT
SET Spacecraft_Name = @Spacecraft_Name, Model_Type = @Model_Type, Crew_Capacity = @Crew_Capacity,
    Cargo_Cap_Kg = @Cargo_Cap_Kg, Op_Status = @Op_Status
WHERE Spacecraft_ID = @Spacecraft_ID",
                        v, "@Spacecraft_Name", "@Model_Type", "@Crew_Capacity", "@Cargo_Cap_Kg", "@Op_Status", "@Spacecraft_ID") == 0)
                        throw new CrewFleetException("Spacecraft not found.");
                    id = Convert.ToInt32(v["@Spacecraft_ID"]);
                }
                return IdTable("Spacecraft_ID", id);
            }
        }

        private static DataTable DeleteSpacecraft(Dictionary<string, object> v)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                if (Convert.ToInt32(Scalar(cn, null, "SELECT COUNT(*) FROM MISSION WHERE Spacecraft_ID = @Spacecraft_ID",
                                           v, "@Spacecraft_ID")) > 0)
                    throw new CrewFleetException("This spacecraft is used by missions. Set its status to Retired instead of deleting.");
                if (Exec(cn, null, "DELETE FROM SPACECRAFT WHERE Spacecraft_ID = @Spacecraft_ID", v, "@Spacecraft_ID") == 0)
                    throw new CrewFleetException("Spacecraft not found.");
            }
            return new DataTable();
        }

        // ================= LAUNCHPADS =================
        private static DataTable SaveLaunchpad(Dictionary<string, object> v)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                if (Convert.ToInt32(Scalar(cn, null, @"
SELECT COUNT(*) FROM LAUNCHPAD
WHERE Pad_Name = @Pad_Name AND (@Pad_ID IS NULL OR Pad_ID <> @Pad_ID)",
                        v, "@Pad_Name", "@Pad_ID")) > 0)
                    throw new CrewFleetException("A launchpad with this name already exists.");

                int id;
                if (IsNull(v["@Pad_ID"]))
                {
                    id = Convert.ToInt32(Scalar(cn, null, @"
INSERT INTO LAUNCHPAD (Pad_Name, Spaceport_Loc, Max_Payload_Cls, Avail_Status)
VALUES (@Pad_Name, @Spaceport_Loc, @Max_Payload_Cls, @Avail_Status);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        v, "@Pad_Name", "@Spaceport_Loc", "@Max_Payload_Cls", "@Avail_Status"));
                }
                else
                {
                    if (Exec(cn, null, @"
UPDATE LAUNCHPAD
SET Pad_Name = @Pad_Name, Spaceport_Loc = @Spaceport_Loc,
    Max_Payload_Cls = @Max_Payload_Cls, Avail_Status = @Avail_Status
WHERE Pad_ID = @Pad_ID",
                        v, "@Pad_Name", "@Spaceport_Loc", "@Max_Payload_Cls", "@Avail_Status", "@Pad_ID") == 0)
                        throw new CrewFleetException("Launchpad not found.");
                    id = Convert.ToInt32(v["@Pad_ID"]);
                }
                return IdTable("Pad_ID", id);
            }
        }

        private static DataTable DeleteLaunchpad(Dictionary<string, object> v)
        {
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                if (Convert.ToInt32(Scalar(cn, null, "SELECT COUNT(*) FROM MISSION WHERE Pad_ID = @Pad_ID",
                                           v, "@Pad_ID")) > 0)
                    throw new CrewFleetException("This launchpad is used by missions. Set its status to Decommissioned instead of deleting.");
                if (Exec(cn, null, "DELETE FROM LAUNCHPAD WHERE Pad_ID = @Pad_ID", v, "@Pad_ID") == 0)
                    throw new CrewFleetException("Launchpad not found.");
            }
            return new DataTable();
        }

        // ================= AVAILABILITY CHECKER (agreed with Member 3) =================
        private static void CheckDates(Dictionary<string, object> v)
        {
            if (Convert.ToDateTime(v["@End"]) < Convert.ToDateTime(v["@Start"]))
                throw new CrewFleetException("The end date cannot be before the start date.");
        }

        private static DataTable AvailableAstronauts(Dictionary<string, object> v)
        {
            CheckDates(v);
            return Query(@"
SELECT a.Astronaut_ID, a.Full_Name, a.Spec_ID, a.Spec_Title, a.Years_Experience, a.Availability_Status,
       c.Mission_Code AS Conflicting_Mission,
       CAST(CASE WHEN a.Availability_Status = 'Available' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available,
       CASE WHEN a.Availability_Status <> 'Available' THEN a.Availability_Status
            WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code
            ELSE 'Available' END AS Availability_Note
FROM vw_AstronautList a
OUTER APPLY (SELECT TOP (1) m.Mission_Code
             FROM ASSIGNED_TO t
             JOIN MISSION m ON m.Mission_ID = t.Mission_ID
             WHERE t.Astronaut_ID = a.Astronaut_ID
               AND (m.Mission_Status IN ('Scheduled', 'In Progress')
                    OR (m.Mission_Status = 'Planned'
                        AND m.Planned_Launch <= @End
                        AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start))
               AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
             ORDER BY m.Planned_Launch) c
WHERE (@Spec_ID IS NULL OR a.Spec_ID = @Spec_ID)
  AND (@OnlyAvailable = 0 OR (a.Availability_Status = 'Available' AND c.Mission_Code IS NULL))
ORDER BY Is_Available DESC, a.Years_Experience DESC, a.Full_Name",
                v, "@Start", "@End", "@Spec_ID", "@ExcludeMission", "@OnlyAvailable");
        }

        private static DataTable AvailableSpacecraft(Dictionary<string, object> v)
        {
            CheckDates(v);
            return Query(@"
SELECT s.Spacecraft_ID, s.Spacecraft_Name, s.Model_Type, s.Crew_Capacity, s.Cargo_Cap_Kg, s.Op_Status,
       c.Mission_Code AS Conflicting_Mission,
       CAST(CASE WHEN s.Op_Status = 'Active' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available,
       CASE WHEN s.Op_Status <> 'Active' THEN s.Op_Status
            WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code
            ELSE 'Available' END AS Availability_Note
FROM SPACECRAFT s
OUTER APPLY (SELECT TOP (1) m.Mission_Code
             FROM MISSION m
             WHERE m.Spacecraft_ID = s.Spacecraft_ID
               AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
               AND m.Planned_Launch <= @End
               AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
               AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
             ORDER BY m.Planned_Launch) c
WHERE (@Min_Crew     IS NULL OR s.Crew_Capacity >= @Min_Crew)
  AND (@Min_Cargo_Kg IS NULL OR s.Cargo_Cap_Kg  >= @Min_Cargo_Kg)
  AND (@OnlyAvailable = 0 OR (s.Op_Status = 'Active' AND c.Mission_Code IS NULL))
ORDER BY Is_Available DESC, s.Spacecraft_Name",
                v, "@Start", "@End", "@Min_Crew", "@Min_Cargo_Kg", "@ExcludeMission", "@OnlyAvailable");
        }

        private static DataTable AvailableLaunchpads(Dictionary<string, object> v)
        {
            CheckDates(v);
            return Query(@"
SELECT p.Pad_ID, p.Pad_Name, p.Spaceport_Loc, p.Max_Payload_Cls, p.Avail_Status,
       c.Mission_Code AS Conflicting_Mission,
       CAST(CASE WHEN p.Avail_Status = 'Available' AND c.Mission_Code IS NULL THEN 1 ELSE 0 END AS BIT) AS Is_Available,
       CASE WHEN p.Avail_Status <> 'Available' THEN p.Avail_Status
            WHEN c.Mission_Code IS NOT NULL THEN 'Busy on ' + c.Mission_Code
            ELSE 'Available' END AS Availability_Note
FROM LAUNCHPAD p
OUTER APPLY (SELECT TOP (1) m.Mission_Code
             FROM MISSION m
             WHERE m.Pad_ID = p.Pad_ID
               AND m.Mission_Status IN ('Planned', 'Scheduled', 'In Progress')
               AND m.Planned_Launch <= @End
               AND ISNULL(m.Planned_Return, m.Planned_Launch) >= @Start
               AND (@ExcludeMission IS NULL OR m.Mission_ID <> @ExcludeMission)
             ORDER BY m.Planned_Launch) c
WHERE (@Min_Payload_Cls IS NULL
       OR (CASE p.Max_Payload_Cls WHEN 'Light' THEN 1 WHEN 'Medium' THEN 2 WHEN 'Heavy' THEN 3 WHEN 'Super Heavy' THEN 4 ELSE 0 END)
        >= (CASE @Min_Payload_Cls  WHEN 'Light' THEN 1 WHEN 'Medium' THEN 2 WHEN 'Heavy' THEN 3 WHEN 'Super Heavy' THEN 4 ELSE 0 END))
  AND (@OnlyAvailable = 0 OR (p.Avail_Status = 'Available' AND c.Mission_Code IS NULL))
ORDER BY Is_Available DESC, p.Pad_Name",
                v, "@Start", "@End", "@Min_Payload_Cls", "@ExcludeMission", "@OnlyAvailable");
        }

        /// <summary>Reads a view. Only constant view names from our own code are passed in.</summary>
        public static DataTable View(string viewName, string orderBy)
        {
            string sql = "SELECT * FROM " + viewName + (orderBy != null ? " ORDER BY " + orderBy : "");
            using (SqlConnection cn = new SqlConnection(ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    /// <summary>A business-rule message that is safe to show to the user.</summary>
    public class CrewFleetException : Exception
    {
        public CrewFleetException(string message) : base(message) { }
    }

    public static class CrewFleetUi
    {
        /// <summary>Runs an action and shows a friendly message instead of a technical error.</summary>
        public static void Try(Action action)
        {
            try { action(); }
            catch (SqlException ex)
            {
                string msg;
                if (ex.Number >= 50000) msg = ex.Message;                       // our own THROW messages
                else if (ex.Number == 2627 || ex.Number == 2601) msg = "A record with the same unique value already exists.";
                else if (ex.Number == 547) msg = "A value is not allowed, or this record is linked to other data.";
                else if (ex.Number == -1 || ex.Number == 53 || ex.Number == 4060 || ex.Number == 18456)
                    msg = "Cannot connect to the database. Please contact the administrator.";
                else msg = "The request was rejected. Please check the values and try again.";
                MessageBox.Show(msg, "Cannot complete the action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (CrewFleetException ex)
            {
                MessageBox.Show(ex.Message, "Cannot complete the action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string NullIfEmpty(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        public static int? IntOrNull(object v)
        {
            if (v == null || v == DBNull.Value) return null;
            return Convert.ToInt32(v);
        }

        public static Label Lbl(string text)
        {
            Label l = new Label();
            l.Text = text; l.AutoSize = true; l.Margin = new Padding(8, 8, 2, 0);
            return l;
        }

        public static Button Btn(string text, Action action)
        {
            Button b = new Button();
            b.Text = text; b.AutoSize = true; b.Padding = new Padding(6, 2, 6, 2);
            b.Click += delegate { Try(action); };
            return b;
        }

        public static ComboBox Combo(params string[] items)
        {
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.AddRange(items);
            c.SelectedIndex = 0;
            return c;
        }

        /// <summary>Fills a dropdown so it shows names (display) but returns IDs (value).</summary>
        public static void Bind(ComboBox cb, DataTable dt, string display, string value, string allText)
        {
            DataTable src = dt.Copy();
            if (allText != null)
            {
                DataRow r = src.NewRow();
                r[display] = allText;
                r[value] = DBNull.Value;
                src.Rows.InsertAt(r, 0);
            }
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.DisplayMember = display;
            cb.ValueMember = value;
            cb.DataSource = src;
        }

        public static DataGridView Grid()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            g.BackgroundColor = SystemColors.Window;
            g.DataBindingComplete += delegate
            {
                foreach (DataGridViewColumn c in g.Columns) c.HeaderText = c.Name.Replace('_', ' ');
            };
            return g;
        }

        public static void Hide(DataGridView g, params string[] columns)
        {
            foreach (string n in columns)
                if (g.Columns.Contains(n)) g.Columns[n].Visible = false;
        }

        // ---- simple two-column form layout ----
        public static TableLayoutPanel FormTable()
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.ColumnCount = 2;
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.Dock = DockStyle.Top;
            t.AutoSize = true;
            t.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            return t;
        }

        public static void AddField(TableLayoutPanel t, string label, Control c)
        {
            t.RowCount = t.RowCount + 1;
            int r = t.RowCount - 1;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label l = new Label();
            l.Text = label; l.AutoSize = true; l.Anchor = AnchorStyles.Left; l.Margin = new Padding(3, 8, 3, 3);
            c.Dock = DockStyle.Fill;
            t.Controls.Add(l, 0, r);
            t.Controls.Add(c, 1, r);
        }

        public static void AddWide(TableLayoutPanel t, Control c)
        {
            t.RowCount = t.RowCount + 1;
            int r = t.RowCount - 1;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(c, 0, r);
            t.SetColumnSpan(c, 2);
        }

        public static NumericUpDown Num(int min, int max, int value)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min; n.Maximum = max; n.Value = value;
            return n;
        }

        /// <summary>Selects (and scrolls to) the row whose column equals the given ID.</summary>
        public static void SelectById(DataGridView g, string idColumn, int id)
        {
            foreach (DataGridViewRow row in g.Rows)
            {
                DataRowView v = row.DataBoundItem as DataRowView;
                if (v != null && Convert.ToInt32(v[idColumn]) == id)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                        if (cell.Visible) { g.CurrentCell = cell; break; }
                    return;
                }
            }
        }

        // ---- CSV export for reports ----
        public static void ExportCsv(DataGridView g, string defaultName)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = defaultName;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var cols = g.Columns.Cast<DataGridViewColumn>()
                            .Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Join(",", cols.Select(c => Csv(c.HeaderText))));
                foreach (DataGridViewRow row in g.Rows)
                    sb.AppendLine(string.Join(",", cols.Select(c => Csv(row.Cells[c.Index].Value))));
                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Report exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string Csv(object v)
        {
            string s = (v == null || v == DBNull.Value) ? "" : Convert.ToString(v);
            if (s.IndexOfAny(new char[] { ',', '"', '\n', '\r' }) >= 0)
                s = "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
