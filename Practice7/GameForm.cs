using System.Text.Json;

namespace Practice7
{
    public partial class GameForm : Form
    {
        GameData game = new();

        string savePath = "game.json";

        Boss[] bosses =
    {
             new Boss("Бибоп", 100, 100, 0, 0),

             new Boss("Рокстеди", 250, 200, 2, 0),

             new Boss("Бакстер Стокман", 500, 350, 5, 0),

             new Boss("Крэнг", 1000, 500, 10, 0),

             new Boss("Шреддер", 2500, 1000, 20, 1)
            };

        Order[] orders =
{
            new Order("Запас пиццы", "Заработать 500 монет", 100, 0, 0),
            new Order("Тренировка", "Совершить 100 кликов", 0, 2, 0),
            new Order("Защита города", "Победить двух боссов", 0, 5, 0),
            new Order("Технологический прорыв", "Купить три улучшения", 300, 0, 0),
            new Order("Секретный заказ", "Победить Шреддера", 0, 0, 1),
        };

        public GameForm()
        {
            InitializeComponent();

            TurtlePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            BossPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            MutagenPictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            GameTimer.Interval = 1000;
            GameTimer.Start();

            LoadGame();
            UpdateInterface();
        }

        private void UpdateInterface()
        {
            CoinsLabel.Text = "Монеты: " + Math.Floor(game.Coins);

            MutagenLabel.Text = "Мутаген: " + game.Mutagen;

            SuperMutagenLabel.Text = "Супермутаген: " + game.SuperMutagen;

            ClickPowerLabel.Text = "Сила клика: " + GetClickPower();

            IncomeLabel.Text = "Доход в секунду: " + (GetIncome() * GetMultiplier()).ToString("F1");

            ClicksLabel.Text = "Клики: " + game.Clicks;

            EarnedLabel.Text = "Всего заработано: " + Math.Floor(game.TotalEarned);

            UpgradeButton.Text = "Пицца - " + GetUpgradePrice(50, game.PizzaLevel, 1.5);
            UpgradeSplinterButton.Text = "Тренировки - " + GetUpgradePrice(150, game.TrainingLevel, 1.7);
            AutoUpgradeButton.Text = "Автосборщик - " + GetUpgradePrice(300, game.AutoLevel, 1.8);
            TechUpgradeButton.Text = "Технологии - " + GetUpgradePrice(500, game.TechLevel, 2);
            EnergyUpgradeButton.Text = "Энергия - " + GetUpgradePrice(10, game.EnergyLevel, 1.5)
                + " мутагена";

            MutagenUpgradeButton.Text = "Мутагенная сила - " + (5 * (game.MutagenLevel + 1)) +
                " мутагена";
            SuperUpgradeButton.Text = "Сверхмутация - " + (game.SuperLevel + 1) +
                " супермутагена";
            InfoLabLabel.Text = "Уровень мутагенной силы: " + game.MutagenLevel +
                "\nУровень сверхмутации: " + game.SuperLevel;

            UpgradeInfoLabel.Text = "Уровень: " + game.PizzaLevel + "\n+2 к силе клика";
            AutoUpgradeInfoLabel.Text = "Уровень: " + game.AutoLevel + "\n+2 монеты в секунду";
            UpgradeSplinterInfoLabel.Text = "Уровень: " + game.TrainingLevel + "\n+5 к силе клика";
            TechUpgradeInfoLabel.Text = "Уровень: " + game.TechLevel + "\n+10 монет в секунду";
            EnergyUpgradeInfoLabel.Text = "Уровень: " + game.EnergyLevel + "\n+20% к общему доходу";

            MutagenUpgradeButton.Text = "Мутагенная сила - " + (5 * (game.MutagenLevel + 1)) + " мутагена";
            SuperUpgradeButton.Text = "Сверхмутация - " + (game.SuperLevel + 1) + " супермутагена";

            InfoLabLabel.Text = "Мутагенная сила: " + game.MutagenLevel +
                "\nСверхмутация: " + game.SuperLevel;

            UpdateBoss();
            UpdateOrders();

        }
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            double income = GetIncome() * GetMultiplier();

            game.Coins += income;

            game.TotalEarned += income;

            CheckOrders();

            UpdateInterface();
        }
        private void SaveGame()
        {
            game.LastSave = DateTime.Now;

            string json = JsonSerializer.Serialize(
                game,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                }
            );
            File.WriteAllText(savePath, json);
        }
        private void LoadGame()
        {
            if (File.Exists(savePath))
            {
                try
                {
                    string json = File.ReadAllText(savePath);

                    GameData? loadedGame = JsonSerializer.Deserialize<GameData>(json);

                    if (loadedGame != null)
                    {
                        game = loadedGame;

                        if (game.OrdersCompleted == null)
                        {
                            game.OrdersCompleted = new List<bool>
                            {
                                false,
                                false,
                                false,
                                false,
                                false
                            };
                        }

                        while (game.OrdersCompleted.Count < 5)
                        {
                            game.OrdersCompleted.Add(false);
                        }

                        TimeSpan offlineTime = DateTime.Now - game.LastSave;

                        double seconds = Math.Max(0, offlineTime.TotalSeconds);

                        seconds = Math.Min(seconds, 86400);

                        double offlineIncome = seconds * GetIncome() * GetMultiplier();

                        game.Coins += offlineIncome;
                        game.TotalEarned += offlineIncome;

                        CheckOrders();

                        MessageBox.Show("Пока вас не было, черепашки заработали " +
                            Math.Floor(offlineIncome) + " монет!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);

                    game = new GameData();
                }
            }
            if (game.BossIndex < bosses.Length && game.BossHealth <= 0)
            {
                game.BossHealth = bosses[game.BossIndex].Health;
            }
            UpdateInterface();
        }
        private int GetClickPower()
        {
            return 1
                + game.PizzaLevel * 2
                + game.TrainingLevel * 5
                + game.MutagenLevel * 10;
        }
        private int GetIncome()
        {
            return game.AutoLevel * 2
                + game.TechLevel * 10;
        }
        private double GetMultiplier()
        {
            return 1 + game.EnergyLevel * 0.2
                + game.SuperLevel * 0.5;
        }
        private int GetUpgradePrice(int basePrice, int level, double multiplier)
        {
            return (int)Math.Ceiling(basePrice *
                Math.Pow(multiplier, level));
        }
        private void UpgradeButton_Click(object sender, EventArgs e)
        {
            int price = GetUpgradePrice(50, game.PizzaLevel, 1.5);

            if (game.Coins >= price)
            {
                game.Coins -= price;
                game.PizzaLevel++;
                game.UpgradesBought++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }
        private void UpgradeSplinterButton_Click(object sender, EventArgs e)
        {
            int price = GetUpgradePrice(150, game.TrainingLevel, 1.7);

            if (game.Coins >= price)
            {
                game.Coins -= price;
                game.TrainingLevel++;
                game.UpgradesBought++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }

        }
        private void AutoUpgradeButton_Click(object sender, EventArgs e)
        {
            int price = GetUpgradePrice(300, game.AutoLevel, 1.8);

            if (game.Coins >= price)
            {
                game.Coins -= price;
                game.AutoLevel++;
                game.UpgradesBought++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }
        private void TechUpgradeButton_Click(object sender, EventArgs e)
        {
            int price = GetUpgradePrice(500, game.TechLevel, 2);

            if (game.Coins >= price)
            {
                game.Coins -= price;
                game.TechLevel++;
                game.UpgradesBought++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }
        private void EnergyUpgradeButton_Click(object sender, EventArgs e)
        {
            int price = GetUpgradePrice(10, game.EnergyLevel, 1.5);

            if (game.Mutagen >= price)
            {
                game.Mutagen -= price;
                game.EnergyLevel++;
                game.UpgradesBought++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }
        private void UpdateBoss()
        {
            if (game.BossIndex >= bosses.Length)
            {
                BossNameLabel.Text = "Все боссы побеждены!";
                BossHealthLabel.Text = "Город спасен!";

                BossProgressBar.Value = 0;

                AttackButton.Enabled = false;

                return;
            }

            Boss boss = bosses[game.BossIndex];

            BossNameLabel.Text = boss.Name;

            BossHealthLabel.Text = "Здоровье: " + game.BossHealth + " / " + boss.Health;

            BossProgressBar.Maximum = boss.Health;

            BossProgressBar.Value = Math.Max(
                0, Math.Min(
                    boss.Health, (int)game.BossHealth));

            AttackButton.Enabled = true;
        }
        private void AttackButton_Click(object sender, EventArgs e)
        {
            if (game.BossIndex >= bosses.Length)
                return;

            double damage = GetClickPower() * GetMultiplier();

            game.BossHealth -= damage;

            if (game.BossHealth < 0)
            {
                Boss boss = bosses[game.BossIndex];

                game.Coins += boss.CoinsReward;

                game.Mutagen += boss.MutagenReward;

                game.SuperMutagen += boss.SuperMutagenReward;

                game.BossesDefeated++;

                MessageBox.Show("Вы победили\n" + boss.Name +
                    "\nНаграда: " + boss.CoinsReward +
                    " монет, " + boss.MutagenReward +
                    " мутагена, " + boss.SuperMutagenReward +
                    " супер мутагена! "
                );

                game.BossIndex++;

                if (game.BossIndex < bosses.Length)
                {
                    game.BossHealth = bosses[game.BossIndex].Health;
                }
            }
            CheckOrders();
            UpdateInterface();
        }
        private void CheckOrders()
        {
            for (int i = 0; i < orders.Length; i++)
            {
                if (game.OrdersCompleted[i])
                    continue;

                bool completed = false;

                switch (i)
                {
                    case 0:
                        completed = game.TotalEarned >= 500;
                        break;

                    case 1:
                        completed = game.Clicks >= 100;
                        break;

                    case 2:
                        completed = game.BossesDefeated >= 2;
                        break;

                    case 3:
                        completed = game.UpgradesBought >= 3;
                        break;

                    case 4:
                        completed = game.BossesDefeated >= 5;
                        break;
                }

                if (completed)
                {
                    game.OrdersCompleted[i] = true;

                    game.Coins += orders[i].RewardCoins;
                    game.Mutagen += orders[i].RewardMutagen;
                    game.SuperMutagen += orders[i].RewardSuperMutagen;

                    MessageBox.Show("Заказ выполнен\n" + orders[i].Name);
                }
            }
            UpdateOrders();
        }
        private void UpdateOrders()
        {
            OrdersListBox.Items.Clear();

            for (int i = 0; i < orders.Length; i++)
            {
                string status = game.OrdersCompleted[i]
                    ? "[Выполнено]"
                    : "[В процессе]";

                OrdersListBox.Items.Add(orders[i].Name + status);
            }
        }
        private void OrderslistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = OrdersListBox.SelectedIndex;
            if (index < 0)
                return;

            DescriptionOrderLabel.Text = orders[index].Description;

            OrderRewardLabel.Text =
                "Награда" + orders[index].RewardCoins +
                " монет, " + orders[index].RewardMutagen +
                " мутагена, " + orders[index].RewardSuperMutagen +
                " супермутагена ";
        }
        private void MutagenUpgradeButton_Click(object sender, EventArgs e)
        {
            int price = 5 * (game.MutagenLevel + 1);

            if (game.MutagenLevel >= price)
            {
                game.Mutagen -= price;
                game.MutagenLevel++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно мутагена!");
            }
        }
        private void SuperUpgradeButton_Click(object sender, EventArgs e)
        {
            int price = game.SuperLevel + 1;

            if (game.SuperLevel >= price)
            {
                game.SuperMutagen -= price;
                game.SuperLevel++;

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно супермутагена!");
            }
        }
        private void TurtlePictureBox_Click(object sender, EventArgs e)
        {
            double reward = GetClickPower() * GetMultiplier();

            game.Coins += reward;
            game.TotalEarned += reward;
            game.Clicks++;

            CheckOrders();
            UpdateInterface();
        }
        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                SaveGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить игру: " + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveGame();

                MessageBox.Show("Игра успешно сохранена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            LoadGame();

            UpdateInterface();

            MessageBox.Show("Игра успешно загружена!");
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            AboutForm f = new();
            f.Show();
        }
    }
}
