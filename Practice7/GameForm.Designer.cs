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
            SuperMutagenLabel = new Label();
            MutagenLabel = new Label();
            MainTab = new TabControl();
            MainTabPage = new TabPage();
            EarnedLabel = new Label();
            ClicksLabel = new Label();
            IncomeLabel = new Label();
            ClickPowerLabel = new Label();
            TurtlePictureBox = new PictureBox();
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
            BossesTabPage = new TabPage();
            AttackButton = new Button();
            BossProgressBar = new ProgressBar();
            BossHealthLabel = new Label();
            BossNameLabel = new Label();
            BossPictureBox = new PictureBox();
            OrdersTabPage = new TabPage();
            RefreshOrdersButton = new Button();
            OrderRewardLabel = new Label();
            DescriptionOrderLabel = new Label();
            OrdersListBox = new ListBox();
            LaboratoryTabPage = new TabPage();
            MutagenPictureBox = new PictureBox();
            SuperUpgradeButton = new Button();
            MutagenUpgradeButton = new Button();
            InfoLabLabel = new Label();
            Panel.SuspendLayout();
            MainTab.SuspendLayout();
            MainTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TurtlePictureBox).BeginInit();
            UpgradesTabPage.SuspendLayout();
            BossesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BossPictureBox).BeginInit();
            OrdersTabPage.SuspendLayout();
            LaboratoryTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MutagenPictureBox).BeginInit();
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
            CoinsLabel.Location = new Point(2, 30);
            CoinsLabel.Name = "CoinsLabel";
            CoinsLabel.Size = new Size(64, 15);
            CoinsLabel.TabIndex = 0;
            CoinsLabel.Text = "Монеты: 0";
            // 
            // Panel
            // 
            Panel.BackColor = Color.DarkGreen;
            Panel.Controls.Add(SuperMutagenLabel);
            Panel.Controls.Add(MutagenLabel);
            Panel.Controls.Add(CoinsLabel);
            Panel.Dock = DockStyle.Top;
            Panel.Location = new Point(0, 0);
            Panel.Name = "Panel";
            Panel.Size = new Size(1084, 65);
            Panel.TabIndex = 13;
            // 
            // SuperMutagenLabel
            // 
            SuperMutagenLabel.AutoSize = true;
            SuperMutagenLabel.Location = new Point(199, 30);
            SuperMutagenLabel.Name = "SuperMutagenLabel";
            SuperMutagenLabel.Size = new Size(97, 15);
            SuperMutagenLabel.TabIndex = 14;
            SuperMutagenLabel.Text = "Супермутаген: 0";
            // 
            // MutagenLabel
            // 
            MutagenLabel.AutoSize = true;
            MutagenLabel.Location = new Point(94, 30);
            MutagenLabel.Name = "MutagenLabel";
            MutagenLabel.Size = new Size(65, 15);
            MutagenLabel.TabIndex = 0;
            MutagenLabel.Text = "Мутаген: 0";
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
            EarnedLabel.Location = new Point(8, 260);
            EarnedLabel.Name = "EarnedLabel";
            EarnedLabel.Size = new Size(38, 15);
            EarnedLabel.TabIndex = 4;
            EarnedLabel.Text = "label4";
            // 
            // ClicksLabel
            // 
            ClicksLabel.AutoSize = true;
            ClicksLabel.Location = new Point(8, 158);
            ClicksLabel.Name = "ClicksLabel";
            ClicksLabel.Size = new Size(38, 15);
            ClicksLabel.TabIndex = 3;
            ClicksLabel.Text = "label3";
            // 
            // IncomeLabel
            // 
            IncomeLabel.AutoSize = true;
            IncomeLabel.Location = new Point(8, 84);
            IncomeLabel.Name = "IncomeLabel";
            IncomeLabel.Size = new Size(38, 15);
            IncomeLabel.TabIndex = 2;
            IncomeLabel.Text = "label2";
            // 
            // ClickPowerLabel
            // 
            ClickPowerLabel.AutoSize = true;
            ClickPowerLabel.Location = new Point(8, 6);
            ClickPowerLabel.Name = "ClickPowerLabel";
            ClickPowerLabel.Size = new Size(38, 15);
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
            EnergyUpgradeInfoLabel.Location = new Point(89, 351);
            EnergyUpgradeInfoLabel.Name = "EnergyUpgradeInfoLabel";
            EnergyUpgradeInfoLabel.Size = new Size(38, 15);
            EnergyUpgradeInfoLabel.TabIndex = 9;
            EnergyUpgradeInfoLabel.Text = "label5";
            // 
            // TechUpgradeInfoLabel
            // 
            TechUpgradeInfoLabel.AutoSize = true;
            TechUpgradeInfoLabel.Location = new Point(89, 249);
            TechUpgradeInfoLabel.Name = "TechUpgradeInfoLabel";
            TechUpgradeInfoLabel.Size = new Size(38, 15);
            TechUpgradeInfoLabel.TabIndex = 8;
            TechUpgradeInfoLabel.Text = "label4";
            // 
            // AutoUpgradeInfoLabel
            // 
            AutoUpgradeInfoLabel.AutoSize = true;
            AutoUpgradeInfoLabel.Location = new Point(90, 164);
            AutoUpgradeInfoLabel.Name = "AutoUpgradeInfoLabel";
            AutoUpgradeInfoLabel.Size = new Size(38, 15);
            AutoUpgradeInfoLabel.TabIndex = 7;
            AutoUpgradeInfoLabel.Text = "label3";
            // 
            // UpgradeSplinterInfoLabel
            // 
            UpgradeSplinterInfoLabel.AutoSize = true;
            UpgradeSplinterInfoLabel.Location = new Point(90, 82);
            UpgradeSplinterInfoLabel.Name = "UpgradeSplinterInfoLabel";
            UpgradeSplinterInfoLabel.Size = new Size(38, 15);
            UpgradeSplinterInfoLabel.TabIndex = 6;
            UpgradeSplinterInfoLabel.Text = "label2";
            // 
            // UpgradeInfoLabel
            // 
            UpgradeInfoLabel.AutoSize = true;
            UpgradeInfoLabel.Location = new Point(90, 10);
            UpgradeInfoLabel.Name = "UpgradeInfoLabel";
            UpgradeInfoLabel.Size = new Size(38, 15);
            UpgradeInfoLabel.TabIndex = 5;
            UpgradeInfoLabel.Text = "label1";
            // 
            // EnergyUpgradeButton
            // 
            EnergyUpgradeButton.Location = new Point(8, 347);
            EnergyUpgradeButton.Name = "EnergyUpgradeButton";
            EnergyUpgradeButton.Size = new Size(75, 23);
            EnergyUpgradeButton.TabIndex = 4;
            EnergyUpgradeButton.Text = "button5";
            EnergyUpgradeButton.UseVisualStyleBackColor = true;
            EnergyUpgradeButton.Click += EnergyUpgradeButton_Click;
            // 
            // TechUpgradeButton
            // 
            TechUpgradeButton.Location = new Point(8, 245);
            TechUpgradeButton.Name = "TechUpgradeButton";
            TechUpgradeButton.Size = new Size(75, 23);
            TechUpgradeButton.TabIndex = 3;
            TechUpgradeButton.Text = "button4";
            TechUpgradeButton.UseVisualStyleBackColor = true;
            TechUpgradeButton.Click += TechUpgradeButton_Click;
            // 
            // AutoUpgradeButton
            // 
            AutoUpgradeButton.Location = new Point(8, 160);
            AutoUpgradeButton.Name = "AutoUpgradeButton";
            AutoUpgradeButton.Size = new Size(75, 23);
            AutoUpgradeButton.TabIndex = 2;
            AutoUpgradeButton.Text = "button3";
            AutoUpgradeButton.UseVisualStyleBackColor = true;
            AutoUpgradeButton.Click += AutoUpgradeButton_Click;
            // 
            // UpgradeSplinterButton
            // 
            UpgradeSplinterButton.Location = new Point(8, 78);
            UpgradeSplinterButton.Name = "UpgradeSplinterButton";
            UpgradeSplinterButton.Size = new Size(75, 23);
            UpgradeSplinterButton.TabIndex = 1;
            UpgradeSplinterButton.Text = "button2";
            UpgradeSplinterButton.UseVisualStyleBackColor = true;
            UpgradeSplinterButton.Click += UpgradeSplinterButton_Click;
            // 
            // UpgradeButton
            // 
            UpgradeButton.Location = new Point(8, 6);
            UpgradeButton.Name = "UpgradeButton";
            UpgradeButton.Size = new Size(75, 23);
            UpgradeButton.TabIndex = 0;
            UpgradeButton.Text = "button1";
            UpgradeButton.UseVisualStyleBackColor = true;
            UpgradeButton.Click += UpgradeButton_Click;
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
            AttackButton.Location = new Point(508, 383);
            AttackButton.Name = "AttackButton";
            AttackButton.Size = new Size(75, 23);
            AttackButton.TabIndex = 4;
            AttackButton.Text = "button1";
            AttackButton.UseVisualStyleBackColor = true;
            AttackButton.Click += AttackButton_Click;
            // 
            // BossProgressBar
            // 
            BossProgressBar.Location = new Point(496, 317);
            BossProgressBar.Name = "BossProgressBar";
            BossProgressBar.Size = new Size(100, 23);
            BossProgressBar.TabIndex = 3;
            // 
            // BossHealthLabel
            // 
            BossHealthLabel.AutoSize = true;
            BossHealthLabel.Location = new Point(651, 306);
            BossHealthLabel.Name = "BossHealthLabel";
            BossHealthLabel.Size = new Size(38, 15);
            BossHealthLabel.TabIndex = 2;
            BossHealthLabel.Text = "label7";
            // 
            // BossNameLabel
            // 
            BossNameLabel.AutoSize = true;
            BossNameLabel.Location = new Point(545, 218);
            BossNameLabel.Name = "BossNameLabel";
            BossNameLabel.Size = new Size(38, 15);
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
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(RefreshOrdersButton);
            OrdersTabPage.Controls.Add(OrderRewardLabel);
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
            RefreshOrdersButton.Location = new Point(472, 352);
            RefreshOrdersButton.Name = "RefreshOrdersButton";
            RefreshOrdersButton.Size = new Size(75, 23);
            RefreshOrdersButton.TabIndex = 3;
            RefreshOrdersButton.Text = "button1";
            RefreshOrdersButton.UseVisualStyleBackColor = true;
            // 
            // OrderRewardLabel
            // 
            OrderRewardLabel.AutoSize = true;
            OrderRewardLabel.Location = new Point(482, 272);
            OrderRewardLabel.Name = "OrderRewardLabel";
            OrderRewardLabel.Size = new Size(0, 15);
            OrderRewardLabel.TabIndex = 2;
            // 
            // DescriptionOrderLabel
            // 
            DescriptionOrderLabel.AutoSize = true;
            DescriptionOrderLabel.Location = new Point(482, 222);
            DescriptionOrderLabel.Name = "DescriptionOrderLabel";
            DescriptionOrderLabel.Size = new Size(0, 15);
            DescriptionOrderLabel.TabIndex = 1;
            // 
            // OrdersListBox
            // 
            OrdersListBox.FormattingEnabled = true;
            OrdersListBox.Location = new Point(641, 193);
            OrdersListBox.Name = "OrdersListBox";
            OrdersListBox.Size = new Size(120, 94);
            OrdersListBox.TabIndex = 0;
            OrdersListBox.SelectedIndexChanged += OrderslistBox_SelectedIndexChanged;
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
            MutagenPictureBox.InitialImage = Properties.Resources.UjUGoTsQmgsOfGu4sVTbOuBRsure31C5NLbHtXJK37AfldIxHFtWoMpZTpy_LbRn7oHlW6s1CB2RAQu0IoC7861I;
            MutagenPictureBox.Location = new Point(561, 3);
            MutagenPictureBox.Name = "MutagenPictureBox";
            MutagenPictureBox.Size = new Size(515, 557);
            MutagenPictureBox.TabIndex = 3;
            MutagenPictureBox.TabStop = false;
            // 
            // SuperUpgradeButton
            // 
            SuperUpgradeButton.Location = new Point(111, 171);
            SuperUpgradeButton.Name = "SuperUpgradeButton";
            SuperUpgradeButton.Size = new Size(75, 23);
            SuperUpgradeButton.TabIndex = 2;
            SuperUpgradeButton.Text = "button2";
            SuperUpgradeButton.UseVisualStyleBackColor = true;
            SuperUpgradeButton.Click += SuperUpgradeButton_Click;
            // 
            // MutagenUpgradeButton
            // 
            MutagenUpgradeButton.Location = new Point(111, 123);
            MutagenUpgradeButton.Name = "MutagenUpgradeButton";
            MutagenUpgradeButton.Size = new Size(75, 23);
            MutagenUpgradeButton.TabIndex = 1;
            MutagenUpgradeButton.Text = "button1";
            MutagenUpgradeButton.UseVisualStyleBackColor = true;
            MutagenUpgradeButton.Click += MutagenUpgradeButton_Click;
            // 
            // InfoLabLabel
            // 
            InfoLabLabel.AutoSize = true;
            InfoLabLabel.Location = new Point(90, 77);
            InfoLabLabel.Name = "InfoLabLabel";
            InfoLabLabel.Size = new Size(44, 15);
            InfoLabLabel.TabIndex = 0;
            InfoLabLabel.Text = "label10";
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
            MainTab.ResumeLayout(false);
            MainTabPage.ResumeLayout(false);
            MainTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TurtlePictureBox).EndInit();
            UpgradesTabPage.ResumeLayout(false);
            UpgradesTabPage.PerformLayout();
            BossesTabPage.ResumeLayout(false);
            BossesTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BossPictureBox).EndInit();
            OrdersTabPage.ResumeLayout(false);
            OrdersTabPage.PerformLayout();
            LaboratoryTabPage.ResumeLayout(false);
            LaboratoryTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MutagenPictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer GameTimer;
        private Label CoinsLabel;
        private Panel Panel;
        private Label MutagenLabel;
        private Label SuperMutagenLabel;
        private TabControl MainTab;
        private TabPage MainTabPage;
        private TabPage UpgradesTabPage;
        private TabPage BossesTabPage;
        private TabPage OrdersTabPage;
        private TabPage LaboratoryTabPage;
        private PictureBox TurtlePictureBox;
        private Label EarnedLabel;
        private Label ClicksLabel;
        private Label IncomeLabel;
        private Label ClickPowerLabel;
        private Button EnergyUpgradeButton;
        private Button TechUpgradeButton;
        private Button AutoUpgradeButton;
        private Button UpgradeSplinterButton;
        private Button UpgradeButton;
        private Label EnergyUpgradeInfoLabel;
        private Label TechUpgradeInfoLabel;
        private Label AutoUpgradeInfoLabel;
        private Label UpgradeSplinterInfoLabel;
        private Label UpgradeInfoLabel;
        private Button AttackButton;
        private ProgressBar BossProgressBar;
        private Label BossHealthLabel;
        private Label BossNameLabel;
        private PictureBox BossPictureBox;
        private Button RefreshOrdersButton;
        private Label OrderRewardLabel;
        private Label DescriptionOrderLabel;
        private ListBox OrdersListBox;
        private PictureBox MutagenPictureBox;
        private Button SuperUpgradeButton;
        private Button MutagenUpgradeButton;
        private Label InfoLabLabel;
    }
}
