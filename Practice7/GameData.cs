using System;
using System.Collections.Generic;
using System.Text;

namespace Practice7
{
    public class GameData
    {
        public double Coins { get; set; } = 0;
        public int Mutagen { get; set; } = 0;
        public int SuperMutagen { get; set; } = 0;

        public int PizzaLevel { get; set; } = 0;
        public int TrainingLevel { get; set; } = 0;
        public int AutoLevel { get; set; } = 0;
        public int TechLevel { get; set; } = 0;
        public int EnergyLevel { get; set; } = 0;

        public int MutagenLevel { get; set; } = 0;
        public int SuperLevel { get; set; } = 0;


        public int BossIndex { get; set; } = 0;
        public double BossHealth { get; set; } = 100;
        public int BossesDefeated { get; set; } = 0;

        public List<bool> OrdersCompleted { get; set; } =
            new List<bool> { false, false, false, false, false };

        public int Clicks {  get; set; } = 0;
        public double TotalEarned { get; set; } = 0;
        public int UpgradesBought { get; set; } = 0;

        public DateTime LastSave { get; set; } = DateTime.Now;
    }
}
