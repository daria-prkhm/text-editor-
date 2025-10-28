using Microsoft.Win32;
using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        //OpenFileDialog (Кнопка) 
        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                ReadFileContent(filePath, "OpenFileDialog");
            }
        }

        // 2. Drag-and-Drop
               private void FileContentTextBox_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void FileContentTextBox_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files.Length > 0)
                {
                    string filePath = files[0];
                    string fileExtension = Path.GetExtension(filePath).ToLower();

                    if (fileExtension == ".txt")
                    {
                        ReadFileContent(filePath, "Drag-and-Drop");
                    }
                    else
                    {
                        MessageBox.Show("Будь ласка, перетягніть лише текстові файли (.txt).", "Невірний Формат", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

         //SaveFileDialog (Збереження файлу)       
        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
            saveFileDialog.FileName = "НовийТекстовийФайл";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, FileContentTextBox.Text, Encoding.UTF8);
                    MessageBox.Show($"Файл успішно збережено як:\n{saveFileDialog.FileName}", "Збереження Успішне", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при збереженні файлу: {ex.Message}", "Помилка Збереження", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        //ФУНКЦІЯ ЧИТАННЯ ФАЙЛУ (Спрощена версія з UTF-8) 
        private void ReadFileContent(string filePath, string source)
        {
            string encodingUsed = "UTF-8"; 

            try
            {
                string fileContent = File.ReadAllText(filePath, Encoding.UTF8);
                FileContentTextBox.Text = fileContent;
                FilePathLabel.Text = $"Вибраний файл ({encodingUsed}) через {source}: {filePath}";
            }
            catch (IOException ex)
            {
                // Обробка помилок (відсутній файл, помилка доступу)
                MessageBox.Show($"Помилка доступу до файлу: {ex.Message}", "Помилка Введення-Виведення", MessageBoxButton.OK, MessageBoxImage.Error);
                FileContentTextBox.Text = string.Empty;
                FilePathLabel.Text = "Файл не вибрано...";
            }
            catch (DecoderFallbackException)
            {
                // Обробка помилки кодування (наприклад, файл був збережений у Windows-1251 або іншому кодуванні)
                MessageBox.Show("Помилка кодування. Файл не є коректним UTF-8. Будь ласка, збережіть його в UTF-8 перед відкриттям.", "Помилка Кодування", MessageBoxButton.OK, MessageBoxImage.Error);
                FileContentTextBox.Text = string.Empty;
                FilePathLabel.Text = "Файл не вибрано...";
            }
            catch (Exception ex)
            {
                // Обробка всіх інших несподіваних помилок
                MessageBox.Show($"Виникла несподівана помилка: {ex.Message}", "Загальна Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                FileContentTextBox.Text = string.Empty;
                FilePathLabel.Text = "Файл не вибрано...";
            }
        }
    }
}