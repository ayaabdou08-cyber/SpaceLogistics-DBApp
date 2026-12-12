// Availability checker for astronauts, spacecraft and launchpads (Member 2)
// Uses: vw_SpecializationList, sp_AvailableAstronauts, sp_AvailableSpacecraft, sp_AvailableLaunchpads
// Member 3 can open it from the scheduling form:
//     new AvailabilityForm(plannedLaunch, plannedReturn, currentMissionIdOrNull).ShowDialog();
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static DBapplication.CrewFleetDb;

namespace DBapplication
{
    public class AvailabilityForm : Form
    {
        private readonly int? _excludeMission;
        private readonly DateTimePicker _start = new DateTimePicker();
        private readonly DateTimePicker _end = new DateTimePicker();
        private readonly CheckBox _only = new CheckBox();
        private readonly Label _summary = new Label();

        private readonly DataGridView _gAst = CrewFleetUi.Grid();
        private readonly DataGridView _gSc = CrewFleetUi.Grid();
        private readonly DataGridView _gPad = CrewFleetUi.Grid();

        private readonly ComboBox _spec = new ComboBox();
        private readonly NumericUpDown _minCrew = CrewFleetUi.Num(0, 100, 0);
        private readonly NumericUpDown _minCargo = CrewFleetUi.Num(0, 1000000, 0);
        private readonly ComboBox _minPayload = CrewFleetUi.Combo("(Any)", "Light", "Medium", "Heavy", "Super Heavy");

        public AvailabilityForm() : this(null, null, null) { }

        /// <param name="start">mission start (null = today)</param>
        /// <param name="end">mission end (null = start + 30 days)</param>
        /// <param name="excludeMission">when editing a mission, so it does not conflict with itself</param>
        public AvailabilityForm(DateTime? start, DateTime? end, int? excludeMission)
        {
            _excludeMission = excludeMission;
            Text = "Availability checker";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;

            _start.Format = DateTimePickerFormat.Short;
            _end.Format = DateTimePickerFormat.Short;
            _start.Value = start.HasValue ? start.Value.Date : DateTime.Today;
            _end.Value = end.HasValue ? end.Value.Date : _start.Value.AddDays(30);
            _only.Text = "Show only available";
            _only.AutoSize = true;
            _only.Margin = new Padding(12, 8, 3, 3);
            _summary.AutoSize = true;
            _summary.Margin = new Padding(12, 8, 3, 3);

            FlowLayoutPanel top = new FlowLayoutPanel();
            top.Dock = DockStyle.Top; top.Height = 48; top.Padding = new Padding(6); top.WrapContents = false;
            top.Controls.Add(CrewFleetUi.Lbl("From"));  top.Controls.Add(_start);
            top.Controls.Add(CrewFleetUi.Lbl("To"));    top.Controls.Add(_end);
            top.Controls.Add(_only);
            top.Controls.Add(CrewFleetUi.Btn("Check availability", Check));
            top.Controls.Add(_summary);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(MakeTab("Astronauts", _gAst,
                CrewFleetUi.Lbl("Specialization"), _spec));
            tabs.TabPages.Add(MakeTab("Spacecraft", _gSc,
                CrewFleetUi.Lbl("Min. crew seats"), _minCrew, CrewFleetUi.Lbl("Min. cargo (kg)"), _minCargo));
            tabs.TabPages.Add(MakeTab("Launchpads", _gPad,
                CrewFleetUi.Lbl("Min. payload class"), _minPayload));

            Label legend = new Label();
            legend.Text = "Green = available for these dates     Red = not available (reason shown)";
            legend.Dock = DockStyle.Bottom; legend.Padding = new Padding(8, 4, 0, 4); legend.AutoSize = false; legend.Height = 26;

            Controls.Add(tabs);
            Controls.Add(legend);
            Controls.Add(top);

            _gAst.DataBindingComplete += delegate { Colour(_gAst); };
            _gSc.DataBindingComplete += delegate { Colour(_gSc); };
            _gPad.DataBindingComplete += delegate { Colour(_gPad); };

            Load += delegate
            {
                CrewFleetUi.Try(delegate
                {
                    CrewFleetUi.Bind(_spec, View("vw_SpecializationList", "Spec_Title"), "Spec_Title", "Spec_ID", "(All specializations)");
                    Check();
                });
            };
        }

        private static TabPage MakeTab(string title, DataGridView grid, params Control[] filters)
        {
            TabPage page = new TabPage(title);
            FlowLayoutPanel f = new FlowLayoutPanel();
            f.Dock = DockStyle.Top; f.Height = 40; f.Padding = new Padding(4); f.WrapContents = false;
            foreach (Control c in filters) f.Controls.Add(c);
            page.Controls.Add(grid);     // Fill control first
            page.Controls.Add(f);
            return page;
        }

        private void Check()
        {
            if (_end.Value.Date < _start.Value.Date)
            {
                MessageBox.Show("The end date cannot be before the start date.", "Check dates",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DateTime s = _start.Value.Date, e = _end.Value.Date;

            DataTable ast = Proc("sp_AvailableAstronauts",
                P("@Start", s), P("@End", e),
                P("@Spec_ID", CrewFleetUi.IntOrNull(_spec.SelectedValue)),
                P("@ExcludeMission", _excludeMission),
                P("@OnlyAvailable", _only.Checked));

            DataTable sc = Proc("sp_AvailableSpacecraft",
                P("@Start", s), P("@End", e),
                P("@Min_Crew", _minCrew.Value > 0 ? (object)(int)_minCrew.Value : null),
                P("@Min_Cargo_Kg", _minCargo.Value > 0 ? (object)_minCargo.Value : null),
                P("@ExcludeMission", _excludeMission),
                P("@OnlyAvailable", _only.Checked));

            DataTable pad = Proc("sp_AvailableLaunchpads",
                P("@Start", s), P("@End", e),
                P("@Min_Payload_Cls", _minPayload.SelectedIndex == 0 ? null : _minPayload.SelectedItem.ToString()),
                P("@ExcludeMission", _excludeMission),
                P("@OnlyAvailable", _only.Checked));

            _gAst.DataSource = ast;
            CrewFleetUi.Hide(_gAst, "Astronaut_ID", "Spec_ID", "Is_Available");
            _gSc.DataSource = sc;
            CrewFleetUi.Hide(_gSc, "Spacecraft_ID", "Is_Available");
            _gPad.DataSource = pad;
            CrewFleetUi.Hide(_gPad, "Pad_ID", "Is_Available");

            _summary.Text = string.Format("Free: {0} astronauts, {1} spacecraft, {2} launchpads",
                CountFree(ast), CountFree(sc), CountFree(pad));
        }

        private static int CountFree(DataTable t)
        {
            int n = 0;
            foreach (DataRow r in t.Rows)
                if (Convert.ToBoolean(r["Is_Available"])) n++;
            return n;
        }

        private static void Colour(DataGridView g)
        {
            foreach (DataGridViewRow row in g.Rows)
            {
                DataRowView v = row.DataBoundItem as DataRowView;
                if (v == null) continue;
                bool ok = Convert.ToBoolean(v["Is_Available"]);
                row.DefaultCellStyle.BackColor = ok ? Color.FromArgb(220, 245, 220) : Color.FromArgb(250, 225, 225);
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }
    }
}
