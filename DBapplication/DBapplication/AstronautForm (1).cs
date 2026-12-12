// Astronaut register / edit / search form (Member 2)
// Uses: vw_SpecializationList, sp_SearchAstronauts, sp_SaveAstronaut, sp_DeleteAstronaut
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static DBapplication.CrewFleetDb;

namespace DBapplication
{
    public class AstronautForm : Form
    {
        private readonly bool _canEdit;
        private readonly DataGridView _grid = CrewFleetUi.Grid();

        // search controls
        private readonly TextBox _sName = new TextBox();
        private readonly ComboBox _sSpec = new ComboBox();
        private readonly ComboBox _sStatus = CrewFleetUi.Combo("(All statuses)", "Available", "On Leave", "Training", "Retired");
        private readonly NumericUpDown _sExp = CrewFleetUi.Num(0, 50, 0);

        // editor controls
        private readonly TextBox _fname = new TextBox();
        private readonly TextBox _minit = new TextBox();
        private readonly TextBox _lname = new TextBox();
        private readonly DateTimePicker _dob = new DateTimePicker();
        private readonly TextBox _nation = new TextBox();
        private readonly NumericUpDown _exp = CrewFleetUi.Num(0, 50, 0);
        private readonly ComboBox _status = CrewFleetUi.Combo("Available", "On Leave", "Training", "Retired");
        private readonly ComboBox _spec = new ComboBox();
        private readonly TextBox _quals = new TextBox();
        private int? _currentId;

        public AstronautForm() : this(true) { }

        /// <param name="canEdit">false = read-only view (e.g. for planners)</param>
        public AstronautForm(bool canEdit)
        {
            _canEdit = canEdit;
            Text = "Astronauts";
            Size = new Size(1150, 650);
            StartPosition = FormStartPosition.CenterParent;

            _dob.Format = DateTimePickerFormat.Short;
            _dob.MinDate = new DateTime(1930, 1, 1);
            _dob.MaxDate = DateTime.Today.AddYears(-21);
            _dob.Value = new DateTime(1990, 1, 1);
            _minit.MaxLength = 1; _fname.MaxLength = 40; _lname.MaxLength = 40; _nation.MaxLength = 50;
            _quals.Multiline = true; _quals.Height = 80; _quals.ScrollBars = ScrollBars.Vertical;

            // ---- search bar ----
            FlowLayoutPanel top = new FlowLayoutPanel();
            top.Dock = DockStyle.Top; top.Height = 48; top.Padding = new Padding(6); top.WrapContents = false;
            top.Controls.Add(CrewFleetUi.Lbl("Name"));           top.Controls.Add(_sName);
            top.Controls.Add(CrewFleetUi.Lbl("Specialization")); top.Controls.Add(_sSpec);
            top.Controls.Add(CrewFleetUi.Lbl("Status"));         top.Controls.Add(_sStatus);
            top.Controls.Add(CrewFleetUi.Lbl("Min. experience (years)")); top.Controls.Add(_sExp);
            top.Controls.Add(CrewFleetUi.Btn("Search", Search));
            top.Controls.Add(CrewFleetUi.Btn("Reset", ResetSearch));

            // ---- editor panel ----
            Panel right = new Panel();
            right.Dock = DockStyle.Right; right.Width = 400; right.Padding = new Padding(8);
            right.Enabled = _canEdit;
            TableLayoutPanel t = CrewFleetUi.FormTable();
            CrewFleetUi.AddField(t, "First name", _fname);
            CrewFleetUi.AddField(t, "Middle initial", _minit);
            CrewFleetUi.AddField(t, "Last name", _lname);
            CrewFleetUi.AddField(t, "Date of birth", _dob);
            CrewFleetUi.AddField(t, "Nationality", _nation);
            CrewFleetUi.AddField(t, "Years of experience", _exp);
            CrewFleetUi.AddField(t, "Availability", _status);
            CrewFleetUi.AddField(t, "Specialization", _spec);
            CrewFleetUi.AddField(t, "Qualifications", _quals);
            Label hint = new Label();
            hint.Text = "Separate qualifications with a semicolon ( ; )";
            hint.AutoSize = true; hint.ForeColor = Color.DimGray;
            CrewFleetUi.AddWide(t, hint);
            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.AutoSize = true;
            buttons.Controls.Add(CrewFleetUi.Btn("New", ClearEditor));
            buttons.Controls.Add(CrewFleetUi.Btn("Save", Save));
            buttons.Controls.Add(CrewFleetUi.Btn("Delete", Delete));
            CrewFleetUi.AddWide(t, buttons);
            right.Controls.Add(t);

            // add the Fill control first, so it docks last
            Controls.Add(_grid);
            Controls.Add(right);
            Controls.Add(top);

            _grid.SelectionChanged += delegate { FillEditor(); };
            Load += delegate { CrewFleetUi.Try(delegate { LoadLookups(); Search(); }); };
        }

        private void LoadLookups()
        {
            DataTable specs = View("vw_SpecializationList", "Spec_Title");
            CrewFleetUi.Bind(_sSpec, specs, "Spec_Title", "Spec_ID", "(All specializations)");
            CrewFleetUi.Bind(_spec, specs, "Spec_Title", "Spec_ID", null);
        }

        private void ResetSearch()
        {
            _sName.Clear(); _sSpec.SelectedIndex = 0; _sStatus.SelectedIndex = 0; _sExp.Value = 0;
            Search();
        }

        private void Search()
        {
            DataTable dt = Proc("sp_SearchAstronauts",
                P("@Name", CrewFleetUi.NullIfEmpty(_sName.Text)),
                P("@Spec_ID", CrewFleetUi.IntOrNull(_sSpec.SelectedValue)),
                P("@Nationality", null),
                P("@Min_Experience", _sExp.Value > 0 ? (object)(int)_sExp.Value : null),
                P("@Status", _sStatus.SelectedIndex == 0 ? null : _sStatus.SelectedItem.ToString()));
            _grid.DataSource = dt;
            CrewFleetUi.Hide(_grid, "Astronaut_ID", "Fname", "Minit", "Lname", "Spec_ID");
        }

        private void FillEditor()
        {
            if (_grid.CurrentRow == null) return;
            DataRowView v = _grid.CurrentRow.DataBoundItem as DataRowView;
            if (v == null) return;
            DataRow r = v.Row;
            _currentId = Convert.ToInt32(r["Astronaut_ID"]);
            _fname.Text = Convert.ToString(r["Fname"]);
            _minit.Text = r["Minit"] == DBNull.Value ? "" : Convert.ToString(r["Minit"]).Trim();
            _lname.Text = Convert.ToString(r["Lname"]);
            _dob.Value = Convert.ToDateTime(r["DOB"]);
            _nation.Text = Convert.ToString(r["Nationality"]);
            _exp.Value = Convert.ToInt32(r["Years_Experience"]);
            _status.SelectedItem = Convert.ToString(r["Availability_Status"]);
            _spec.SelectedValue = Convert.ToInt32(r["Spec_ID"]);
            _quals.Text = r["Qualifications"] == DBNull.Value ? "" : Convert.ToString(r["Qualifications"]);
        }

        private void ClearEditor()
        {
            _currentId = null;
            _fname.Clear(); _minit.Clear(); _lname.Clear(); _nation.Clear(); _quals.Clear();
            _dob.Value = new DateTime(1990, 1, 1);
            _exp.Value = 0; _status.SelectedIndex = 0;
            if (_spec.Items.Count > 0) _spec.SelectedIndex = 0;
            _grid.ClearSelection();
            _fname.Focus();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(_fname.Text) || string.IsNullOrWhiteSpace(_lname.Text)
                || string.IsNullOrWhiteSpace(_nation.Text))
            {
                MessageBox.Show("Please enter the first name, last name and nationality.", "Missing data",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataTable res = Proc("sp_SaveAstronaut",
                P("@Astronaut_ID", _currentId),
                P("@Fname", _fname.Text.Trim()),
                P("@Minit", CrewFleetUi.NullIfEmpty(_minit.Text)),
                P("@Lname", _lname.Text.Trim()),
                P("@DOB", _dob.Value.Date),
                P("@Nationality", _nation.Text.Trim()),
                P("@Years_Experience", (int)_exp.Value),
                P("@Availability_Status", _status.SelectedItem.ToString()),
                P("@Spec_ID", CrewFleetUi.IntOrNull(_spec.SelectedValue)),
                P("@Qualifications", CrewFleetUi.NullIfEmpty(_quals.Text)));

            int id = Convert.ToInt32(res.Rows[0][0]);
            Search();
            CrewFleetUi.SelectById(_grid, "Astronaut_ID", id);
            MessageBox.Show("Astronaut saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete()
        {
            if (_currentId == null)
            {
                MessageBox.Show("Select an astronaut first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this astronaut?", "Confirm", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes) return;
            Proc("sp_DeleteAstronaut", P("@Astronaut_ID", _currentId));
            ClearEditor();
            Search();
        }
    }
}
