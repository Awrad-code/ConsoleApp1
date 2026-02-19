using System;
using System.Security.Cryptography.X509Certificates;

namespace AirlineSystem
{
    class Program
    {
        static void Main()
        { 
            
            Console.WriteLine("==== Welcome to Egyptian Airlines ====");
            
            //Read passenger name from console input
            Console.Write("Enter your name: ");
            string user_name = Console.ReadLine();
            
           //Read passenger passport number from console input
            Console.Write("Enter passport number: ");
            string passport = Console.ReadLine();
           

            Console.WriteLine("\nChoose your destination (1–21):");
            Console.WriteLine(@"
             1-Jordan       2-UAE         3-Bahrain      
             4-Iraq         5-Kuwait      6-Lebanon      
             7-Saudi        8-Oman        9-Palestine    
             10-Syria       11-Qatar      12-Yemen       
             13-Comoros     14-Djibouti   15-Sudan       
             16-Somalia     17-Morocco    18-Mauritania  
             19-Tunisia     20-Libya      21-Algeria
             ");

            // Prompt user to select destination by number
            Console.Write("Your choice: ");
            
           // input must be a number between 1 and 21 if not try again
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 21)
            {
                Console.Write("invalied number  , enter  numbers from 1to 21: ");
            }
            

           // Create a country object based on user’s choice
            Country selectedCountry = CountryFactory.Create(choice);
            

            Console.WriteLine("\n===== Country Details =====");

           // Display details of the selected country
            selectedCountry.ShowDetails();
            

           // Start booking process with passenger details
            selectedCountry.Book( user_name, passport, selectedCountry);
           

            Console.WriteLine("\nPress Enter to exit...");

            Console.ReadLine(); 
        }     
    }
}

