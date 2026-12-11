namespace Practice7
{
    partial class GameForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            GameTimer = new System.Windows.Forms.Timer(components);
            CoinsLabel = new Label();
            Panel = new Panel();
            AboutButton = new Button();
            LoadButton = new Button();
            SuperMutagenLabel = new Label();
            SaveButton = new Button();
            MutagenLabel = new Label();
            LaboratoryTabPage = new TabPage();
            MutagenPictureBox = new PictureBox();
            SuperUpgradeButton = new Button();
            MutagenUpgradeButton = new Button();
            InfoLabLabel = new Label();
            OrdersTabPage = new TabPage();
            RefreshOrdersButton = new Button();
            DescriptionOrderLabel = new Label();
            OrdersListBox = new ListBox();
            BossesTabPage = new TabPage();
            AttackButton = new Button();
            BossProgressBar = new ProgressBar();
            BossHealthLabel = new Label();
            BossNameLabel = new Label();
            BossPictureBox = new PictureBox();
            UpgradesTabPage = new TabPage();
            EnergyUpgradeInfoLabel = new Label();
            TechUpgradeInfoLabel = new Label();
            AutoUpgradeInfoLabel = new Label();
            UpgradeSplinterInfoLabel = new Label();
            UpgradeInfoLabel = new Label();
            EnergyUpgradeButton = new Button();
            TechUpgradeButton = new Button();
            AutoUpgradeButton = new Button();
            UpgradeSplinterButton = new Button();
            UpgradeButton = new Button();
            MainTabPage = new TabPage();
            EarnedLabel = new Label();
            ClicksLabel = new Label();
            IncomeLabel = new Label();
            ClickPowerLabel = new Label();
            TurtlePictureBox = new PictureBox();
            MainTab = new TabControl();
            Panel.SuspendLayout();
            LaboratoryTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MutagenPictureBox).BeginInit();
            OrdersTabPage.SuspendLayout();
            BossesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BossPictureBox).BeginInit();
            UpgradesTabPage.SuspendLayout();
            MainTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TurtlePictureBox).BeginInit();
            MainTab.SuspendLayout();
            SuspendLayout();
            // 
            // GameTimer
            // 
            GameTimer.Interval = 1000;
            GameTimer.Tick += GameTimer_Tick;
            // 
            // CoinsLabel
            // 
            CoinsLabel.AutoSize = true;
            CoinsLabel.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            CoinsLabel.Location = new Point(12, 25);
            CoinsLabel.Name = "CoinsLabel";
            CoinsLabel.Size = new Size(98, 23);
            CoinsLabel.TabIndex = 0;
            CoinsLabel.Text = "Монеты: 0";
            // 
            // Panel
            // 
            Panel.BackColor = Color.DarkGreen;
            Panel.Controls.Add(AboutButton);
            Panel.Controls.Add(LoadButton);
            Panel.Controls.Add(SuperMutagenLabel);
            Panel.Controls.Add(SaveButton);
            Panel.Controls.Add(MutagenLabel);
            Panel.Controls.Add(CoinsLabel);
            Panel.Dock = DockStyle.Top;
            Panel.Location = new Point(0, 0);
            Panel.Name = "Panel";
            Panel.Size = new Size(1084, 65);
            Panel.TabIndex = 13;
            // 
            // AboutButton
            // 
            AboutButton.FlatStyle = FlatStyle.Flat;
            AboutButton.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AboutButton.Location = new Point(950, 20);
            AboutButton.Name = "AboutButton";
            AboutButton.Size = new Size(122, 37);
            AboutButton.TabIndex = 15;
            AboutButton.Text = "О игре";
            AboutButton.UseVisualStyleBackColor = true;
            AboutButton.Click += AboutButton_Click;
            // 
            // LoadButton
            // 
            LoadButton.FlatStyle = FlatStyle.Flat;
            LoadButton.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LoadButton.ForeColor = Color.Black;
            LoadButton.Location = new Point(737, 20);
            LoadButton.Name = "LoadButton";
            LoadButton.Size = new Size(207, 36);
            LoadButton.TabIndex = 6;
            LoadButton.Text = "Загрузить игру";
            LoadButton.UseVisualStyleBackColor = true;
            LoadButton.Click += LoadButton_Click;
            // 
            // SuperMutagenLabel
            // 
            SuperMutagenLabel.AutoSize = true;
            SuperMutagenLabel.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SuperMutagenLabel.Location = new Point(389, 27);
            SuperMutagenLabel.Name = "SuperMutagenLabel";
            SuperMutagenLabel.Size = new Size(155, 23);
            SuperMutagenLabel.TabIndex = 14;
            SuperMutagenLabel.Text = "Супермутаген: 0";
            // 
            // SaveButton
            // 
            SaveButton.FlatStyle = FlatStyle.Flat;
            SaveButton.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SaveButton.ForeColor = Color.Black;
            SaveButton.Location = new Point(550, 20);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(181, 37);
            SaveButton.TabIndex = 5;
            SaveButton.Text = "Сохранить игру";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // MutagenLabel
            // 
            MutagenLabel.AutoSize = true;
            MutagenLabel.Font = new Font("Segoe Script", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            MutagenLabel.Location = new Point(278, 27);
            MutagenLabel.Name = "MutagenLabel";
            MutagenLabel.Size = new Size(105, 23);
            MutagenLabel.TabIndex = 0;
            MutagenLabel.Text = "Мутаген: 0";
            // 
            // LaboratoryTabPage
            // 
            LaboratoryTabPage.Controls.Add(MutagenPictureBox);
            LaboratoryTabPage.Controls.Add(SuperUpgradeButton);
            LaboratoryTabPage.Controls.Add(MutagenUpgradeButton);
            LaboratoryTabPage.Controls.Add(InfoLabLabel);
            LaboratoryTabPage.Location = new Point(4, 24);
            LaboratoryTabPage.Name = "LaboratoryTabPage";
            LaboratoryTabPage.Padding = new Padding(3);
            LaboratoryTabPage.Size = new Size(1076, 568);
            LaboratoryTabPage.TabIndex = 4;
            LaboratoryTabPage.Text = "Лаборатория";
            LaboratoryTabPage.UseVisualStyleBackColor = true;
            // 
            // MutagenPictureBox
            // 
            MutagenPictureBox.Image = Properties.Resources.Mutagen;
            MutagenPictureBox.InitialImage = null;
            MutagenPictureBox.Location = new Point(561, 3);
            MutagenPictureBox.Name = "MutagenPictureBox";
            MutagenPictureBox.Size = new Size(479, 278);
            MutagenPictureBox.TabIndex = 3;
            MutagenPictureBox.TabStop = false;
            // 
            // SuperUpgradeButton
            // 
            SuperUpgradeButton.Font = new Font("Segoe Script", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SuperUpgradeButton.Location = new Point(8, 102);
            SuperUpgradeButton.Name = "SuperUpgradeButton";
            SuperUpgradeButton.Size = new Size(547, 34);
            SuperUpgradeButton.TabIndex = 2;
            SuperUpgradeButton.Text = "button2";
            SuperUpgradeButton.UseVisualStyleBackColor = true;
            SuperUpgradeButton.Click += SuperUpgradeButton_Click;
            // 
            // MutagenUpgradeButton
            // 
            MutagenUpgradeButton.Font = new Font("Segoe Script", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            MutagenUpgradeButton.Location = new Point(8, 63);
            MutagenUpgradeButton.Name = "MutagenUpgradeButton";
            MutagenUpgradeButton.Size = new Size(547, 33);
            MutagenUpgradeButton.TabIndex = 1;
            MutagenUpgradeButton.Text = "button1";
            MutagenUpgradeButton.UseVisualStyleBackColor = true;
            MutagenUpgradeButton.Click += MutagenUpgradeButton_Click;
            // 
            // InfoLabLabel
            // 
            InfoLabLabel.AutoSize = true;
            InfoLabLabel.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InfoLabLabel.Location = new Point(8, 3);
            InfoLabLabel.Name = "InfoLabLabel";
            InfoLabLabel.Size = new Size(71, 25);
            InfoLabLabel.TabIndex = 0;
            InfoLabLabel.Text = "label10";
            // 
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(RefreshOrdersButton);
            OrdersTabPage.Controls.Add(DescriptionOrderLabel);
            OrdersTabPage.Controls.Add(OrdersListBox);
            OrdersTabPage.Location = new Point(4, 24);
            OrdersTabPage.Name = "OrdersTabPage";
            OrdersTabPage.Padding = new Padding(3);
            OrdersTabPage.Size = new Size(1076, 568);
            OrdersTabPage.TabIndex = 3;
            OrdersTabPage.Text = "Заказы";
            OrdersTabPage.UseVisualStyleBackColor = true;
            // 
            // RefreshOrdersButton
            // 
            RefreshOrdersButton.Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RefreshOrdersButton.Location = new Point(662, 443);
            RefreshOrdersButton.Name = "RefreshOrdersButton";
            RefreshOrdersButton.Size = new Size(225, 44);
            RefreshOrdersButton.TabIndex = 3;
            RefreshOrdersButton.Text = "Обновить статус заказов";
            RefreshOrdersButton.UseVisualStyleBackColor = true;
            // 
            // DescriptionOrderLabel
            // 
            DescriptionOrderLabel.AutoSize = true;
            DescriptionOrderLabel.Location = new Point(482, 222);
            DescriptionOrderLabel.Name = "DescriptionOrderLabel";
            DescriptionOrderLabel.Size = new Size(39, 15);
            DescriptionOrderLabel.TabIndex = 1;
            DescriptionOrderLabel.Text = "JJJJJJJJ";
            // 
            // OrdersListBox
            // 
            OrdersListBox.FormattingEnabled = true;
            OrdersListBox.Location = new Point(662, 97);
            OrdersListBox.Name = "OrdersListBox";
            OrdersListBox.Size = new Size(225, 319);
            OrdersListBox.TabIndex = 0;
            OrdersListBox.SelectedIndexChanged += OrderslistBox_SelectedIndexChanged;
            // 
            // BossesTabPage
            // 
            BossesTabPage.Controls.Add(AttackButton);
            BossesTabPage.Controls.Add(BossProgressBar);
            BossesTabPage.Controls.Add(BossHealthLabel);
            BossesTabPage.Controls.Add(BossNameLabel);
            BossesTabPage.Controls.Add(BossPictureBox);
            BossesTabPage.Location = new Point(4, 24);
            BossesTabPage.Name = "BossesTabPage";
            BossesTabPage.Padding = new Padding(3);
            BossesTabPage.Size = new Size(1076, 568);
            BossesTabPage.TabIndex = 2;
            BossesTabPage.Text = "Боссы";
            BossesTabPage.UseVisualStyleBackColor = true;
            // 
            // AttackButton
            // 
            AttackButton.Font = new Font("Segoe Script", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AttackButton.Location = new Point(428, 364);
            AttackButton.Name = "AttackButton";
            AttackButton.Size = new Size(292, 43);
            AttackButton.TabIndex = 4;
            AttackButton.Text = "АТАКОВАТЬ";
            AttackButton.UseVisualStyleBackColor = true;
            AttackButton.Click += AttackButton_Click;
            // 
            // BossProgressBar
            // 
            BossProgressBar.Location = new Point(428, 317);
            BossProgressBar.Name = "BossProgressBar";
            BossProgressBar.Size = new Size(292, 23);
            BossProgressBar.TabIndex = 3;
            // 
            // BossHealthLabel
            // 
            BossHealthLabel.AutoSize = true;
            BossHealthLabel.Font = new Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BossHealthLabel.Location = new Point(528, 283);
            BossHealthLabel.Name = "BossHealthLabel";
            BossHealthLabel.Size = new Size(60, 28);
            BossHealthLabel.TabIndex = 2;
            BossHealthLabel.Text = "label7";
            // 
            // BossNameLabel
            // 
            BossNameLabel.AutoSize = true;
            BossNameLabel.Font = new Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            BossNameLabel.Location = new Point(528, 253);
            BossNameLabel.Name = "BossNameLabel";
            BossNameLabel.Size = new Size(60, 28);
            BossNameLabel.TabIndex = 1;
            BossNameLabel.Text = "label6";
            // 
            // BossPictureBox
            // 
            BossPictureBox.Location = new Point(812, 218);
            BossPictureBox.Name = "BossPictureBox";
            BossPictureBox.Size = new Size(100, 50);
            BossPictureBox.TabIndex = 0;
            BossPictureBox.TabStop = false;
            // 
            // UpgradesTabPage
            // 
            UpgradesTabPage.Controls.Add(EnergyUpgradeInfoLabel);
            UpgradesTabPage.Controls.Add(TechUpgradeInfoLabel);
            UpgradesTabPage.Controls.Add(AutoUpgradeInfoLabel);
            UpgradesTabPage.Controls.Add(UpgradeSplinterInfoLabel);
            UpgradesTabPage.Controls.Add(UpgradeInfoLabel);
            UpgradesTabPage.Controls.Add(EnergyUpgradeButton);
            UpgradesTabPage.Controls.Add(TechUpgradeButton);
            UpgradesTabPage.Controls.Add(AutoUpgradeButton);
            UpgradesTabPage.Controls.Add(UpgradeSplinterButton);
            UpgradesTabPage.Controls.Add(UpgradeButton);
            UpgradesTabPage.Location = new Point(4, 24);
            UpgradesTabPage.Name = "UpgradesTabPage";
            UpgradesTabPage.Padding = new Padding(3);
            UpgradesTabPage.Size = new Size(1076, 568);
            UpgradesTabPage.TabIndex = 1;
            UpgradesTabPage.Text = "Улучшения";
            UpgradesTabPage.UseVisualStyleBackColor = true;
            // 
            // EnergyUpgradeInfoLabel
            // 
            EnergyUpgradeInfoLabel.AutoSize = true;
            EnergyUpgradeInfoLabel.Location = new Point(195, 324);
            EnergyUpgradeInfoLabel.Name = "EnergyUpgradeInfoLabel";
            EnergyUpgradeInfoLabel.Size = new Size(38, 15);
            EnergyUpgradeInfoLabel.TabIndex = 9;
            EnergyUpgradeInfoLabel.Text = "label5";
            // 
            // TechUpgradeInfoLabel
            // 
            TechUpgradeInfoLabel.AutoSize = true;
            TechUpgradeInfoLabel.Location = new Point(195, 249);
            TechUpgradeInfoLabel.Name = "TechUpgradeInfoLabel";
            TechUpgradeInfoLabel.Size = new Size(38, 15);
            TechUpgradeInfoLabel.TabIndex = 8;
            TechUpgradeInfoLabel.Text = "label4";
            // 
            // AutoUpgradeInfoLabel
            // 
            AutoUpgradeInfoLabel.AutoSize = true;
            AutoUpgradeInfoLabel.Location = new Point(195, 164);
            AutoUpgradeInfoLabel.Name = "AutoUpgradeInfoLabel";
            AutoUpgradeInfoLabel.Size = new Size(38, 15);
            AutoUpgradeInfoLabel.TabIndex = 7;
            AutoUpgradeInfoLabel.Text = "label3";
            // 
            // UpgradeSplinterInfoLabel
            // 
            UpgradeSplinterInfoLabel.AutoSize = true;
            UpgradeSplinterInfoLabel.Location = new Point(195, 82);
            UpgradeSplinterInfoLabel.Name = "UpgradeSplinterInfoLabel";
            UpgradeSplinterInfoLabel.Size = new Size(38, 15);
            UpgradeSplinterInfoLabel.TabIndex = 6;
            UpgradeSplinterInfoLabel.Text = "label2";
            // 
            // UpgradeInfoLabel
            // 
            UpgradeInfoLabel.AutoSize = true;
            UpgradeInfoLabel.Location = new Point(195, 10);
            UpgradeInfoLabel.Name = "UpgradeInfoLabel";
            UpgradeInfoLabel.Size = new Size(38, 15);
            UpgradeInfoLabel.TabIndex = 5;
            UpgradeInfoLabel.Text = "label1";
            // 
            // EnergyUpgradeButton
            // 
            EnergyUpgradeButton.Location = new Point(8, 320);
            EnergyUpgradeButton.Name = "EnergyUpgradeButton";
            EnergyUpgradeButton.Size = new Size(147, 23);
            EnergyUpgradeButton.TabIndex = 4;
            EnergyUpgradeButton.Text = "button5";
            EnergyUpgradeButton.UseVisualStyleBackColor = true;
            EnergyUpgradeButton.Click += EnergyUpgradeButton_Click;
            // 
            // TechUpgradeButton
            // 
            TechUpgradeButton.Location = new Point(8, 245);
            TechUpgradeButton.Name = "TechUpgradeButton";
            TechUpgradeButton.Size = new Size(147, 23);
            TechUpgradeButton.TabIndex = 3;
            TechUpgradeButton.Text = "button4";
            TechUpgradeButton.UseVisualStyleBackColor = true;
            TechUpgradeButton.Click += TechUpgradeButton_Click;
            // 
            // AutoUpgradeButton
            // 
            AutoUpgradeButton.Location = new Point(8, 160);
            AutoUpgradeButton.Name = "AutoUpgradeButton";
            AutoUpgradeButton.Size = new Size(147, 23);
            AutoUpgradeButton.TabIndex = 2;
            AutoUpgradeButton.Text = "button3";
            AutoUpgradeButton.UseVisualStyleBackColor = true;
            AutoUpgradeButton.Click += AutoUpgradeButton_Click;
            // 
            // UpgradeSplinterButton
            // 
            UpgradeSplinterButton.Location = new Point(8, 78);
            UpgradeSplinterButton.Name = "UpgradeSplinterButton";
            UpgradeSplinterButton.Size = new Size(147, 23);
            UpgradeSplinterButton.TabIndex = 1;
            UpgradeSplinterButton.Text = "button2";
            UpgradeSplinterButton.UseVisualStyleBackColor = true;
            UpgradeSplinterButton.Click += UpgradeSplinterButton_Click;
            // 
            // UpgradeButton
            // 
            UpgradeButton.Location = new Point(8, 6);
            UpgradeButton.Name = "UpgradeButton";
            UpgradeButton.Size = new Size(147, 23);
            UpgradeButton.TabIndex = 0;
            UpgradeButton.Text = "button1";
            UpgradeButton.UseVisualStyleBackColor = true;
            UpgradeButton.Click += UpgradeButton_Click;
            // 
            // MainTabPage
            // 
            MainTabPage.Controls.Add(EarnedLabel);
            MainTabPage.Controls.Add(ClicksLabel);
            MainTabPage.Controls.Add(IncomeLabel);
            MainTabPage.Controls.Add(ClickPowerLabel);
            MainTabPage.Controls.Add(TurtlePictureBox);
            MainTabPage.Location = new Point(4, 24);
            MainTabPage.Name = "MainTabPage";
            MainTabPage.Padding = new Padding(3);
            MainTabPage.Size = new Size(1076, 568);
            MainTabPage.TabIndex = 0;
            MainTabPage.Text = "Главная";
            MainTabPage.UseVisualStyleBackColor = true;
            // 
            // EarnedLabel
            // 
            EarnedLabel.AutoSize = true;
            EarnedLabel.Font = new Font("Sans Serif Collection", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 204);
            EarnedLabel.Location = new Point(8, 260);
            EarnedLabel.Name = "EarnedLabel";
            EarnedLabel.Size = new Size(68, 54);
            EarnedLabel.TabIndex = 4;
            EarnedLabel.Text = "label4";
            // 
            // ClicksLabel
            // 
            ClicksLabel.AutoSize = true;
            ClicksLabel.Font = new Font("Sans Serif Collection", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ClicksLabel.Location = new Point(8, 158);
            ClicksLabel.Name = "ClicksLabel";
            ClicksLabel.Size = new Size(68, 54);
            ClicksLabel.TabIndex = 3;
            ClicksLabel.Text = "label3";
            // 
            // IncomeLabel
            // 
            IncomeLabel.AutoSize = true;
            IncomeLabel.Font = new Font("Sans Serif Collection", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IncomeLabel.Location = new Point(8, 84);
            IncomeLabel.Name = "IncomeLabel";
            IncomeLabel.Size = new Size(68, 54);
            IncomeLabel.TabIndex = 2;
            IncomeLabel.Text = "label2";
            // 
            // ClickPowerLabel
            // 
            ClickPowerLabel.AutoSize = true;
            ClickPowerLabel.Font = new Font("Sans Serif Collection", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ClickPowerLabel.Location = new Point(8, 6);
            ClickPowerLabel.Name = "ClickPowerLabel";
            ClickPowerLabel.Size = new Size(68, 54);
            ClickPowerLabel.TabIndex = 1;
            ClickPowerLabel.Text = "label1";
            // 
            // TurtlePictureBox
            // 
            TurtlePictureBox.Location = new Point(600, 6);
            TurtlePictureBox.Name = "TurtlePictureBox";
            TurtlePictureBox.Size = new Size(468, 554);
            TurtlePictureBox.TabIndex = 0;
            TurtlePictureBox.TabStop = false;
            TurtlePictureBox.Click += TurtlePictureBox_Click;
            // 
            // MainTab
            // 
            MainTab.Controls.Add(MainTabPage);
            MainTab.Controls.Add(UpgradesTabPage);
            MainTab.Controls.Add(BossesTabPage);
            MainTab.Controls.Add(OrdersTabPage);
            MainTab.Controls.Add(LaboratoryTabPage);
            MainTab.Dock = DockStyle.Fill;
            MainTab.Location = new Point(0, 65);
            MainTab.Name = "MainTab";
            MainTab.SelectedIndex = 0;
            MainTab.Size = new Size(1084, 596);
            MainTab.TabIndex = 15;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(MainTab);
            Controls.Add(Panel);
            Name = "GameForm";
            Text = "Cowabunga Clicker!";
            FormClosing += GameForm_FormClosing;
            Panel.ResumeLayout(false);
            Panel.PerformLayout();
            LaboratoryTabPage.ResumeLayout(false);
            LaboratoryTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MutagenPictureBox).EndInit();
            OrdersTabPage.ResumeLayout(false);
            OrdersTabPage.PerformLayout();
            BossesTabPage.ResumeLayout(false);
            BossesTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BossPictureBox).EndInit();
            UpgradesTabPage.ResumeLayout(false);
            UpgradesTabPage.PerformLayout();
            MainTabPage.ResumeLayout(false);
            MainTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TurtlePictureBox).EndInit();
            MainTab.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer GameTimer;
        private Label CoinsLabel;
        private Panel Panel;
        private Label MutagenLabel;
        private Label SuperMutagenLabel;
        private TabPage LaboratoryTabPage;
        private PictureBox MutagenPictureBox;
        private Button SuperUpgradeButton;
        private Button MutagenUpgradeButton;
        private Label InfoLabLabel;
        private TabPage OrdersTabPage;
        private Button RefreshOrdersButton;
        private Label DescriptionOrderLabel;
        private ListBox OrdersListBox;
        private TabPage BossesTabPage;
        private Button AttackButton;
        private ProgressBar BossProgressBar;
        private Label BossHealthLabel;
        private Label BossNameLabel;
        private PictureBox BossPictureBox;
        private TabPage UpgradesTabPage;
        private Label EnergyUpgradeInfoLabel;
        private Label TechUpgradeInfoLabel;
        private Label AutoUpgradeInfoLabel;
        private Label UpgradeSplinterInfoLabel;
        private Label UpgradeInfoLabel;
        private Button EnergyUpgradeButton;
        private Button TechUpgradeButton;
        private Button AutoUpgradeButton;
        private Button UpgradeSplinterButton;
        private Button UpgradeButton;
        private TabPage MainTabPage;
        private Label EarnedLabel;
        private Label ClicksLabel;
        private Label IncomeLabel;
        private Label ClickPowerLabel;
        private PictureBox TurtlePictureBox;
        private TabControl MainTab;
        private Button SaveButton;
        private Button LoadButton;
        private Button AboutButton;
    }
}
