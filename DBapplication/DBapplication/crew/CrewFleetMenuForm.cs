// Member 2 start menu: one button per task (not per table).
// Member 1 can replace this by adding the same items to the main window's role-based menu:
//   Admin   -> Spacecraft, Launchpads (canEdit = true)
//   Planner -> Availability checker, Astronauts (canEdit = false), Reports
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DBapplication
{
    public class CrewFleetMenuForm : Form
    {
        private readonly bool _canEdit;

        public CrewFleetMenuForm() : this(true) { }

        /// <param name="canEdit">true for admins, false for planners (read-only lists)</param>
        public CrewFleetMenuForm(bool canEdit)
        {
            _canEdit = canEdit;
            Text = "Crew and Fleet";
            Size = new Size(360, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.FlowDirection = FlowDirection.TopDown;
            panel.WrapContents = false;
            panel.Padding = new Padding(30, 20, 30, 10);

            panel.Controls.Add(MenuButton("Astronauts", delegate { new AstronautForm(_canEdit).ShowDialog(this); }));
            panel.Controls.Add(MenuButton("Spacecraft", delegate { new SpacecraftForm(_canEdit).ShowDialog(this); }));
            panel.Controls.Add(MenuButton("Launchpads", delegate { new LaunchpadForm(_canEdit).ShowDialog(this); }));
            panel.Controls.Add(MenuButton("Availability checker", delegate { new AvailabilityForm().ShowDialog(this); }));
            panel.Controls.Add(MenuButton("Crew and fleet reports", delegate { new CrewFleetReportsForm().ShowDialog(this); }));
            Controls.Add(panel);
        }

        private static Button MenuButton(string text, Action action)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = 280;
            b.Height = 46;
            b.Margin = new Padding(3, 3, 3, 10);
            b.Click += delegate { CrewFleetUi.Try(action); };
            return b;
        }
    }
}
