using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1;

public static class RailwayManager
{
    public static List<Train> Trains = new List<Train>();

    private static int ticketCounter = 1001;

    public static string GenerateTicketNumber()
    {
        return "T" + ticketCounter++;
    }

    // -----------------------------------------
    // INITIALIZE TRAIN — add stops + seat segments
    // -----------------------------------------
    public static void InitializeTrain(Train train)
    {
        if (train.Stops.Count == 0)
        {
            train.Stops.Add("Stop A");
            train.Stops.Add("Stop B");
            train.Stops.Add("Stop C");
            train.Stops.Add("Stop D");
            train.Stops.Add("Stop E");
        }

        if (train.SeatSegments.Count == 0)
        {
            for (int i = 1; i <= train.TotalSeats; i++)
            {
                train.SeatSegments.Add(new SeatSegment { SeatNumber = i });
            }
        }
    }

    // -----------------------------------------
    // BOOK TICKET (SEGMENT-BASED)
    // -----------------------------------------
    public static Passenger BookTicket(Train train, string name, int age, string fromStop, string toStop)
    {
        InitializeTrain(train);

        int fromIndex = train.Stops.IndexOf(fromStop);
        int toIndex = train.Stops.IndexOf(toStop);

        if (fromIndex == -1 || toIndex == -1 || toIndex <= fromIndex)
            throw new Exception("Invalid stop selection. Please select different From and To stops.");

        Passenger p = new Passenger
        {
            Name = name,
            Age = age,
            TicketNo = GenerateTicketNumber(),
            Status = "Waiting",
            SeatNo = 0,
            FromStop = fromStop,
            ToStop = toStop
        };

        foreach (var seat in train.SeatSegments)
        {
            if (seat.IsAvailable(fromIndex, toIndex))
            {
                seat.AddSegment(fromIndex, toIndex, p.Name);
                p.Status = "Confirmed";
                p.SeatNo = seat.SeatNumber;
                p.SeatId = seat.SeatId;
                train.ConfirmedList.Add(p);
                return p;
            }
        }

        // No seat found → waiting list
        train.WaitingList.Enqueue(p);
        return p;
    }

    // -----------------------------------------
    // CANCEL TICKET + UPGRADE WAITING PASSENGER
    // -----------------------------------------
    public static bool CancelTicket(Train train, string ticketNumber)
    {
        var p = train.ConfirmedList.FirstOrDefault(x => x.TicketNo == ticketNumber);
        if (p == null) return false;

        train.ConfirmedList.Remove(p);

        var seat = train.SeatSegments.FirstOrDefault(s => s.SeatNumber == p.SeatNo);
        if (seat != null)
            seat.RemoveSegment(p.Name);

        // Try to upgrade first waiting passenger whose stops are now available
        if (train.WaitingList.Count > 0)
        {
            // Peek at all waiting passengers and find one that can be seated
            var tempQueue = new Queue<Passenger>(train.WaitingList);
            train.WaitingList.Clear();

            bool upgraded = false;

            foreach (var waiting in tempQueue)
            {
                if (!upgraded)
                {
                    int fromIndex = train.Stops.IndexOf(waiting.FromStop);
                    int toIndex = train.Stops.IndexOf(waiting.ToStop);

                    bool seated = false;
                    foreach (var s in train.SeatSegments)
                    {
                        if (s.IsAvailable(fromIndex, toIndex))
                        {
                            s.AddSegment(fromIndex, toIndex, waiting.Name);
                            waiting.Status = "Confirmed";
                            waiting.SeatNo = s.SeatNumber;
                            waiting.SeatId = s.SeatId;
                            train.ConfirmedList.Add(waiting);
                            seated = true;
                            upgraded = true;
                            break;
                        }
                    }

                    if (!seated)
                        train.WaitingList.Enqueue(waiting); // still waiting
                }
                else
                {
                    train.WaitingList.Enqueue(waiting); // re-queue the rest
                }
            }
        }

        return true;
    }
}