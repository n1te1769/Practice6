using System;
using System.Collections.Generic;
using System.Text;

namespace Practice7
{
    public class Boss
    {
        public string Name { get; set; }

        public int Health { get; set; }

        public int CoinsReward { get; set; }

        public int MutagenReward { get; set; }

        public int SuperMutagenReward { get; set; }

        public Boss(string name, int health, int coinsReward, int mutagenReward, int superMutagenReward)
        {
            Name = name;
            Health = health;
            CoinsReward = coinsReward;
            MutagenReward = mutagenReward;
            SuperMutagenReward = superMutagenReward;
        }
    }
}
