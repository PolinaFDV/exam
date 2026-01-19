using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class AchievementSystem
    {
        List<Achievement> achievements = new List<Achievement>();

        public AchievementSystem() { }

        public void AddAchievement(Achievement achievement)
        {
            achievements.Add(achievement);
        }

        public bool UnlockAchievement(int achievementId)
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].Id == achievementId)
                {
                    achievements[i].IsUnlocked = true;
                    return true;
                }
            }
            return false;
        }

        public string GetAchievement(int achievementId)
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].Id == achievementId)
                {
                    return "Достижение получено";
                }
            }
            return null;
        }

        public int GetUnlockedCount()
        {
            int cnt = 0;
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].IsUnlocked)
                {
                    cnt++;
                }
            }
            Console.WriteLine($"{cnt} разблокированных достижений");
            return cnt;
        }

        public List<Achievement> GetAllUnlocked()
        {
            List<Achievement> achievements_list = new List<Achievement>();
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].IsUnlocked)
                {
                    achievements_list.Add(achievements[i]);
                }
            }
            return achievements_list;
        }

        public string GetProgress()
        {
            return $"Достижения: {GetUnlockedCount()}/{achievements.Count}";
        }
    }
}
