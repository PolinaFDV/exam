using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Leaderboard
    {
        List<PlayerScore> playerScores = new List<PlayerScore>();

        public Leaderboard() { }
        public void AddScore(string playerName, int score)
        {
            for (int i = 0;  i < playerScores.Count; i++)
            {
                if (playerScores[i].PlayerName == playerName)
                {
                    playerScores[i].Score = score;
                    playerScores.Sort();
                    playerScores.Reverse();
                    return;
                }
            }
            playerScores.Add(new PlayerScore(playerName, score));
            //if (playerScores.Count > 0)
            //{
            //    playerScores.Sort();
            //    playerScores.Reverse();
            //}
        }

        public void GetTopPlayers(int count)
        {
            playerScores.Sort();
            playerScores.Reverse();
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1}). {playerScores[i].PlayerName} - {playerScores[i].Score}");
            }
        }

        public int GetPlayerRank(string playerName)
        {
            playerScores.Sort();
            playerScores.Reverse();
            for (int i = 0; i < playerScores.Count; i++)
            {
                if (playerScores[i].PlayerName == playerName)
                {
                    Console.WriteLine($"{playerName} на {i + 1} месте");
                    return (i + 1);
                }
            }
            return -1;
        }

        public double GetAverageScore()
        {
            Console.WriteLine($"Среднее значение равно{playerScores.Sum(x => x.Score) / (double)playerScores.Count}");
            return playerScores.Sum(x => x.Score) / (double)playerScores.Count;
        }
    }
}
