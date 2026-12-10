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
            Earnedlabel = new Label();
            ClicksLabel = new Label();
            IncomeLabel = new Label();
            ClickPowerLabel = new Label();
            TurtlePictureBox = new PictureBox();
            UpgradesTabPage = new TabPage();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            EnergyUpgradeButton = new Button();
            TechUpgradeButton = new Button();
            AutoUpgradeButton = new Button();
            UpgradeSplinterButton = new Button();
            UpgradeButton = new Button();
            BossesTabPage = new TabPage();
            AttackButton = new Button();
            progressBar1 = new ProgressBar();
            label7 = new Label();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            OrdersTabPage = new TabPage();
            RefreshOrdersButton = new Button();
            label9 = new Label();
            label8 = new Label();
            listBox1 = new ListBox();
            LaboratoryTabPage = new TabPage();
            pictureBox2 = new PictureBox();
            SuperUpgradeButton = new Button();
            MutagenUpgradeButton = new Button();
            label10 = new Label();
            Panel.SuspendLayout();
            MainTab.SuspendLayout();
            MainTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TurtlePictureBox).BeginInit();
            UpgradesTabPage.SuspendLayout();
            BossesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            OrdersTabPage.SuspendLayout();
            LaboratoryTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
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
            MainTabPage.Controls.Add(Earnedlabel);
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
            // Earnedlabel
            // 
            Earnedlabel.AutoSize = true;
            Earnedlabel.Location = new Point(8, 260);
            Earnedlabel.Name = "Earnedlabel";
            Earnedlabel.Size = new Size(38, 15);
            Earnedlabel.TabIndex = 4;
            Earnedlabel.Text = "label4";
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
            // 
            // UpgradesTabPage
            // 
            UpgradesTabPage.Controls.Add(label5);
            UpgradesTabPage.Controls.Add(label4);
            UpgradesTabPage.Controls.Add(label3);
            UpgradesTabPage.Controls.Add(label2);
            UpgradesTabPage.Controls.Add(label1);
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(89, 351);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 9;
            label5.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(89, 249);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 8;
            label4.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 164);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 7;
            label3.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 82);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 6;
            label2.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(90, 10);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 5;
            label1.Text = "label1";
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
            BossesTabPage.Controls.Add(progressBar1);
            BossesTabPage.Controls.Add(label7);
            BossesTabPage.Controls.Add(label6);
            BossesTabPage.Controls.Add(pictureBox1);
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
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(496, 317);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(100, 23);
            progressBar1.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(651, 306);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 2;
            label7.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(545, 218);
            label6.Name = "label6";
            label6.Size = new Size(38, 15);
            label6.TabIndex = 1;
            label6.Text = "label6";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(812, 218);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(RefreshOrdersButton);
            OrdersTabPage.Controls.Add(label9);
            OrdersTabPage.Controls.Add(label8);
            OrdersTabPage.Controls.Add(listBox1);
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
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(482, 272);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 2;
            label9.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(482, 222);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 1;
            label8.Text = "label8";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(641, 193);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 0;
            // 
            // LaboratoryTabPage
            // 
            LaboratoryTabPage.Controls.Add(pictureBox2);
            LaboratoryTabPage.Controls.Add(SuperUpgradeButton);
            LaboratoryTabPage.Controls.Add(MutagenUpgradeButton);
            LaboratoryTabPage.Controls.Add(label10);
            LaboratoryTabPage.Location = new Point(4, 24);
            LaboratoryTabPage.Name = "LaboratoryTabPage";
            LaboratoryTabPage.Padding = new Padding(3);
            LaboratoryTabPage.Size = new Size(1076, 568);
            LaboratoryTabPage.TabIndex = 4;
            LaboratoryTabPage.Text = "Лаборатория";
            LaboratoryTabPage.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(663, 200);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 50);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // SuperUpgradeButton
            // 
            SuperUpgradeButton.Location = new Point(111, 171);
            SuperUpgradeButton.Name = "SuperUpgradeButton";
            SuperUpgradeButton.Size = new Size(75, 23);
            SuperUpgradeButton.TabIndex = 2;
            SuperUpgradeButton.Text = "button2";
            SuperUpgradeButton.UseVisualStyleBackColor = true;
            // 
            // MutagenUpgradeButton
            // 
            MutagenUpgradeButton.Location = new Point(111, 123);
            MutagenUpgradeButton.Name = "MutagenUpgradeButton";
            MutagenUpgradeButton.Size = new Size(75, 23);
            MutagenUpgradeButton.TabIndex = 1;
            MutagenUpgradeButton.Text = "button1";
            MutagenUpgradeButton.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(90, 77);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 0;
            label10.Text = "label10";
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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            OrdersTabPage.ResumeLayout(false);
            OrdersTabPage.PerformLayout();
            LaboratoryTabPage.ResumeLayout(false);
            LaboratoryTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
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
        private Label Earnedlabel;
        private Label ClicksLabel;
        private Label IncomeLabel;
        private Label ClickPowerLabel;
        private Button EnergyUpgradeButton;
        private Button TechUpgradeButton;
        private Button AutoUpgradeButton;
        private Button UpgradeSplinterButton;
        private Button UpgradeButton;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button AttackButton;
        private ProgressBar progressBar1;
        private Label label7;
        private Label label6;
        private PictureBox pictureBox1;
        private Button RefreshOrdersButton;
        private Label label9;
        private Label label8;
        private ListBox listBox1;
        private PictureBox pictureBox2;
        private Button SuperUpgradeButton;
        private Button MutagenUpgradeButton;
        private Label label10;
    }
}
