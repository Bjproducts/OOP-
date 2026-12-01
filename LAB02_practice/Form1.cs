using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GDIDrawer;

namespace LAB02_practice
{
    public partial class Form1 : Form
    {
        private readonly List<Drone> _drones =
            new List<Drone>();

        private readonly Random _random =
            new Random();

        private CDrawer _canvas;

        private int _gridRefreshCounter;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(
            object sender,
            EventArgs e)
        {
            Drone.Drag =
                (float)UI_DragNud.Value;

            CreateArena();
        }

        private void CreateArena()
        {
            UI_Timer.Stop();

            if (_canvas != null)
            {
                _canvas.Close();
                _canvas = null;
            }

            _canvas = new CDrawer(
                900,
                600,
                false,
                true
            );

            // Position the CDrawer beside the Form.
            _canvas.Position = new Point(
                Right + 10,
                Top
            );

            _drones.Clear();

            int requestedDroneCount =
                (int)UI_DroneCountNud.Value;

            try
            {
                for (int index = 0;
                     index < requestedDroneCount;
                     index++)
                {
                    Drone regularDrone =
                        CreateRegularDrone();

                    _drones.Add(regularDrone);
                }

                Drone scoutDrone =
                    CreateScoutDrone();

                _drones.Add(scoutDrone);
            }
            catch (InvalidOperationException exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Drone creation failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            _gridRefreshCounter = 0;

            UpdateGrid();

            UI_Timer.Start();
        }

        private Drone CreateRegularDrone()
        {
            const int maximumAttempts = 5000;

            for (int attempt = 0;
                 attempt < maximumAttempts;
                 attempt++)
            {
                Drone candidate = new Drone(
                    _canvas,
                    MakeRandomColor()
                );

                bool overlaps =
                    _drones.Any(
                        existingDrone =>
                            existingDrone.Equals(candidate)
                    );

                if (!overlaps)
                    return candidate;
            }

            throw new InvalidOperationException(
                "A non-overlapping regular drone "
                + "could not be created."
            );
        }

        private Drone CreateScoutDrone()
        {
            const int maximumAttempts = 5000;

            for (int attempt = 0;
                 attempt < maximumAttempts;
                 attempt++)
            {
                Drone candidate =
                    new Drone(_canvas);

                bool overlaps =
                    _drones.Any(
                        existingDrone =>
                            existingDrone.Equals(candidate)
                    );

                if (!overlaps)
                    return candidate;
            }

            throw new InvalidOperationException(
                "A non-overlapping scout drone "
                + "could not be created."
            );
        }

        private Color MakeRandomColor()
        {
            return Color.FromArgb(
                _random.Next(70, 256),
                _random.Next(70, 256),
                _random.Next(70, 256)
            );
        }

        private void UI_Timer_Tick(
            object sender,
            EventArgs e)
        {
            if (_canvas == null)
                return;

            _canvas.Clear();

            // Move every drone first.
            foreach (Drone drone in _drones)
            {
                drone.Move(
                    _canvas,
                    _drones
                );
            }

            // Draw every drone afterward.
            foreach (Drone drone in _drones)
            {
                drone.Show(_canvas);
            }

            _canvas.Render();

            // Refresh the grid about every 350 ms,
            // instead of every 35 ms.
            _gridRefreshCounter++;

            if (_gridRefreshCounter >= 10)
            {
                _gridRefreshCounter = 0;
                UpdateGrid();
            }
        }

        private void UpdateGrid()
        {
            List<Drone> displayDrones =
                new List<Drone>(_drones);

            if (UI_RadiusRb.Checked)
            {
                displayDrones.Sort();
            }
            else if (UI_EnergyRb.Checked)
            {
                displayDrones.Sort(
                    Drone.CompareEnergy
                );
            }
            else if (UI_CollisionsRb.Checked)
            {
                displayDrones.Sort(
                    Drone.CompareCollisons
                );
            }
            else if (UI_TotalCollisionsRb.Checked)
            {
                displayDrones.Sort(
                    Drone.CompareTotalCollisons
                );
            }

            UI_DroneGrid.DataSource = null;
            UI_DroneGrid.DataSource = displayDrones;

            HideColumn("Position");
            HideColumn("Velocity");
            HideColumn("Target");
            HideColumn("DroneColor");

            if (UI_DroneGrid.Columns["Energy"] != null)
            {
                UI_DroneGrid
                    .Columns["Energy"]
                    .DefaultCellStyle
                    .Format = "F1";
            }

            foreach (DataGridViewRow row
                     in UI_DroneGrid.Rows)
            {
                Drone drone =
                    row.DataBoundItem as Drone;

                if (drone == null)
                    continue;

                DataGridViewCell radiusCell =
                    row.Cells["Radius"];

                if (radiusCell != null)
                {
                    radiusCell.Style.BackColor =
                        drone.Active
                            ? drone.DroneColor
                            : Color.Gray;

                    radiusCell.Style.ForeColor =
                        Color.Black;
                }
            }

            UI_DroneGrid.AutoResizeColumns(
                DataGridViewAutoSizeColumnsMode
                    .DisplayedCells
            );
        }

        private void HideColumn(string columnName)
        {
            if (UI_DroneGrid.Columns[columnName] != null)
            {
                UI_DroneGrid
                    .Columns[columnName]
                    .Visible = false;
            }
        }

        private void UI_NewArenaBtn_Click(
            object sender,
            EventArgs e)
        {
            CreateArena();
        }

        private void UI_DragNud_ValueChanged(
            object sender,
            EventArgs e)
        {
            Drone.Drag =
                (float)UI_DragNud.Value;
        }

        private void UI_SortRadio_Click(
            object sender,
            EventArgs e)
        {
            UpdateGrid();
        }

        private void Form1_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.R:
                    RechargeDisabledDrones();
                    break;

                case Keys.S:
                    UI_RadiusRb.Checked = true;
                    UpdateGrid();
                    break;

                case Keys.E:
                    UI_EnergyRb.Checked = true;
                    UpdateGrid();
                    break;

                case Keys.C:
                    UI_CollisionsRb.Checked = true;
                    UpdateGrid();
                    break;

                case Keys.T:
                    UI_TotalCollisionsRb.Checked = true;
                    UpdateGrid();
                    break;

                case Keys.Delete:
                    RemoveDisabledDrones();
                    break;
            }
        }

        private void RechargeDisabledDrones()
        {
            foreach (Drone drone in _drones)
            {
                if (Drone.isDisabled(drone))
                {
                    drone.Recharge(50f);
                }
            }

            UpdateGrid();
        }

        private void RemoveDisabledDrones()
        {
            int removedCount =
                _drones.RemoveAll(
                    Drone.isDisabled
                );

            if (removedCount > 0)
            {
                UpdateGrid();
            }
        }

        private void Form1_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            UI_Timer.Stop();

            if (_canvas != null)
            {
                _canvas.Close();
                _canvas = null;
            }
        }

        private void UI_SortGroupBox_Enter(object sender, EventArgs e)
        {

        }
    }
}