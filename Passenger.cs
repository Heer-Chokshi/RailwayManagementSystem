namespace WinFormsApp1
{
    public class Passenger
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public string TicketNo { get; set; } = "";

        public string Status { get; set; } = "";

        public int SeatNo { get; set; }
        public int SeatId { get; set; }  // DB SeatID from Seats table

        // Needed to re-assign seat when upgrading from waiting list
        public string FromStop { get; set; } = "";
        public string ToStop { get; set; } = "";

        public override string ToString()
        {
            if (Status == "Confirmed")
                return $"Seat {SeatNo} - {Name}, Age {Age} ({TicketNo}) [{FromStop} → {ToStop}]";
            else
                return $"Waiting - {Name}, Age {Age} ({TicketNo}) [{FromStop} → {ToStop}]";
        }
    }
}