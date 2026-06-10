using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfCalculator
{
    public partial class MainWindow : Window
    {
        private double _lastNumber = 0;         // Первое число
        private string _activeOperator = "";     // Текущий знак (+, -, ×, ÷)
        private bool _isDisplayOpReady = false;  // Готовность к вводу второго числа

        public MainWindow()
        {
            InitializeComponent();
        }

        // Клик по цифрам (0-9)
        private void Button_Num_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string num = btn.Content.ToString();

            // Если только что нажали на знак операции — сбрасываем нижнее табло для ввода второго числа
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

        // Клик по операциям (+, -, ×, ÷)
        private void Button_Op_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string nextOp = btn.Content.ToString();

            // Если это цепочка вычислений (например: 5 + 5 + 5...)
            if (!string.IsNullOrEmpty(_activeOperator) && !_isDisplayOpReady)
            {
                CalculateResult();
            }

            double.TryParse(txtDisplay.Text, out _lastNumber);
            _activeOperator = nextOp;
            _isDisplayOpReady = true;

            // КАК В ВИНДЕ: Выводим первое число и выбранный знак в верхнюю строчку истории
            txtHistory.Text = $"{_lastNumber} {_activeOperator}";
        }

        // Клик по кнопке Равно (=)
        private void Button_Result_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_activeOperator))
            {
                double currentNumber = 0;
                double.TryParse(txtDisplay.Text, out currentNumber);

                // КАК В ВИНДЕ: Дописываем второе число и знак "=" в историю перед выводом ответа
                txtHistory.Text = $"{_lastNumber} {_activeOperator} {currentNumber} =";

                CalculateResult();
                _activeOperator = ""; // Очищаем оператор
            }
        }

        // Проведение расчетов
        private void CalculateResult()
        {
            double currentNumber = 0;
            double.TryParse(txtDisplay.Text, out currentNumber);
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
            _isDisplayOpReady = true; // Результат получен, при нажатии новой цифры ввод начнется заново
        }

        // Очистка (C и CE)
        private void Button_Clear_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            txtDisplay.Text = "0";

            if (btn.Content.ToString() == "C")
            {
                _lastNumber = 0;
                _activeOperator = "";
                _isDisplayOpReady = false;
                txtHistory.Text = ""; // Полностью чистим историю вверху
            }
        }

        // Удаление символа (Backspace)
        private void Button_Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (txtDisplay.Text == "Помилка")
            {
                txtDisplay.Text = "0";
                return;
            }

            if (txtDisplay.Text.Length > 1)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            else
                txtDisplay.Text = "0";
        }

        // Дробовая точка
        private void Button_Dot_Click(object sender, RoutedEventArgs e)
        {
            if (_isDisplayOpReady)
            {
                txtDisplay.Text = "0.";
                _isDisplayOpReady = false;
                return;
            }
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        // Плюс/минус
        private void Button_Negate_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                txtDisplay.Text = (-val).ToString();
            }
        }
    }
}