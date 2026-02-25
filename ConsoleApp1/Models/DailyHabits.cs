using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DailyHabitsName.Models
{
    public class DailyHabits
    {
        public List<string> HabitsList = new List<string>();

        public void AddHabits(string listItem)
        {
            Console.Clear();
            Console.WriteLine("What are your Daily Habits?\n");
            Console.WriteLine("Click 'ENTER' after every Habit.\n");
            Console.WriteLine("Type '0' when the list is finished\n");

            while(listItem != "0"){
                listItem = Console.ReadLine();
                HabitsList.Add(listItem);
            }
        }
    }
    
}
