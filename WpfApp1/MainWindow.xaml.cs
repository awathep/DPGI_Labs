using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RegisterCommands(); // Запускаем связывание кнопок с логикой
        }

        private void RegisterCommands()
        {
            // 1. Связываем кнопку OK (команда Save)
            CommandBinding saveBinding = new CommandBinding(ApplicationCommands.Save, Execute_Save, CanExecute_Save);
            this.CommandBindings.Add(saveBinding);

            // 2. Связываем кнопку Открыть (команда Open)
            CommandBinding openBinding = new CommandBinding(ApplicationCommands.Open, Execute_Open, CanExecute_Always);
            this.CommandBindings.Add(openBinding);

            // 3. Связываем кнопку Стерти (команда New)
            CommandBinding newBinding = new CommandBinding(ApplicationCommands.New, Execute_New, CanExecute_Always);
            this.CommandBindings.Add(newBinding);

            // 4. Связываем кнопку Копировать (команда Copy)
            CommandBinding copyBinding = new CommandBinding(ApplicationCommands.Copy, Execute_Copy, CanExecute_Save);
            this.CommandBindings.Add(copyBinding);
        }

        // Кнопки Сохранить и Копировать активны, только если в редакторе есть хоть какой-то текст
        private void CanExecute_Save(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = inputTextBox != null && inputTextBox.Text.Trim().Length > 0;
        }

        // Кнопки Открыть и Стереть доступны всегда
        private void CanExecute_Always(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        // Что происходит при нажатии на OK (Сохранить)
        private void Execute_Save(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt";
            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, inputTextBox.Text);
                MessageBox.Show("Файл успішно збережено!", "Успіх");
            }
        }

        // Что происходит при нажатии на Открыть
        private void Execute_Open(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстові файли (*.txt)|*.txt";
            if (openFileDialog.ShowDialog() == true)
            {
                inputTextBox.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        // Что происходит при нажатии на Стереть
        private void Execute_New(object sender, ExecutedRoutedEventArgs e)
        {
            inputTextBox.Clear();
        }

        // Что происходит при нажатии на Копировать
        private void Execute_Copy(object sender, ExecutedRoutedEventArgs e)
        {
            inputTextBox.Copy();
        }
    }
}