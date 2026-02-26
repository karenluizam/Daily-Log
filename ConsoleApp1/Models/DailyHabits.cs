using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace DailyHabitsName.Models
{
    public class DailyHabits
    {
        public List<string> HabitsList = new List<string>();

        public void AddHabits()
        {
            Console.Clear();
            Console.WriteLine("What are your Daily Habits?\n");
            Console.WriteLine("Click 'ENTER' after every Habit.\n");
            Console.WriteLine("Type '0' when the list is finished\n");

            string listItem = string.Empty;
            while(listItem != "0"){
                listItem = Console.ReadLine();
                if (listItem != "0") HabitsList.Add(listItem);
            }
        }

        public void ListHabits()
        {
            foreach(string habit in HabitsList)
            {
                Console.WriteLine(habit);
            }
        }
    }
    
}
