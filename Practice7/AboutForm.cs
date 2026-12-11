using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practice7
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();

            NameLabel.Text = "Название: Cowabunga Clicker!";

            DescriptionLabel.Text = "Жанр: Кликер\n\n" +
            "Цель игры - помочь черепашкам " + "защитить Нью-Йорк. \n\n" +
            "Собирайте монеты, покупайте " + "улучшения, сражайтесь с боссами " +
            "и выполняйте заказы. \n\n" + "В игре представлены три валюты: " +
            "монеты, мутаген и супермутаген.\n\n" +
            "Разработчики: Лялюшкин Иван и Федорин Максим\n\n" +
            "Технологии: C#, Windows Forms.";
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
