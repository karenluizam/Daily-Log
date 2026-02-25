using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DailyLogName.Models
{
    public class DailyLog
    {              

        public void MoodBoard()
        {
            Console.WriteLine("What was your overal mood today?");
            Console.WriteLine("1 - Happy");
            Console.WriteLine("2 - Neutral");
            Console.WriteLine("3 - Calm");
            Console.WriteLine("4 - Sad");
            Console.WriteLine("5 - Angry");
            Console.WriteLine("6 - Anxious");
        }

        public List<string> Tasks { get; set; }

        public DailyLog()        
        {
            Tasks = new List<string>();
        }

        public void CompletedTasks()
        {
            Console.WriteLine("TAKS LIST:");
            foreach(string task in Tasks)
            {
                Console.WriteLine(task);
            }
            Console.WriteLine();
            Console.WriteLine("How many tasks did you complete today?");            
            int taskQtt = int.Parse(Console.ReadLine());            
        }
    }
}
