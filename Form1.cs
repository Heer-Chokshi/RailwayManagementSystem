using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Speech.Synthesis;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer speaker = new SpeechSynthesizer();
        System.Windows.Forms.Timer arrivalTimer = new System.Windows.Forms.Timer();

        string connectionString =
            @"Data Source=(localdb)\ProjectModels;
              Initial Catalog=RailwayDB;
              Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            arrivalTimer.Interval = 1000;
            arrivalTimer.Tick += arrivalTimer_Tick;
            arrivalTimer.Start();

            speaker.Rate = 0;
            speaker.Volume = 100;
        }

        // -----------------------------
        // LOAD TRAINS from DB
        // -----------------------------
        private void Form1_Load(object? sender, EventArgs e)
        {
            RailwayManager.Trains.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 1. Load trains
                string trainQuery = "SELECT * FROM Trains";
                SqlCommand trainCmd = new SqlCommand(trainQuery, con);
                SqlDataReader trainReader = trainCmd.ExecuteReader();

                while (trainReader.Read())
                {
                    Train t = new Train
                    {
                        TrainId = Convert.ToInt32(trainReader["TrainID"]),
                        TrainName = trainReader["TrainName"]?.ToString() ?? "",
                        TrainNumber = trainReader["TrainID"].ToString() ?? "",   // no TrainNumber col, use ID
                        Source = trainReader["Source"]?.ToString() ?? "",
                        Destination = trainReader["Destination"]?.ToString() ?? "",
                        DepartureTime = Convert.ToDateTime(trainReader["DepartureTime"]),
                        ArrivalTime = Convert.ToDateTime(trainReader["ArrivalTime"]),
                        TotalSeats = Convert.ToInt32(trainReader["SeatsAvailable"]),
                        PlatformNo = Convert.ToInt32(trainReader["PlatformNo"]),
                        AnnouncementDone = false
                    };

                    RailwayManager.Trains.Add(t);
                }
                trainReader.Close();

                // 2. Load stops for each train from TrainStops table
                foreach (var train in RailwayManager.Trains)
                {
                    string stopQuery = @"SELECT StopName FROM TrainStops
                                         WHERE TrainID = @tid
                                         ORDER BY StopOrder";
                    SqlCommand stopCmd = new SqlCommand(stopQuery, con);
                    stopCmd.Parameters.AddWithValue("@tid", train.TrainId);
                    SqlDataReader stopReader = stopCmd.ExecuteReader();

                    while (stopReader.Read())
                    {
                        train.Stops.Add(stopReader["StopName"].ToString() ?? "");
                    }
                    stopReader.Close();

                    // 3. Load seats for each train from Seats table
                    string seatQuery = @"SELECT SeatID, SeatNumber FROM Seats
                                          WHERE TrainID = @tid
                                          ORDER BY SeatNumber";
                    SqlCommand seatCmd = new SqlCommand(seatQuery, con);
                    seatCmd.Parameters.AddWithValue("@tid", train.TrainId);
                    SqlDataReader seatReader = seatCmd.ExecuteReader();

                    while (seatReader.Read())
                    {
                        train.SeatSegments.Add(new SeatSegment
                        {
                            SeatNumber = Convert.ToInt32(seatReader["SeatNumber"]),
                            SeatId = Convert.ToInt32(seatReader["SeatID"])
                        });
                    }
                    seatReader.Close();
                }
            }

            cmbTrain.DataSource = RailwayManager.Trains;
            cmbTrain.DisplayMember = "TrainName";

            RefreshPassengerLists();
        }

        // -----------------------------
        // ANNOUNCEMENT TIMER (every 1 sec → exact 5 min trigger)
        // -----------------------------
        private void arrivalTimer_Tick(object? sender, EventArgs e)
        {
            foreach (var train in RailwayManager.Trains)
            {
                DateTime announceTime = train.ArrivalTime.AddMinutes(-5);

                if (!train.AnnouncementDone &&
                    DateTime.Now >= announceTime &&
                    DateTime.Now < train.ArrivalTime)
                {
                    DialogResult result = MessageBox.Show(
                        $"Train {train.TrainName} arriving at {train.ArrivalTime:hh:mm tt}. Announce?",
                        "Train Arrival",
                        MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        speaker.SpeakAsync(
                            $"Train {train.TrainName} will arrive in 5 minutes on platform number {train.PlatformNo}."
                        );
                    }

                    train.AnnouncementDone = true;
                }
            }
        }

        // -----------------------------
        // TRAIN SELECTED → LOAD STOPS
        // -----------------------------
        private void cmbTrain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTrain.SelectedItem == null) return;

            Train t = (Train)cmbTrain.SelectedItem;

            cmbFromStop.DataSource = null;
            cmbFromStop.DataSource = t.Stops.ToList();

            cmbToStop.DataSource = null;
            cmbToStop.DataSource = t.Stops.ToList();

            RefreshPassengerLists();
        }

        // -----------------------------
        // BOOK TICKET
        // -----------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbTrain.SelectedItem == null)
            {
                MessageBox.Show("Select a train.");
                return;
            }

            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Enter passenger name.");
                return;
            }

            if (!int.TryParse(textBox2.Text, out int age))
            {
                MessageBox.Show("Enter valid age.");
                return;
            }

            if (cmbFromStop.SelectedItem == null || cmbToStop.SelectedItem == null)
            {
                MessageBox.Show("Select from and to stops.");
                return;
            }

            Train selectedTrain = (Train)cmbTrain.SelectedItem;
            string from = cmbFromStop.SelectedItem.ToString()!;
            string to = cmbToStop.SelectedItem.ToString()!;

            Passenger p;
            try
            {
                p = RailwayManager.BookTicket(selectedTrain, textBox1.Text.Trim(), age, from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            // SAVE TO DB — Bookings table
            if (p.Status == "Confirmed")
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Get StopIDs from TrainStops
                    int boardingStopId = GetStopId(con, selectedTrain.TrainId, from);
                    int destinationStopId = GetStopId(con, selectedTrain.TrainId, to);

                    string query = @"INSERT INTO Bookings
                                     (TrainID, PassengerName, SeatID, BoardingStopID, DestinationStopID, JourneyDate)
                                     VALUES
                                     (@trainId, @name, @seatId, @boardingStop, @destStop, @date)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@trainId", selectedTrain.TrainId);
                    cmd.Parameters.AddWithValue("@name", p.Name);
                    cmd.Parameters.AddWithValue("@seatId", p.SeatId);
                    cmd.Parameters.AddWithValue("@boardingStop", boardingStopId);
                    cmd.Parameters.AddWithValue("@destStop", destinationStopId);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.Date);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            RefreshPassengerLists();

            TicketForm tf = new TicketForm();
            tf.LoadTicketData(
                p.TicketNo,
                selectedTrain.TrainName,
                selectedTrain.TrainId.ToString(),
                p.Name,
                p.Status,
                p.SeatNo.ToString()
            );
            tf.Show();

            MessageBox.Show(p.Status == "Confirmed"
                ? "Ticket Booked Successfully!"
                : "No seats available. Added to Waiting List.");
        }

        // Helper: get StopID from TrainStops by train + stop name
        private int GetStopId(SqlConnection con, int trainId, string stopName)
        {
            bool wasOpen = con.State == System.Data.ConnectionState.Open;
            if (!wasOpen) con.Open();

            string q = "SELECT StopID FROM TrainStops WHERE TrainID = @tid AND StopName = @name";
            SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@tid", trainId);
            cmd.Parameters.AddWithValue("@name", stopName);
            object result = cmd.ExecuteScalar();

            if (!wasOpen) con.Close();

            return result != null ? Convert.ToInt32(result) : 0;
        }

        // -----------------------------
        // REFRESH LISTS
        // -----------------------------
        private void RefreshPassengerLists()
        {
            if (cmbTrain.SelectedItem == null) return;

            Train t = (Train)cmbTrain.SelectedItem;

            lstConfirm.DataSource = null;
            lstConfirm.DataSource = t.ConfirmedList;

            lstwaiting.DataSource = null;
            lstwaiting.DataSource = t.WaitingList.ToList();
        }

        // -----------------------------
        // CANCEL
        // -----------------------------
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cmbTrain.SelectedItem == null) return;

            if (lstConfirm.SelectedItem == null)
            {
                MessageBox.Show("Select a confirmed passenger.");
                return;
            }

            Train t = (Train)cmbTrain.SelectedItem;
            Passenger p = (Passenger)lstConfirm.SelectedItem;

            RailwayManager.CancelTicket(t, p.TicketNo);

            // Remove from DB
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Bookings WHERE PassengerName = @name AND TrainID = @tid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@tid", t.TrainId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            RefreshPassengerLists();
            MessageBox.Show("Ticket cancelled successfully.");
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void btnViewTrains_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }
    }
}