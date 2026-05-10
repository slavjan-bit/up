using System;
using System.Drawing;
using System.Windows.Forms;

namespace up
{
    // partial означает, что класс разделен на несколько файлов. 
    // Вторая часть с InitializeComponent уже есть в Form1.Designer.cs
    public partial class Form1 : Form
    {
        // Поля элементов управления
        private TextBox txtMaterial;
        private TextBox txtLabor;
        private TextBox txtAdditionalCosts;
        private Button btnCalculate;

        public Form1()
        {
            // Этот вызов берется из Form1.Designer.cs. Не удаляйте его!
            InitializeComponent();

            // Настройка внешнего вида
            this.Text = "Швейный калькулятор";
            this.BackColor = Color.Gray;
            this.ForeColor = Color.White;
            this.ClientSize = new Size(420, 370);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Картинка
            PictureBox picNeedleThread = new PictureBox()
            {
                ImageLocation = @"C:\Users\KSK-SHOP\Pictures\nitka_i__igolka.jpg",
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(300, 10),
                Height = 100,
                Width = 100,
            };

            // Поля ввода и подписи
            Label lblMaterial = new Label() { Text = "Стоимость материала(₽):", Location = new Point(10, 10), AutoSize = true, ForeColor = Color.RosyBrown };
            txtMaterial = new TextBox() { Location = new Point(180, 10), Width = 100, BackColor = Color.LightGray };

            Label lblLabor = new Label() { Text = "Затраты на труд(₽):", Location = new Point(10, 40), AutoSize = true, ForeColor = Color.RosyBrown };
            txtLabor = new TextBox() { Location = new Point(180, 40), Width = 100, BackColor = Color.LightGray };

            Label lblAdditionalCosts = new Label() { Text = "Доп. расходы(₽):", Location = new Point(10, 70), AutoSize = true, ForeColor = Color.RosyBrown };
            txtAdditionalCosts = new TextBox() { Location = new Point(180, 70), Width = 100, BackColor = Color.LightGray };

            // Кнопка
            btnCalculate = new Button()
            {
                Text = "Рассчитать стоимость",
                Location = new Point(10, 110),
                Size = new Size(270, 30),
                BackColor = Color.DarkSlateGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCalculate.Click += BtnCalculate_Click;

            // Добавление на форму
            this.Controls.Add(picNeedleThread);
            this.Controls.Add(lblMaterial);
            this.Controls.Add(txtMaterial);
            this.Controls.Add(lblLabor);
            this.Controls.Add(txtLabor);
            this.Controls.Add(lblAdditionalCosts);
            this.Controls.Add(txtAdditionalCosts);
            this.Controls.Add(btnCalculate);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal material = decimal.Parse(txtMaterial.Text);
                decimal labor = decimal.Parse(txtLabor.Text);
                decimal additional = decimal.Parse(txtAdditionalCosts.Text);

                decimal total = material + labor + additional;

                MessageBox.Show($"Итоговая стоимость: {total:N2} ₽", "Результат");
            }
            catch
            {
                MessageBox.Show("Ошибка! Введите числа (используйте запятую для дробей).");
            }
        }
    }
}