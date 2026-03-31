using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class SeatSegment
    {
        public int SeatNumber { get; set; }
        public int SeatId { get; set; }  // matches Seats.SeatID in DB

        // Each booking stores the index range it occupies
        private List<(int FromIndex, int ToIndex, string PassengerName)> _bookings
            = new List<(int, int, string)>();

        // Check if seat is free for the given stop index range
        public bool IsAvailable(int fromIndex, int toIndex)
        {
            foreach (var b in _bookings)
            {
                // Overlap check: two ranges overlap if one starts before the other ends
                if (fromIndex < b.ToIndex && toIndex > b.FromIndex)
                    return false;
            }
            return true;
        }

        // Book this seat for a segment
        public void AddSegment(int fromIndex, int toIndex, string passengerName)
        {
            _bookings.Add((fromIndex, toIndex, passengerName));
        }

        // Release booking by passenger name
        public void RemoveSegment(string passengerName)
        {
            _bookings.RemoveAll(b => b.PassengerName == passengerName);
        }
    }
}