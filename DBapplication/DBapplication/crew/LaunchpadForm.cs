// Launchpad management form (Member 2)
// Uses: vw_LaunchpadList, sp_SaveLaunchpad, sp_DeleteLaunchpad
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static DBapplication.CrewFleetDb;

namespace DBapplication
{
    public class LaunchpadForm : Form
    {
        private readonly bool _canEdit;
        private readonly DataGridView _grid = CrewFleetUi.Grid();
        private DataTable _table;

        private readonly TextBox _search = new TextBox();
        private readonly ComboBox _statusFilter = CrewFleetUi.Combo("(All statuses)", "Available", "Under Maintenance", "Decommissioned");

        private readonly TextBox _name = new TextBox();
        private readonly TextBox _loc = new TextBox();
        private readonly ComboBox _payload = CrewFleetUi.Combo("Light", "Medium", "Heavy", "Super Heavy");
        private readonly ComboBox _status = CrewFleetUi.Combo("Available", "Under Maintenance", "Decommissioned");
        private int? _currentId;

        public LaunchpadForm() : this(true) { }

        /// <param name="canEdit">true for admins; false = read-only view</param>
        public LaunchpadForm(bool canEdit)
        {
            _canEdit = canEdit;
            Text = "Launchpads";
            Size = new Size(1050, 600);
            StartPosition = FormStartPosition.CenterParent;
            _name.MaxLength = 80; _loc.MaxLength = 100;

            FlowLayoutPanel top = new FlowLayoutPanel();
            top.Dock = DockStyle.Top; top.Height = 48; top.Padding = new Padding(6); top.WrapContents = false;
            top.Controls.Add(CrewFleetUi.Lbl("Name or location")); top.Controls.Add(_search);
            top.Controls.Add(CrewFleetUi.Lbl("Status"));           top.Controls.Add(_statusFilter);
            top.Controls.Add(CrewFleetUi.Btn("Search", ApplyFilter));
            top.Controls.Add(CrewFleetUi.Btn("Reset", delegate { _search.Clear(); _statusFilter.SelectedIndex = 0; ApplyFilter(); }));

            Panel right = new Panel();
            right.Dock = DockStyle.Right; right.Width = 380; right.Padding = new Padding(8);
            right.Enabled = _canEdit;
            TableLayoutPanel t = CrewFleetUi.FormTable();
            CrewFleetUi.AddField(t, "Launchpad name", _name);
            CrewFleetUi.AddField(t, "Spaceport location", _loc);
            CrewFleetUi.AddField(t, "Max payload class", _payload);
            CrewFleetUi.AddField(t, "Availability", _status);
            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.AutoSize = true;
            buttons.Controls.Add(CrewFleetUi.Btn("New", ClearEditor));
            buttons.Controls.Add(CrewFleetUi.Btn("Save", Save));
            buttons.Controls.Add(CrewFleetUi.Btn("Delete", Delete));
            CrewFleetUi.AddWide(t, buttons);
            right.Controls.Add(t);

            Controls.Add(_grid);
            Controls.Add(right);
            Controls.Add(top);

            _grid.SelectionChanged += delegate { FillEditor(); };
            Load += delegate { CrewFleetUi.Try(LoadData); };
        }

        private void LoadData()
        {
            _table = View("vw_LaunchpadList", "Pad_Name");
            _grid.DataSource = _table.DefaultView;
            CrewFleetUi.Hide(_grid, "Pad_ID");
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_table == null) return;
            string f = "1=1";
            if (_search.Text.Trim().Length > 0)
            {
                string s = _search.Text.Trim().Replace("'", "''");
                f += " AND (Pad_Name LIKE '%" + s + "%' OR Spaceport_Loc LIKE '%" + s + "%')";
            }
            if (_statusFilter.SelectedIndex > 0)
                f += " AND Avail_Status = '" + _statusFilter.SelectedItem + "'";
            try { _table.DefaultView.RowFilter = f; }
            catch (Exception) { _table.DefaultView.RowFilter = ""; }
        }

        private void FillEditor()
        {
            if (_grid.CurrentRow == null) return;
            DataRowView v = _grid.CurrentRow.DataBoundItem as DataRowView;
            if (v == null) return;
            DataRow r = v.Row;
            _currentId = Convert.ToInt32(r["Pad_ID"]);
            _name.Text = Convert.ToString(r["Pad_Name"]);
            _loc.Text = Convert.ToString(r["Spaceport_Loc"]);
            _payload.SelectedItem = Convert.ToString(r["Max_Payload_Cls"]);
            _status.SelectedItem = Convert.ToString(r["Avail_Status"]);
        }

        private void ClearEditor()
        {
            _currentId = null;
            _name.Clear(); _loc.Clear(); _payload.SelectedIndex = 0; _status.SelectedIndex = 0;
            _grid.ClearSelection();
            _name.Focus();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_loc.Text))
            {
                MessageBox.Show("Please enter the launchpad name and the spaceport location.", "Missing data",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataTable res = Proc("sp_SaveLaunchpad",
                P("@Pad_ID", _currentId),
                P("@Pad_Name", _name.Text.Trim()),
                P("@Spaceport_Loc", _loc.Text.Trim()),
                P("@Max_Payload_Cls", _payload.SelectedItem.ToString()),
                P("@Avail_Status", _status.SelectedItem.ToString()));

            int id = Convert.ToInt32(res.Rows[0][0]);
            LoadData();
            CrewFleetUi.SelectById(_grid, "Pad_ID", id);
            MessageBox.Show("Launchpad saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete()
        {
            if (_currentId == null)
            {
                MessageBox.Show("Select a launchpad first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this launchpad?", "Confirm", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes) return;
            Proc("sp_DeleteLaunchpad", P("@Pad_ID", _currentId));
            ClearEditor();
            LoadData();
        }
    }
}
