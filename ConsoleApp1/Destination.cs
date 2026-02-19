using System;
namespace AirlineSystem
{
    
    public class Jordan : Country
    {
        // Call base constructor with country name
        public Jordan() : base("Jordan")
        {
            Airlines.AddRange(new[] { "Royal Jordanian", "FlyJordan" });
            FlightTimes.AddRange(new[] { "08:00 AM", "02:30 PM", "10:00 PM" });
            Prices.Add(("Economy", 220));
            Prices.Add(("Business", 420));
        }
    }

    public class UAE: Country
    {
        public UAE() : base("UAE")
        {

            Airlines.AddRange(new[] { "Emirates", "Etihad Airways" });
            FlightTimes.AddRange(new[] { "06:00 AM", "01:00 PM", "09:30 PM" });
            Prices.Add(("Economy", 350));
            Prices.Add(("Business", 700));
        }
    }

    public class Bahrain : Country
    {
        public Bahrain() : base("Bahrain")
        {

            Airlines.AddRange(new[] { "Gulf Air" });
            FlightTimes.AddRange(new[] { "07:00 AM", "03:00 PM" });
            Prices.Add(("Economy", 240));
            Prices.Add(("Business", 480));
        }
    }

    public class Iraq : Country
    {
        public Iraq() : base("Iraq")
        {

            Airlines.AddRange(new[] { "Iraqi Airways", "Fly Baghdad" });
            FlightTimes.AddRange(new[] { "05:30 AM", "12:45 PM", "08:20 PM" });
            Prices.Add(("Economy", 200));
            Prices.Add(("Business", 380));
        }
    }

    public class Kuwait : Country
    {
        public Kuwait() : base("Kuwait")
        {
            Name = "Kuwait";
            Airlines.AddRange(new[] { "Kuwait Airways" });
            FlightTimes.AddRange(new[] { "09:00 AM", "04:00 PM" });
            Prices.Add(("Economy", 260));
            Prices.Add(("Business", 520));
        }
    }

    public class Lebanon : Country
    {
        public Lebanon() : base("Lebanon")
        {

            Airlines.AddRange(new[] { "Middle East Airlines" });
            FlightTimes.AddRange(new[] { "06:30 AM", "01:30 PM", "11:00 PM" });
            Prices.Add(("Economy", 180));
            Prices.Add(("Business", 360));
        }
    }

    public class SaudiArabia : Country
    {
        public SaudiArabia() : base("Saudi Arabia")
        {

            Airlines.AddRange(new[] { "Saudia", "Flynas" });
            FlightTimes.AddRange(new[] { "05:00 AM", "10:30 AM", "07:45 PM" });
            Prices.Add(("Economy", 210));
            Prices.Add(("Business", 430));
        }
    }

    public class Oman : Country
    {
        public Oman() : base("Oman")
        {

            Airlines.AddRange(new[] { "Oman Air" });
            FlightTimes.AddRange(new[] { "08:15 AM", "03:15 PM" });
            Prices.Add(("Economy", 280));
            Prices.Add(("Business", 560));
        }
    }

    public class Palestine : Country
    {
        public Palestine() : base("Palestine")
        {

            Airlines.AddRange(new[] { "Palestine Airlines (charter)" });
            FlightTimes.AddRange(new[] { "07:45 AM", "05:00 PM" });
            Prices.Add(("Economy", 190));
            Prices.Add(("Business", 380));
        }
    }

    public class Syria : Country
    {
        public Syria() : base("Syria")
        {

            Airlines.AddRange(new[] { "Syrian Air (limited)" });
            FlightTimes.AddRange(new[] { "09:30 AM", "08:00 PM" });
            Prices.Add(("Economy", 230));
            Prices.Add(("Business", 460));
        }
    }

    public class Qatar : Country
    {
        public Qatar() : base("Qatar")
        {

            Airlines.AddRange(new[] { "Qatar Airways" });
            FlightTimes.AddRange(new[] { "06:00 AM", "02:00 PM", "11:00 PM" });
            Prices.Add(("Economy", 340));
            Prices.Add(("Business", 680));
        }
    }

    public class Yemen : Country
    {
        public Yemen() : base("Yemen")
        {

            Airlines.AddRange(new[] { "Yemenia (limited)" });
            FlightTimes.AddRange(new[] { "08:00 AM", "09:00 PM" });
            Prices.Add(("Economy", 250));
            Prices.Add(("Business", 500));
        }
    }

    public class Comoros : Country
    {
        public Comoros() : base("Comoros")
        {

            Airlines.AddRange(new[] { "Comoros Airlines" });
            FlightTimes.AddRange(new[] { "06:45 AM", "04:00 PM" });
            Prices.Add(("Economy", 400));
            Prices.Add(("Business", 800));
        }
    }

    public class Djibouti : Country
    {
        public Djibouti() : base("Djibouti")
        {

            Airlines.AddRange(new[] { "Air Djibouti" });
            FlightTimes.AddRange(new[] { "07:00 AM", "05:30 PM" });
            Prices.Add(("Economy", 360));
            Prices.Add(("Business", 720));
        }
    }

    public class Sudan : Country
    {
        public Sudan() : base("Sudan")
        {

            Airlines.AddRange(new[] { "Sudan Airways" });
            FlightTimes.AddRange(new[] { "08:30 AM", "06:00 PM" });
            Prices.Add(("Economy", 220));
            Prices.Add(("Business", 440));
        }
    }

    public class Somalia : Country
    {
        public Somalia() : base("Somalia")
        {

            Airlines.AddRange(new[] { "Somalia Airlines" });
            FlightTimes.AddRange(new[] { "09:00 AM", "07:00 PM" });
            Prices.Add(("Economy", 300));
            Prices.Add(("Business", 600));
        }
    }

    public class Morocco : Country
    {
        public Morocco() : base("Morocco")
        {

            Airlines.AddRange(new[] { "Royal Air Maroc" });
            FlightTimes.AddRange(new[] { "06:30 AM", "01:00 PM", "10:00 PM" });
            Prices.Add(("Economy", 320));
            Prices.Add(("Business", 640));
        }
    }

    public class Mauritania : Country
    {
        public Mauritania() : base("Mauritania")
        {

            Airlines.AddRange(new[] { "Mauritania Airlines" });
            FlightTimes.AddRange(new[] { "08:00 AM", "04:30 PM" });
            Prices.Add(("Economy", 410));
            Prices.Add(("Business", 820));
        }
    }

    public class Tunisia : Country
    {
        public Tunisia() : base("Tunisia")
        {

            Airlines.AddRange(new[] { "Tunisair" });
            FlightTimes.AddRange(new[] { "07:15 AM", "02:45 PM" });
            Prices.Add(("Economy", 310));
            Prices.Add(("Business", 620));
        }
    }

    public class Libya : Country
    {
        public Libya() : base("Libya")
        {

            Airlines.AddRange(new[] { "Libyan Airlines" });
            FlightTimes.AddRange(new[] { "06:00 AM", "03:30 PM" });
            Prices.Add(("Economy", 290));
            Prices.Add(("Business", 580));
        }
    }

    public class Algeria : Country
    {
        public Algeria() : base("Algeria")
        {

            Airlines.AddRange(new[] { "Air Algerie" });
            FlightTimes.AddRange(new[] { "05:45 AM", "01:15 PM", "09:00 PM" });
            Prices.Add(("Economy", 330));
            Prices.Add(("Business", 660));
        }
    }

}

