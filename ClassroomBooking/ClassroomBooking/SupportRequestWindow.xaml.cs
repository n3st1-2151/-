using ClassroomBooking.Services;
using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;

namespace ClassroomBooking
{
    public partial class SupportRequestWindow : Window
    {
        public SupportRequestWindow()
        {
            InitializeComponent();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string subject = SubjectTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Заполните тему и описание проблемы.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ClassroomBooking", "SupportRequests");
            string ticketId = "SUP-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") +
                "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant();
            string filePath = Path.Combine(root, ticketId + ".txt");

            try
            {
                Directory.CreateDirectory(root);
                Version version = Assembly.GetExecutingAssembly().GetName().Version;
                string content =
                    "ID: " + ticketId + Environment.NewLine +
                    "Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + Environment.NewLine +
                    "Версия: " + version + Environment.NewLine +
                    "Тема: " + subject + Environment.NewLine +
                    "Описание:" + Environment.NewLine + description + Environment.NewLine +
                    "Путь к журналу: " + SupportLogger.LogFilePath + Environment.NewLine;

                File.WriteAllText(filePath, content, Encoding.UTF8);
                SupportLogger.Info("Создано обращение пользователя. TicketId=" + ticketId);

                MessageBox.Show("Обращение сохранено.\nНомер: " + ticketId,
                    "Служба поддержки", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                SupportLogger.Error("Не удалось сохранить обращение пользователя.", ex);
                MessageBox.Show("Не удалось сохранить обращение. Попробуйте ещё раз.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
