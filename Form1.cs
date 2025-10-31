namespace UP_Koshelev_27v
{
    public partial class Form1 : Form
    {

        private List<int> studentHeights; // Хранит рост всех учеников
        public Form1()
        {
            InitializeComponent();
            studentHeights = new List<int>();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = txtHeight.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Введите рост ученика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(input, out int height))
            {
                studentHeights.Add(height);
                if (height < 0) listBoxStudents.Items.Add($"(М) Рост: {-height} см");
                else listBoxStudents.Items.Add($"(Д) Рост: {height} см");
                txtHeight.Clear();
                txtHeight.Focus();
            }
            else
            {
                MessageBox.Show("Введите корректное целое число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBoxStudents.SelectedIndex != -1)
            {
                int index = listBoxStudents.SelectedIndex;
                studentHeights.RemoveAt(index);
                listBoxStudents.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Выберите ученика для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!studentHeights.Any())
            {
                MessageBox.Show("Нет данных для анализа.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Разделяем по полу
            var boys = studentHeights.Where(h => h < 0).Select(h => Math.Abs(h)); // Мальчики — отрицательные
            var girls = studentHeights.Where(h => h > 0); // Девочки — положительные

            if (!boys.Any())
            {
                MessageBox.Show("Нет данных о мальчиках.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!girls.Any())
            {
                MessageBox.Show("Нет данных о девочках.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double avgBoyHeight = boys.Average();
            double avgGirlHeight = girls.Average();

            bool exceedsByMoreThan10 = avgBoyHeight > avgGirlHeight + 10;

            string resultMessage = $"Средний рост мальчиков: {avgBoyHeight:F1} см\n" +
                                   $"Средний рост девочек: {avgGirlHeight:F1} см\n\n" +
                                   $"Разница: {(avgBoyHeight - avgGirlHeight):F1} см\n\n";

            if (exceedsByMoreThan10)
            {
                resultMessage += "✅ Да, средний рост мальчиков превышает средний рост девочек более чем на 10 см.";
            }
            else
            {
                resultMessage += "❌ Нет, средний рост мальчиков не превышает средний рост девочек более чем на 10 см.";
            }

            MessageBox.Show(resultMessage, "Результат анализа", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
