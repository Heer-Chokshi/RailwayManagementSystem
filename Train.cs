using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class Train
    {
        public int TrainId { get; set; }
        public string TrainName { get; set; } = "";

        // No TrainNumber column in DB — using TrainId instead
        public string TrainNumber { get; set; } = "";

        // Route stops loaded from TrainStops table
        public List<string> Stops = new List<string>();

        // Seat segments loaded from Seats table
        public List<SeatSegment> SeatSegments = new List<SeatSegment>();

        // Loaded from SeatsAvailable column in DB
        public int TotalSeats { get; set; } = 0;

        public List<Passenger> ConfirmedList = new List<Passenger>();
        public Queue<Passenger> WaitingList = new Queue<Passenger>();

        // DB Fields
        public string Source { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        public int PlatformNo { get; set; }
        public bool AnnouncementDone { get; set; } = false;

        public override string ToString()
        {
            return TrainName;
        }
    }
}