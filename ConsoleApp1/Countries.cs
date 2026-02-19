using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
namespace AirlineSystem
{
    public abstract class Country //Abstract base class for all countries

    {
        //Properties to store country details
        public string Name { get; set; }
        public List<string> Airlines { get; set; }
        public List<string> FlightTimes { get; set; }
        public List<(string ClassName, int Price)> Prices { get; set; }

        //Constructor initializes lists and sets country name
        public Country(string name)
        {
            Name = name;
            Airlines = new List<string>();
            FlightTimes = new List<string>();
            Prices = new List<(string, int)>();
        }

        //Virtual method to show country details
        public virtual void ShowDetails()
        {
            //Print destination name
            Console.WriteLine($"Destination: {Name}");
            Console.WriteLine("\nAvailable Airlines:");

            //Loop through airlines and display them
            foreach (var airline in Airlines)
                Console.WriteLine("- " + airline);

            Console.WriteLine("\nFlight Times:");
            foreach (var time in FlightTimes)
                Console.WriteLine("- " + time);

            Console.WriteLine("\nTicket Prices:");
            foreach (var p in Prices)
                Console.WriteLine($"{p.ClassName}: {p.Price}$");
        }

        // Method to handle booking process
        public void Book(string user_name, string passport, Country selectedCountry)
        {
            //Ask user if they want to book
            Console.WriteLine("\nDo you want to book? (y/n)");
            string answer = Console.ReadLine().ToLower();

            if (answer == "y")
            {
                //Display airline options
                Console.WriteLine("\nChoose an Airlines by number:");
                for (int i = 0; i < Airlines.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Airlines[i]}");
                }

                //Validate airline choice
                int airLine_Choice;
                while (!int.TryParse(Console.ReadLine(), out airLine_Choice) || airLine_Choice < 1 || airLine_Choice > Airlines.Count)
                {
                    Console.WriteLine("Invalid choice. Pick a valid AirLine number:");
                }


                Console.WriteLine("\nChoose a flight time by number:");
                for (int i = 0; i < FlightTimes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {FlightTimes[i]}");
                }
                int flghtTime_Choice;
                while (!int.TryParse(Console.ReadLine(), out flghtTime_Choice) || flghtTime_Choice < 1 || flghtTime_Choice > FlightTimes.Count)
                {
                    Console.WriteLine("Invalid choice. Pick a valid time number:");
                }


                Console.WriteLine("\nChoose ticket class by number:");
                for (int i = 0; i < Prices.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Prices[i].ClassName} - ${Prices[i].Price}");
                }
                int prise_Choice;
                while (!int.TryParse(Console.ReadLine(), out prise_Choice) || prise_Choice < 1 || prise_Choice > Prices.Count)
                {
                    Console.WriteLine("Invalid choice. Pick a valid class number:");
                }

                //Retrieve selected options
                var time = FlightTimes[flghtTime_Choice - 1];// Adjusting user input (1-based) to match list indexing (0-based)
                var ticket = Prices[prise_Choice - 1];
                var Airline = Airlines[airLine_Choice - 1];

                // Print booking confirmation and ticket details
                Console.WriteLine("\nBooking completed successfully!");
                Console.WriteLine("\n====== Ticket ======");

                Console.WriteLine($"Passenger: {user_name}");
                Console.WriteLine($"Passport: {passport}");
                Console.WriteLine($"Destination: {selectedCountry.Name}");
                Console.WriteLine($"Flight Time: {time}");
                Console.WriteLine($"Class: {ticket.ClassName}");
                Console.WriteLine($"Price: ${ticket.Price}");
                Console.WriteLine($"Flight Airlin: {Airline}");

                Console.WriteLine("====================");
            }
            else
            {
                Console.WriteLine("Booking cancel.");
            }
           

        }
    }
}