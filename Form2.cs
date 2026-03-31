using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load;
        }

        private void Form2_Load(object? sender, EventArgs e)
        {
            gridTrains.AutoGenerateColumns = true;

            if (RailwayManager.Trains is { } trains)
            {
                gridTrains.DataSource = trains;
            }

            // Hide list/collection columns that don't display well in a grid
            string[] hideColumns = { "ConfirmedList", "WaitingList", "Stops", "SeatSegments" };
            foreach (var col in hideColumns)
            {
                if (gridTrains.Columns[col] != null)
                    gridTrains.Columns[col]!.Visible = false;
            }
        }

        private void gridTrains_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
        }
    }
}