namespace Practicework3_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Умовні ціни за одну порцію
                double priceLight = 50.0;
                double priceDark = 60.0;
                double currentPrice = 0;

                // Визначаємо обраний сорт
                if (rbLight.Checked)
                {
                    currentPrice = priceLight;
                }
                else if (rbDark.Checked)
                {
                    currentPrice = priceDark;
                }
                else
                {
                    MessageBox.Show("Будь ласка, оберіть сорт пива!");
                    return;
                }

                // Отримуємо кількість
                int quantity = int.Parse(txtQuantity.Text);
                if (quantity <= 0)
                {
                    MessageBox.Show("Кількість має бути більшою за нуль.");
                    return;
                }

                // Розрахунок вартості
                double totalCost = currentPrice * quantity;

                // Застосування знижки 15%, якщо порцій більше 20
                if (quantity > 20)
                {
                    totalCost *= 0.85;
                }

                lblResult.Text = $"До сплати: {totalCost:F2} грн";
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка! Введіть коректне число у поле кількості.");
            }
        }
    }
}
