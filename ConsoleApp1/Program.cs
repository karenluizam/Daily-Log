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

        user.Name = user.GetName();
        DateTime birthday = user.GetBirthday();
        Console.Clear();
        Console.WriteLine($"Nice to see you here, {user.Name}!"); //:d - data curta
        if(user.Birthday == DateTime.Today)
            {
                Console.WriteLine($"Today is {user.Birthday:d}! It's your birthday! HAPPY BIRTHDAY!! :D");
            }
            else
            {
                Console.WriteLine("Today is not your birthday, but it's gonna be an amazing day anyways!");
            }
        Console.ReadKey();
        
    }
}