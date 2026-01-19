using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class ExperienceSystem
    {
        private int currentExp = 0;
        private int currentLevel = 1;
        private int expToNextLevel = 100;

        public ExperienceSystem() { }
        public int CurrentExp
        {
            get { return currentExp; }
            set { currentExp = value; }
        }
        public int CurrentLevel
        {
            get { return currentLevel; }
            set { currentLevel = value; }
        }
        public int ExpToNextLevel
        {
            get { return expToNextLevel; }
            set { expToNextLevel = value; }
        }

        public void AddExperience(int exp)
        {
            if (exp >= 0)
            {
                currentExp += exp;
                while (currentExp >= expToNextLevel)
                {
                    currentLevel++;
                    currentExp -= expToNextLevel;
                    expToNextLevel = 100 * currentLevel * currentLevel;
                }
            }
            else
            {
                Console.WriteLine("Опыт не может быть отрицательным");
            }

        }

        public void GetProgress()
        {
            Console.WriteLine($"Уровень: {currentLevel} {currentExp}/{ExpToNextLevel} XP");
        }
    }
}
