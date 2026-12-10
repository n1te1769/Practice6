namespace Practice7
{
    partial class AboutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            NameLabel = new Label();
            DescriptionLabel = new Label();
            label3 = new Label();
            CloseButton = new Button();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(26, 9);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(189, 15);
            NameLabel.TabIndex = 0;
            NameLabel.Text = "Название: COWABUNGA CLICKER";
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Location = new Point(26, 33);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(660, 75);
            DescriptionLabel.TabIndex = 1;
            DescriptionLabel.Text = resources.GetString("DescriptionLabel.Text");
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 118);
            label3.Name = "label3";
            label3.Size = new Size(377, 75);
            label3.TabIndex = 2;
            label3.Text = "Разработчики: Лялюшкин Иван, Федорин Максим\r\n\r\nТехнологии: C#, Windows Forms\r\n\r\nИспользованные ресурсы: изображения персонажей из интернета\r\n";
            // 
            // CloseButton
            // 
            CloseButton.Location = new Point(26, 196);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(75, 23);
            CloseButton.TabIndex = 3;
            CloseButton.Text = "Закрыть";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(693, 223);
            Controls.Add(CloseButton);
            Controls.Add(label3);
            Controls.Add(DescriptionLabel);
            Controls.Add(NameLabel);
            Name = "AboutForm";
            Text = "AboutForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NameLabel;
        private Label DescriptionLabel;
        private Label label3;
        private Button CloseButton;
    }
}