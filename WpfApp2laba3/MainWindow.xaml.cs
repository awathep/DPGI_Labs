using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp2laba3
{
    public partial class MainWindow : Window
    {
        private double _lastNumber = 0;
        private string _activeOperator = "";
        private bool _isDisplayOpReady = false;
        private CalculatorDbContext _db;

        public MainWindow()
        {
            InitializeComponent();
            _db = new CalculatorDbContext();

            // Створюємо порожній файл БД, якщо його немає
            _db.Database.CreateIfNotExists();

            // Примусово створюємо таблицю в SQLite, якщо EF її пропустив
            try
            {
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS ""CalculationRecords"" (
                        ""Id"" INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
                        ""Expression"" TEXT,
                        ""Result"" TEXT,
                        ""CreatedAt"" TEXT NOT NULL
                    );";
                _db.Database.ExecuteSqlCommand(createTableQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка ініціалізації таблиці: {ex.Message}");
            }

            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                // Перевіряємо, чи працює запит тепер
                var records = _db.CalculationRecords
                                 .OrderByDescending(r => r.CreatedAt)
                                 .Take(50)
                                 .ToList();

                lstHistory.Items.Clear();
                foreach (var r in records)
                {
                    lstHistory.Items.Add($"{r.CreatedAt:HH:mm:ss}  {r.Expression} = {r.Result}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження історії: {ex.Message}\n\n" +
                                $"Внутрішнє виключення: {ex.InnerException?.Message}");
            }
        }

        private void SaveToDb(string expression, string result)
        {
            _db.CalculationRecords.Add(new CalculationRecord
            {
                Expression = expression,
                Result = result,
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();
            LoadHistory();
        }

        private void Button_Num_Click(object sender, RoutedEventArgs e)
        {
            string num = ((Button)sender).Content.ToString();
            if (txtDisplay.Text == "0" || _isDisplayOpReady || txtDisplay.Text == "Помилка")
            {
                txtDisplay.Text = num;
                _isDisplayOpReady = false;
            }
            else
            {
                txtDisplay.Text += num;
            }
        }

        private void Button_Op_Click(object sender, RoutedEventArgs e)
        {
            string nextOp = ((Button)sender).Content.ToString();
            if (!string.IsNullOrEmpty(_activeOperator) && !_isDisplayOpReady)
                CalculateResult();

            double.TryParse(txtDisplay.Text, out _lastNumber);
            _activeOperator = nextOp;
            _isDisplayOpReady = true;
            txtHistory.Text = $"{_lastNumber} {_activeOperator}";
        }

        private void Button_Result_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_activeOperator))
            {
                double.TryParse(txtDisplay.Text, out double currentNumber);
                string expr = $"{_lastNumber} {_activeOperator} {currentNumber}";
                txtHistory.Text = $"{expr} =";
                CalculateResult(expr);
                _activeOperator = "";
            }
        }

        private void CalculateResult(string expr = null)
        {
            double.TryParse(txtDisplay.Text, out double currentNumber);
            double result = 0;

            switch (_activeOperator)
            {
                case "+": result = _lastNumber + currentNumber; break;
                case "-": result = _lastNumber - currentNumber; break;
                case "×": result = _lastNumber * currentNumber; break;
                case "÷":
                    if (currentNumber == 0)
                    {
                        txtDisplay.Text = "Помилка";
                        txtHistory.Text = "";
                        _activeOperator = "";
                        _isDisplayOpReady = true;
                        return;
                    }
                    result = _lastNumber / currentNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
            _isDisplayOpReady = true;

            if (expr != null)
                SaveToDb(expr, result.ToString());
        }

        private void Button_Clear_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
            if (((Button)sender).Content.ToString() == "C")
            {
                _lastNumber = 0;
                _activeOperator = "";
                _isDisplayOpReady = false;
                txtHistory.Text = "";
            }
        }

        private void Button_Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (txtDisplay.Text == "Помилка") { txtDisplay.Text = "0"; return; }
            txtDisplay.Text = txtDisplay.Text.Length > 1
                ? txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
                : "0";
        }

        private void Button_Dot_Click(object sender, RoutedEventArgs e)
        {
            if (_isDisplayOpReady) { txtDisplay.Text = "0."; _isDisplayOpReady = false; return; }
            if (!txtDisplay.Text.Contains(".")) txtDisplay.Text += ".";
        }

        private void Button_Negate_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
                txtDisplay.Text = (-val).ToString();
        }

        private void lstHistory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Перевіряємо, чи дійсно вибрано якийсь рядок
            if (lstHistory.SelectedItem != null)
            {
                string selectedLine = lstHistory.SelectedItem.ToString();

                try
                {
                    // Наша історія має формат: "HH:mm:ss  Вираз = Результат"
                    // Спочатку відсікаємо час (ділимо по подвійному пробілу)
                    string[] timeAndBody = selectedLine.Split(new string[] { "  " }, StringSplitOptions.None);
                    if (timeAndBody.Length > 1)
                    {
                        string body = timeAndBody[1]; // Отримуємо "Вираз = Результат"

                        // Тепер ділимо вираз та результат по знаку '='
                        string[] parts = body.Split('=');
                        if (parts.Length == 2)
                        {
                            string expression = parts[0].Trim();
                            string result = parts[1].Trim();

                            // Виводимо дані назад на екрани калькулятора
                            txtHistory.Text = expression + " =";
                            txtDisplay.Text = result;

                            // Скидаємо поточні операції, щоб нове введення цифр починалося з чистого аркуша
                            _lastNumber = 0;
                            _activeOperator = "";
                            _isDisplayOpReady = true;
                        }
                    }
                }
                catch
                {
                    // На випадок, якщо рядок пустий або пошкоджений
                }

                // Скидаємо виділення в списку, щоб можна було клікати на один і той самий рядок кілька разів поспіль
                lstHistory.SelectedIndex = -1;
            }
        }

        private void Button_ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            _db.CalculationRecords.RemoveRange(_db.CalculationRecords);
            _db.SaveChanges();
            LoadHistory();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db?.Dispose();
            base.OnClosed(e);
        }
    }
}