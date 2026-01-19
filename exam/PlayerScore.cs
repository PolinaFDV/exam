using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class PlayerScore
    {
        private string playerName;
        private int score;

        public PlayerScore(string playerName, int score)
        {
            this.playerName = playerName;
            this.score = score;
        }

        public string PlayerName
        {
            get { return playerName; }
            set { playerName = value; }
        }
        public int Score
        {
            get { return score; }
            set { score = value; }
        }
    }
}
