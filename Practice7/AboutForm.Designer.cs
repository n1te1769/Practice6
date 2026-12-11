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
            NameLabel = new Label();
            DescriptionLabel = new Label();
            CloseButton = new Button();
            AllCharactersPictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)AllCharactersPictureBox).BeginInit();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NameLabel.Location = new Point(26, 9);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(0, 15);
            NameLabel.TabIndex = 0;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            DescriptionLabel.Location = new Point(26, 33);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(0, 15);
            DescriptionLabel.TabIndex = 1;
            // 
            // CloseButton
            // 
            CloseButton.FlatStyle = FlatStyle.Flat;
            CloseButton.Location = new Point(26, 211);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(75, 26);
            CloseButton.TabIndex = 3;
            CloseButton.Text = "Закрыть";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // AllCharactersPictureBox
            // 
            AllCharactersPictureBox.Image = Properties.Resources.AllCharacters;
            AllCharactersPictureBox.Location = new Point(555, 12);
            AllCharactersPictureBox.Name = "AllCharactersPictureBox";
            AllCharactersPictureBox.Size = new Size(354, 464);
            AllCharactersPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            AllCharactersPictureBox.TabIndex = 4;
            AllCharactersPictureBox.TabStop = false;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 488);
            Controls.Add(AllCharactersPictureBox);
            Controls.Add(CloseButton);
            Controls.Add(DescriptionLabel);
            Controls.Add(NameLabel);
            Name = "AboutForm";
            Text = "AboutForm";
            ((System.ComponentModel.ISupportInitialize)AllCharactersPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NameLabel;
        private Label DescriptionLabel;
        private Button CloseButton;
        private PictureBox AllCharactersPictureBox;
    }
}