using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Achievement
    {
        private int id;
        private string name;
        private string description;
        private bool isUnlocked;

        public Achievement(int id, string name, string description)
        {
            this.id = id;
            this.name = name;
            this.description = description;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        public bool IsUnlocked
        {
            get { return isUnlocked; }
            set { isUnlocked = value; }
        }
    }
}
