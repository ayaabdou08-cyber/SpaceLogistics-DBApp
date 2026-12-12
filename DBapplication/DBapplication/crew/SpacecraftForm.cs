// Spacecraft registration / update form (Member 2)
// Uses: vw_SpacecraftList, sp_SaveSpacecraft, sp_DeleteSpacecraft
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static DBapplication.CrewFleetDb;

namespace DBapplication
{
    public class SpacecraftForm : Form
    {
        private readonly bool _canEdit;
        private readonly DataGridView _grid = CrewFleetUi.Grid();
        private DataTable _table;

        private readonly TextBox _search = new TextBox();
        private readonly ComboBox _statusFilter = CrewFleetUi.Combo("(All statuses)", "Active", "Maintenance", "Retired");

        private readonly TextBox _name = new TextBox();
        private readonly ComboBox _model = new ComboBox();
        private readonly NumericUpDown _crew = CrewFleetUi.Num(0, 100, 4);
        private readonly NumericUpDown _cargo = CrewFleetUi.Num(1, 1000000, 10000);
        private readonly ComboBox _status = CrewFleetUi.Combo("Active", "Maintenance", "Retired");
        private int? _currentId;

        public SpacecraftForm() : this(true) { }

        /// <param name="canEdit">true for admins; false = read-only view</param>
        public SpacecraftForm(bool canEdit)
        {
            _canEdit = canEdit;
            Text = "Spacecraft";
            Size = new Size(1050, 600);
            StartPosition = FormStartPosition.CenterParent;

            _name.MaxLength = 80;
            _model.DropDownStyle = ComboBoxStyle.DropDown;
            _model.MaxLength = 40;
            _model.Items.AddRange(new object[] { "Deep Space Capsule", "Interplanetary Cruiser",
                "Lunar Lander", "Orbital Shuttle", "Cargo Freighter" });
            _cargo.ThousandsSeparator = true;

            FlowLayoutPanel top = new FlowLayoutPanel();
            top.Dock = DockStyle.Top; top.Height = 48; top.Padding = new Padding(6); top.WrapContents = false;
            top.Controls.Add(CrewFleetUi.Lbl("Name"));   top.Controls.Add(_search);
            top.Controls.Add(CrewFleetUi.Lbl("Status")); top.Controls.Add(_statusFilter);
            top.Controls.Add(CrewFleetUi.Btn("Search", ApplyFilter));
            top.Controls.Add(CrewFleetUi.Btn("Reset", delegate { _search.Clear(); _statusFilter.SelectedIndex = 0; ApplyFilter(); }));

            Panel right = new Panel();
            right.Dock = DockStyle.Right; right.Width = 380; right.Padding = new Padding(8);
            right.Enabled = _canEdit;
            TableLayoutPanel t = CrewFleetUi.FormTable();
            CrewFleetUi.AddField(t, "Spacecraft name", _name);
            CrewFleetUi.AddField(t, "Model type", _model);
            CrewFleetUi.AddField(t, "Crew capacity", _crew);
            CrewFleetUi.AddField(t, "Cargo capacity (kg)", _cargo);
            CrewFleetUi.AddField(t, "Operational status", _status);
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
            _table = View("vw_SpacecraftList", "Spacecraft_Name");
            _grid.DataSource = _table.DefaultView;
            CrewFleetUi.Hide(_grid, "Spacecraft_ID");
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_table == null) return;
            string f = "1=1";
            if (_search.Text.Trim().Length > 0)
                f += " AND Spacecraft_Name LIKE '%" + _search.Text.Trim().Replace("'", "''") + "%'";
            if (_statusFilter.SelectedIndex > 0)
                f += " AND Op_Status = '" + _statusFilter.SelectedItem + "'";
            try { _table.DefaultView.RowFilter = f; }
            catch (Exception) { _table.DefaultView.RowFilter = ""; }   // odd characters typed: show everything
        }

        private void FillEditor()
        {
            if (_grid.CurrentRow == null) return;
            DataRowView v = _grid.CurrentRow.DataBoundItem as DataRowView;
            if (v == null) return;
            DataRow r = v.Row;
            _currentId = Convert.ToInt32(r["Spacecraft_ID"]);
            _name.Text = Convert.ToString(r["Spacecraft_Name"]);
            _model.Text = Convert.ToString(r["Model_Type"]);
            _crew.Value = Convert.ToInt32(r["Crew_Capacity"]);
            _cargo.Value = Math.Min(_cargo.Maximum, Math.Max(_cargo.Minimum, Convert.ToDecimal(r["Cargo_Cap_Kg"])));
            _status.SelectedItem = Convert.ToString(r["Op_Status"]);
        }

        private void ClearEditor()
        {
            _currentId = null;
            _name.Clear(); _model.Text = ""; _crew.Value = 4; _cargo.Value = 10000; _status.SelectedIndex = 0;
            _grid.ClearSelection();
            _name.Focus();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_model.Text))
            {
                MessageBox.Show("Please enter the spacecraft name and model type.", "Missing data",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataTable res = Proc("sp_SaveSpacecraft",
                P("@Spacecraft_ID", _currentId),
                P("@Spacecraft_Name", _name.Text.Trim()),
                P("@Model_Type", _model.Text.Trim()),
                P("@Crew_Capacity", (int)_crew.Value),
                P("@Cargo_Cap_Kg", _cargo.Value),
                P("@Op_Status", _status.SelectedItem.ToString()));

            int id = Convert.ToInt32(res.Rows[0][0]);
            LoadData();
            CrewFleetUi.SelectById(_grid, "Spacecraft_ID", id);
            MessageBox.Show("Spacecraft saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete()
        {
            if (_currentId == null)
            {
                MessageBox.Show("Select a spacecraft first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this spacecraft?", "Confirm", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes) return;
            Proc("sp_DeleteSpacecraft", P("@Spacecraft_ID", _currentId));
            ClearEditor();
            LoadData();
        }
    }
}
