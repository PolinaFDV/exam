using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExperienceSystem experienceSystem = new ExperienceSystem();
            experienceSystem.GetProgress();
            experienceSystem.AddExperience(150);
            experienceSystem.GetProgress();
            experienceSystem.AddExperience(1500);
            experienceSystem.GetProgress();

            AchievementSystem system = new AchievementSystem();
            system.AddAchievement(new Achievement (1, "Первые шаги", "Начните игру"));
            system.AddAchievement(new Achievement(2, "Коллекционер", "Соберите 10 предметов"));

            Console.WriteLine();
            system.UnlockAchievement(1);
            Console.WriteLine(system.GetProgress());

            Leaderboard leaderboard = new Leaderboard();
            leaderboard.AddScore("Иван", 1500);
            leaderboard.AddScore("Мария", 2000);
            leaderboard.AddScore("Петр", 1200);

            leaderboard.GetTopPlayers(3);
            // Должен вернуть: Мария (2000), Иван (1500), Петр (1200)

            Console.WriteLine(leaderboard.GetPlayerRank("Мария")); // 1
            Console.WriteLine(leaderboard.GetAverageScore()); // 1566.67

        }
    }
}
