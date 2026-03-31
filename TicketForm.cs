using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class TicketForm : Form
    {
        public TicketForm()
        {
            InitializeComponent();
        }

        // ⭐ THIS is your main method to load ticket data into labels
        public void LoadTicketData(
            string ticketNo,
            string trainName,
            string trainNumber,
            string passengerName,
            string status,
            string seatNo)
        {
            lblTicketNo.Text = ticketNo;
            lblTrainName.Text = trainName;
            lblTrainNo.Text = trainNumber;
            lblPassenger.Text = passengerName;
            lblStatus.Text = status;
            lblSeatno.Text = seatNo;
        }

        // ⭐ EXTRA: matches your Form1.cs call:
        //     tf.SetTicketData(selectedTrain, p);
        //
        // This method prevents errors & automatically calls LoadTicketData().
        public void SetTicketData(Train train, Passenger p)
        {
            LoadTicketData(
                p.TicketNo,
                train.TrainName,
                train.TrainNumber,
                p.Name,
                p.Status,
                p.SeatNo.ToString()
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TicketForm_Load(object sender, EventArgs e)
        {
        }

        // Empty click handlers (safe to keep)
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
    }
}