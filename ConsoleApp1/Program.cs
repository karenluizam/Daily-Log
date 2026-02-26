// See https://aka.ms/new-console-template for more information
using DailyLogName.Models;
using DailyHabitsName.Models;
using UserName.Models;
using DailyMoodsName.Models;



internal class Program
{
    private static void Main(string[] args)
    {
        User user = new();
        DailyHabits habits = new();

        user.Name = user.GetName();
        DateTime birthday = user.GetBirthday();
        Console.Clear();
        Console.WriteLine($"Nice to see you here, {user.Name}!"); //:d - data curta
        user.ShowBirthdayMessage();
        Console.ReadKey();

        Console.Clear();

        Console.WriteLine("Now, let's talk a little about your daily life.");
        Console.ReadKey();

        Console.Clear();

        habits.AddHabits();
        Console.Clear();
        Console.WriteLine("Great! Your Daily Habits are:");
        habits.ListHabits();
        
    }
}