using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace DailyMoodsName.Models
{
    //https://thequoteshub.com/api/
    public class DailyMoods
    {
        public List<string> MoodsList = new List<string> {"Happy", "Neutral", "Calm", "Sad", "Angry", "Anxious"};
        

        public void RegisterFeelings(string mood)
        {
            Console.WriteLine("What is your overall mood today?");
            
            int iforeach = 1;
            foreach(string item in MoodsList)
            {
                Console.WriteLine($"{iforeach} - {item}");
                iforeach++;
            }
            mood = Console.ReadLine();

            if(mood == "")
            {
                
            }

        }
        
    }
}