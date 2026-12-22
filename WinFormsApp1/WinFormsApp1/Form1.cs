using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Label labelTitle = null!;
        private TextBox textBoxName = null!;
        private Button buttonGreet = null!;
        private Button buttonClear = null!;
        private Label labelResult = null!;

        public Form1()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            this.Text = "Лабораторная работа №3 — Моя первая форма";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(420, 270);

            labelTitle = new Label
            {
                Name = "labelTitle",
                Text = "Введите ваше имя:",
                Location = new Point(40, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            textBoxName = new TextBox
            {
                Name = "textBoxName",
                Location = new Point(40, 55),
                Size = new Size(320, 27),
                Font = new Font("Segoe UI", 10)
            };

            buttonGreet = new Button
            {
                Name = "buttonGreet",
                Text = "Поздороваться",
                Location = new Point(40, 95),
                Size = new Size(150, 35),
                Font = new Font("Segoe UI", 10)
            };
            buttonGreet.Click += buttonGreet_Click;

            buttonClear = new Button
            {
                Name = "buttonClear",
                Text = "Очистить",
                Location = new Point(210, 95),
                Size = new Size(150, 35),
                Font = new Font("Segoe UI", 10)
            };
            buttonClear.Click += buttonClear_Click;

            labelResult = new Label
            {
                Name = "labelResult",
                Text = "Здесь будет результат",
                Location = new Point(40, 150),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            this.Controls.Add(labelTitle);
            this.Controls.Add(textBoxName);
            this.Controls.Add(buttonGreet);
            this.Controls.Add(buttonClear);
            this.Controls.Add(labelResult);
        }

        private void buttonGreet_Click(object? sender, EventArgs e)
        {
            string name = textBoxName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                labelResult.Text = "Вы не ввели имя!";
            }
            else
            {
                labelResult.Text = "Привет, " + name + "!";
            }
        }

        private void buttonClear_Click(object? sender, EventArgs e)
        {
            textBoxName.Clear();
            labelResult.Text = "Здесь будет результат";
        }
    }
}
