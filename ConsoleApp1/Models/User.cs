using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace UserName.Models
{
    public class User
    {
        
        public DateTime Birthday;

        public string Name;

        public string GetName()
        {
            Console.Clear();
            Console.WriteLine("------YOUR DAILY LOG------");
            Console.WriteLine("What is your name?");
            Name = Console.ReadLine();
            return Name;                
        }

        public DateTime GetBirthday()
        {
            while(true)
            {    
                Console.Clear();
                Console.WriteLine("------YOUR DAILY LOG------");                           
                Console.WriteLine("What is your birthday?\n (e.g., 31/12/2000)\n");
                string userBirthday = Console.ReadLine();

                if(DateTime.TryParse(userBirthday, out DateTime resultDate))
                {                    
                    Birthday = resultDate;
                    return resultDate;                    
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid date and time format.\n");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                }
            }
        }

        public void ShowBirthdayMessage()
        {
            DateTime today = DateTime.Today;
            if(Birthday.Day == today.Day && Birthday.Month == today.Month)
            {
                Console.WriteLine($"Today is {today:d}! It's your birthday! HAPPY BIRTHDAY!! :D");
            }
            else
            {
                Console.WriteLine("Today is not your birthday, but it's gonna be an amazing day anyways!");
            }
        }
    }
}