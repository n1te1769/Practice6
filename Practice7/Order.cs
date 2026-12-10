using System;
using System.Collections.Generic;
using System.Text;

namespace Practice7
{
    public class Order
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public int RewardCoins { get; set; }

        public int RewardMutagen { get; set; }

        public int RewardSuperMutagen { get; set; }

        public Order(string name, string description,
            int coins, int mutagen, int superMutagen)
        {
            Name = name;
            Description = description;
            RewardCoins = coins;
            RewardMutagen = mutagen;
            RewardSuperMutagen = superMutagen;
        }
    }
}
