using System;

namespace OOPAssignment06
{
    #region PART 01: THEORETICAL QUESTIONS ANSWERS

    /*
     * Q1: Abstraction vs Encapsulation & Real-World Example
     * - Abstraction: Hiding implementation details and showing only high-level essential interface/features to the user.
     * - Encapsulation: Grouping fields and operations inside a class while hiding internally sensitive state via access modifiers (private/protected).
     * - Real-World Example (ATM Machine):
     *   • Abstraction: The touch screen and buttons ("Withdraw Cash", "Check Balance"). You interact with what it does without knowing internal routing.
     *   • Encapsulation: The safe vault holding money inside the physical frame, accessed via private security mechanisms to prevent direct tampering.
     * 
     * Q2: Abstract Class vs Interface (4 Differences & Selection Criteria)
     * - Differences:
     *   1. Multiple Inheritance: A class can implement multiple interfaces, but inherit from only one abstract class.
     *   2. State/Fields: Abstract classes support instance fields; interfaces cannot maintain instance state fields.
     *   3. Constructors: Abstract classes can have constructors; interfaces cannot.
     *   4. Access Modifiers: Abstract class members can use private, protected, or internal; interface members are public by default.
     * - Selection: Use abstract classes for tight IS-A relationships with shared code or state. Use interfaces for defining generic capabilities (CAN-DO) across unrelated class hierarchies.
     * 
     * Q3: Appliance Code Analysis
     * a) No. `Appliance` is declared as `abstract`, preventing direct instantiation.
     * b) Method analysis:
     *    • PowerConsumption(): Abstract. Forces every child appliance to supply its own wattage calculation.
     *    • Status(): Virtual. Provides a sensible default ("Standby") that derived classes may optionally override.
     *    • Label(): Concrete. Implements shared logic for all appliances using polymorphically resolved PowerConsumption().
     * c) Returns "Standby". `Toaster` inherits the default virtual implementation because it did not override `Status()`.
     * 
     * Q4: Partial Classes, Partial Methods, and Extension Methods Analysis
     * a) Partial Class: Splitting a class across multiple files. Used to separate large modules (e.g., UI, logic, or auto-generated code).
     * b) Partial Method: Signature declared in one partial class, implemented optionally in another. If `OnCalculated` implementation is deleted, the compiler removes all calls with zero runtime cost.
     * c) Extension Method: Static method extending existing types without inheritance/modification. Rules: 1. Static class, 2. Static method, 3. First parameter preceded by `this`.
     * d) Console Output:
     *    Log: result = 20
     *    $20.00
     */
    #endregion
    #region SUPPORTING CLASSES

    public class Projector
    {
        public void Start() => Console.WriteLine("Projector started.");
        public void Stop() => Console.WriteLine("Projector stopped.");
    }

    #endregion
    #region CUSTOM INTERFACES

    public interface IPrintable
    {
        void Print();
    }

    public interface IBookable
    {
        bool IsBooked { get; }
        bool Book();
        bool Cancel();
    }

    #endregion
    #region PART 02 - QUESTION 1: ABSTRACT BASE TICKET CLASS

    // Abstract class prevents instantiation of plain Ticket instances directly
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int totalTickets = 0;

        private string movieName = "Unknown";
        private decimal price = 1m;

        public int TicketId { get; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    movieName = value;
                }
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                {
                    price = value;
                }
            }
        }

        // Concrete Property
        public decimal TaxRate { get; } = 0.14m;

        // Abstract Method: Every ticket category MUST provide its own final price calculation
        public abstract decimal GetFinalPrice();

        // Concrete Implementation of IBookable
        public bool IsBooked { get; private set; }

        protected Ticket(string movieName, decimal price)
        {
            TicketId = ++totalTickets;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }

        protected Ticket(Ticket other)
        {
            TicketId = ++totalTickets;
            MovieName = other.MovieName;
            Price = other.Price;
            IsBooked = false;
        }

        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        // Virtual Method: Can be overriden by child classes
        public virtual void Print()
        {
            string bookedStr = IsBooked ? "Yes" : "No";
            Console.Write($"[Ticket #{TicketId}] {MovieName} | Price: {Price:F0} | Final: {GetFinalPrice():F2} | Booked: {bookedStr}");
        }

        public abstract object Clone();
    }

    #endregion
    #region PART 02 - QUESTION 1 (CONT.): CHILD TICKET CLASSES

    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public StandardTicket(StandardTicket other) : base(other)
        {
            SeatNumber = other.SeatNumber;
        }

        public override decimal GetFinalPrice()
        {
            return Price + (Price * TaxRate);
        }

        public override void Print()
        {
            string bookedStr = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price:F0} | Final: {GetFinalPrice():F2} | Booked: {bookedStr}");
        }

        public override object Clone() => new StandardTicket(this);
    }

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public VIPTicket(VIPTicket other) : base(other)
        {
            LoungeAccess = other.LoungeAccess;
            ServiceFee = other.ServiceFee;
        }

        public override decimal GetFinalPrice()
        {
            return (Price + ServiceFee) + ((Price + ServiceFee) * TaxRate);
        }

        public override void Print()
        {
            string loungeStr = LoungeAccess ? "Yes" : "No";
            string bookedStr = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {loungeStr} | Fee: {ServiceFee:F0} | Price: {Price:F0} | Final: {GetFinalPrice():F2} | Booked: {bookedStr}");
        }

        public override object Clone() => new VIPTicket(this);
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        public decimal Surcharge3D => Is3D ? 30m : 0m;

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, price)
        {
            Is3D = is3D;
        }

        public IMAXTicket(IMAXTicket other) : base(other)
        {
            Is3D = other.Is3D;
        }

        public override decimal GetFinalPrice()
        {
            decimal basePlus3D = Price + Surcharge3D;
            return basePlus3D + (basePlus3D * TaxRate);
        }

        public override void Print()
        {
            string is3DStr = Is3D ? "Yes" : "No";
            string bookedStr = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {is3DStr} | Price: {Price:F0} | Final: {GetFinalPrice():F2} | Booked: {bookedStr}");
        }

        public override object Clone() => new IMAXTicket(this);
    }

    #endregion
    #region PART 02 - QUESTION 2: PARTIAL CLASS (FILE 1 - Cinema.Core.cs)

    public partial class Cinema
    {
        public string CinemaName { get; set; }
        private readonly Projector projector;
        private readonly Ticket[] tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            projector = new Projector();
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public void OpenCinema()
        {
            Console.WriteLine("=== Cinema Opened ===");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n=== Cinema Closed ===");
            projector.Stop();
        }
    }

    #endregion
    #region PART 02 - QUESTION 2: PARTIAL CLASS (FILE 2 - Cinema.Reporting.cs)

    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    tickets[i].Print();
                }
            }
        }

        public Ticket[] GetTickets() => tickets;
    }

    #endregion
    #region PART 02 - QUESTION 3: EXTENSION METHODS

    public static class TicketExtensions
    {
        // Extension Method 1: Generate Receipt String
        public static string GetReceipt(this Ticket ticket)
        {
            string type = ticket switch
            {
                StandardTicket => "Standard",
                VIPTicket => "VIP",
                IMAXTicket => "IMAX",
                _ => "General"
            };

            string status = ticket.IsBooked ? "Booked" : "Not Booked";

            return "========== RECEIPT ==========\n" +
                  $"  Movie    : {ticket.MovieName}\n" +
                  $"  Type     : {type}\n" +
                  $"  Price    : {ticket.Price:F0}\n" +
                  $"  Final    : {ticket.GetFinalPrice():F2}\n" +
                  $"  Status   : {status}\n" +
                   "=============================";
        }

        // Extension Method 2: Calculate Total Revenue from Ticket Array
        public static decimal GetTotalRevenue(this Ticket[] tickets)
        {
            decimal totalRevenue = 0m;
            foreach (var ticket in tickets)
            {
                if (ticket != null && ticket.IsBooked)
                {
                    totalRevenue += ticket.GetFinalPrice();
                }
            }
            return totalRevenue;
        }
    }

    #endregion

    #region PROGRAM ENTRY POINT

    class Program
    {
        static void Main(string[] args)
        {
            #region PART 02: PRACTICAL EXECUTION

            // a. Compiler restriction demonstration
            // Ticket t = new Ticket("Test", 100); // ERROR: CS0144 Cannot create an instance of the abstract type or interface 'Ticket'

            // Open Cinema
            Cinema cinema = new Cinema("Grand Cinema");
            cinema.OpenCinema();
            Console.WriteLine();

            // b. Create one of each ticket type and book them
            StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 130m, true);

            t1.Book();
            t2.Book();
            t3.Book();

            // c. Add to Cinema & Print using reporting partial file
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();
            Console.WriteLine();

            // d. Demonstrate Polymorphism with abstract GetFinalPrice()
            Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
            Ticket[] ticketList = new Ticket[] { t1, t2, t3 };
            foreach (var ticket in ticketList)
            {
                Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.GetFinalPrice():F2}");
            }
            Console.WriteLine();

            // e. Extension Method: Call GetReceipt naturally on object
            Console.WriteLine("--- Extension Method: Receipt ---");
            Console.WriteLine(t2.GetReceipt());
            Console.WriteLine();

            // f. Extension Method: Call GetTotalRevenue on ticket array
            Console.WriteLine("--- Extension Method: Total Revenue ---");
            decimal totalRevenue = cinema.GetTickets().GetTotalRevenue();
            Console.WriteLine($"Total Revenue: {totalRevenue:F2}");

            // g. Close Cinema
            cinema.CloseCinema();

            #endregion
        }
    }

    #endregion
}