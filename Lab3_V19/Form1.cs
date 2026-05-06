using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab3_V19
{
    public class Form1 : Form
    {
        private Label labelTitle;
        private Label labelSize;
        private TextBox textBoxSize;
        private Button buttonGenerate;
        private Button buttonRun;
        private Button buttonClear;
        private DataGridView dataGridViewResults;

        public Form1()
        {
            this.Text = "Лабораторная 3: Обратный массив (Вариант 19)";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // 1. Заголовок
            labelTitle = new Label
            {
                Text = "Сравнение итеративного и рекурсивного переворота массива",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            // 2. Ввод размера
            labelSize = new Label
            {
                Text = "Размер массива (100-50000):",
                Location = new Point(25, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            textBoxSize = new TextBox
            {
                Location = new Point(220, 57),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10),
                Text = "1000"
            };

            // 3. Кнопки
            buttonGenerate = new Button
            {
                Text = "1. Сгенерировать массив",
                Location = new Point(25, 100),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            buttonRun = new Button
            {
                Text = "2. Запустить и сравнить",
                Location = new Point(220, 100),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 160, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            buttonClear = new Button
            {
                Text = "Очистить таблицу",
                Location = new Point(420, 100),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.FromArgb(180, 180, 180),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };

            // 4. Таблица результатов
            dataGridViewResults = new DataGridView
            {
                Location = new Point(25, 160),
                Size = new Size(780, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(230, 230, 230), Font = new Font("Segoe UI", 10, FontStyle.Bold) },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9) },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None
            };
            dataGridViewResults.Columns.Add("Method", "Метод");
            dataGridViewResults.Columns.Add("Size", "Размер (N)");
            dataGridViewResults.Columns.Add("TimeMs", "Время (мс)");
            dataGridViewResults.Columns.Add("Ops", "Операции");
            dataGridViewResults.Columns.Add("StackDepth", "Глубина стека");

            // Добавляем всё на форму
            this.Controls.AddRange(new Control[] { labelTitle, labelSize, textBoxSize, buttonGenerate, buttonRun, buttonClear, dataGridViewResults });

            // Подписываем кнопки на пустые методы (чтобы код собирался)
            buttonGenerate.Click += ButtonGenerate_Click;
            buttonRun.Click += ButtonRun_Click;
            buttonClear.Click += ButtonClear_Click;
        }

        private void ButtonGenerate_Click(object sender, EventArgs e) { }
        private void ButtonRun_Click(object sender, EventArgs e) { }
        private void ButtonClear_Click(object sender, EventArgs e) { }
    }
}