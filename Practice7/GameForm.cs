using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;
using System.Media;

namespace Practice7
{
    public partial class GameForm : Form
    {
        GameData game = new();

        string savePath = "game.json";

        SoundPlayer? player;

        Size originalSize;
        Point originalLocation;

        public GameForm()
        {
            InitializeComponent();

            TurtlePictureBox.Image = Properties.Resources.Leonardo;

            originalSize = TurtlePictureBox.Size;
            originalLocation = TurtlePictureBox.Location;

            player = new SoundPlayer(Properties.Resources.ClickSound);

            GameTimer.Interval = 1000;
        }

        private void TurtlepictureBox_Click(object sender, EventArgs e)
        {
            game.Coins += game.ClickPower;

            UpdateInterface();
        }

        private void TurtlepictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            TurtlePictureBox.Size = new Size(
                originalSize.Width - 15,
                originalSize.Height - 15
            );

            TurtlePictureBox.Location = new Point(
                originalLocation.X + 7,
                originalLocation.Y + 7
            );

            TurtlePictureBox.Image = Properties.Resources.LeonardoAttack;
        }

        private void TurtlepictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            TurtlePictureBox.Size = originalSize;
            TurtlePictureBox.Location = originalLocation;

            TurtlePictureBox.Image = Properties.Resources.Leonardo;
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            button.BackColor = Color.DarkGreen;
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            button.BackColor = Color.ForestGreen;
        }

        private void PizzaButton_Click(object sender, EventArgs e)
        {
            if (game.Coins >= game.PizzaPrice)
            {
                game.Coins -= game.PizzaPrice;

                game.ClickPower += 1;

                game.PizzaLevel++;

                game.PizzaPrice =
                    (int)(game.PizzaPrice * 1.5);

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }

        private void TrainingButton_Click(object sender, EventArgs e)
        {
            if (game.Coins >= game.TrainingPrice)
            {
                game.Coins -= game.TrainingPrice;

                game.IncomePerSecond += 1;

                game.TrainingLevel++;

                game.TrainingPrice =
                    (int)(game.TrainingPrice * 1.6);

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }

        private void TechButton_Click(object sender, EventArgs e)
        {
            if (game.Coins >= game.TechPrice)
            {
                game.Coins -= game.TechPrice;

                game.IncomePerSecond += 5;

                game.TechLevel++;

                game.TechPrice =
                    (int)(game.TechPrice * 1.7);

                UpdateInterface();
            }
            else
            {
                MessageBox.Show("Недостаточно монет!");
            }
        }

        private void UpdateInterface()
        {
            CoinsLabel.Text = "Монеты: " +
                Math.Floor(game.Coins);

            ClickPowerLabel.Text = "За клик: " +
                game.ClickPower;

            IncomeLabel.Text = "В секунду: " +
                game.IncomePerSecond;

            PizzaButton.Text = "Пицца";
            PizzaPriceLabel.Text = "Цена: " +
                game.PizzaPrice;

            TrainingButton.Text = "Тренировка";
            TrainingPriceLabel.Text = "Цена: " +
                game.TrainingPrice;

            TechButton.Text = "Технологии";
            TechPriceLabel.Text = "Цена: " +
                game.TechPrice;
        }

        int autoSaveCounter = 0;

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

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveGame();

                MessageBox.Show("Игра успешно сохранена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения" + ex.Message);
            }
        }

        private void LoadGame()
        {
            if (File.Exists(savePath))
            {
                try
                {
                    string json = File.ReadAllText(savePath);

                    GameData loadedGame = JsonSerializer.Deserialize<GameData>(json);

                    if (loadedGame != null)
                    {
                        game = loadedGame;

                        TimeSpan offlineTime = DateTime.Now - game.LastSave;

                        double seconds = Math.Max(0, offlineTime.TotalSeconds);

                        seconds = Math.Min(seconds, 86400);

                        double offlineIncome = seconds * game.IncomePerSecond;

                        game.Coins += offlineIncome;

                        MessageBox.Show("Пока вас не было, черепашки заработали " + Math.Floor(offlineIncome) + " монет!");
                    }
                }
                catch
                {
                    MessageBox.Show("Не удалось загрузить сохранение!");

                    game = new GameData();
                }
            }

            UpdateInterface();
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            LoadGame();

            MessageBox.Show("Игра загружена!");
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
        private double Multiplier()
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

        Boss[] bosses =
            {
             new Boss("Бибоп", 100, 100, 0, 0),

             new Boss("Рокстеди", 250, 200, 2, 0),

             new Boss("Бакстер Стокман", 500, 350, 5, 0),

             new Boss("Крэнг", 1000, 500, 10, 0),

             new Boss("Шреддер", 2500, 1000, 20, 1)
            };
    }
}
