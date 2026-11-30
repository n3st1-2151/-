using ClassroomBooking.Configuration;
using ClassroomBooking.Models;
using ClassroomBooking.Services;
using System;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace ClassroomBooking
{
    public partial class MainWindow : Window
    {
        private readonly UserService userService = new UserService();
        private readonly RoomService roomService = new RoomService();
        private readonly BookingService bookingService = new BookingService();
        private readonly ConfigService configService = new ConfigService();
        private AppSettings settings;

        public MainWindow()
        {
            InitializeComponent();

            settings = configService.Load();
            Title = settings.AppTitle;
            StatusTextBlock.Text = settings.StatusMessage;

            UserComboBox.ItemsSource = userService.GetUsers();
            RoomComboBox.ItemsSource = roomService.GetRooms();
            BookingDatePicker.SelectedDate = DateTime.Today;

            SupportLogger.Info("Приложение ClassroomBooking запущено. WorkDayStart=" +
                settings.WorkDayStart + "; WorkDayEnd=" + settings.WorkDayEnd +
                "; MinBookingMinutes=" + settings.MinBookingMinutes +
                "; AllowUnavailableRooms=" + settings.AllowUnavailableRooms);

            RefreshBookings();
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            SupportLogger.Info("Пользователь начал создание бронирования.");

            if (!(UserComboBox.SelectedItem is User user))
            {
                SupportLogger.Warning("Бронирование отклонено: пользователь не выбран.");
                StatusTextBlock.Text = "Выберите пользователя.";
                return;
            }

            if (!(RoomComboBox.SelectedItem is Room room))
            {
                SupportLogger.Warning("Бронирование отклонено: аудитория не выбрана.");
                StatusTextBlock.Text = "Выберите аудиторию.";
                return;
            }

            if (!(BookingDatePicker.SelectedDate is DateTime date))
            {
                SupportLogger.Warning("Бронирование отклонено: дата не выбрана.");
                StatusTextBlock.Text = "Выберите дату.";
                return;
            }

            if (!settings.AllowPastDates && date.Date < DateTime.Today)
            {
                SupportLogger.Warning("Бронирование отклонено: выбрана прошедшая дата.");
                StatusTextBlock.Text = "Нельзя бронировать на прошедшую дату.";
                return;
            }

            TimeSpan startTime;
            TimeSpan endTime;
            if (!TimeSpan.TryParse(StartTimeTextBox.Text, out startTime) ||
                !TimeSpan.TryParse(EndTimeTextBox.Text, out endTime))
            {
                SupportLogger.Warning("Бронирование отклонено: неверный формат времени.");
                StatusTextBlock.Text = "Введите время в формате ЧЧ:ММ.";
                return;
            }

            if (startTime < TimeSpan.Zero || endTime > TimeSpan.FromDays(1) ||
                startTime >= endTime)
            {
                SupportLogger.Warning("Бронирование отклонено: некорректный интервал времени.");
                StatusTextBlock.Text = "Проверьте время начала и окончания.";
                return;
            }

            TimeSpan workStart;
            TimeSpan workEnd;
            if (!TimeSpan.TryParse(settings.WorkDayStart, out workStart) ||
                !TimeSpan.TryParse(settings.WorkDayEnd, out workEnd) ||
                startTime < workStart || endTime > workEnd)
            {
                SupportLogger.Warning("Бронирование отклонено: время вне рабочего интервала.");
                StatusTextBlock.Text = "Бронирование разрешено с " + settings.WorkDayStart +
                    " до " + settings.WorkDayEnd + ".";
                return;
            }

            if ((endTime - startTime).TotalMinutes < settings.MinBookingMinutes)
            {
                SupportLogger.Warning("Бронирование отклонено: длительность меньше минимальной.");
                StatusTextBlock.Text = "Минимальная длительность бронирования — " +
                    settings.MinBookingMinutes + " мин.";
                return;
            }

            if ((endTime - startTime).TotalHours > settings.MaxBookingHours)
            {
                SupportLogger.Warning("Бронирование отклонено: превышена максимальная длительность.");
                StatusTextBlock.Text = "Максимальная длительность — " +
                    settings.MaxBookingHours + " ч.";
                return;
            }

            if (!room.IsAvailable && !settings.AllowUnavailableRooms)
            {
                SupportLogger.Warning("Бронирование отклонено: аудитория недоступна. RoomId=" + room.Id);
                StatusTextBlock.Text = "Выбранная аудитория недоступна.";
                return;
            }

            Booking booking = new Booking
            {
                UserId = user.Id,
                RoomId = room.Id,
                Date = date,
                StartTime = startTime,
                EndTime = endTime
            };

            try
            {
                bool added = bookingService.AddBooking(booking);
                if (!added)
                {
                    SupportLogger.Warning("Бронирование отклонено: обнаружено пересечение.");
                    StatusTextBlock.Text = "На это время аудитория уже забронирована.";
                    return;
                }

                SupportLogger.Info("Бронирование успешно создано. UserId=" +
                    user.Id + "; RoomId=" + room.Id);
                StatusTextBlock.Text = "Бронирование создано.";
                RefreshBookings();
            }
            catch (Exception ex)
            {
                SupportLogger.Error("Непредвиденная ошибка при создании бронирования.", ex);
                StatusTextBlock.Text = "Не удалось выполнить операцию. Обратитесь в поддержку.";
            }
        }

        private void SupportButton_Click(object sender, RoutedEventArgs e)
        {
            SupportRequestWindow window = new SupportRequestWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void RefreshBookings()
        {
            var rooms = roomService.GetRooms();
            var users = userService.GetUsers();

            var items = bookingService.GetBookings()
                .Select(x =>
                {
                    User user = users.FirstOrDefault(u => u.Id == x.UserId);
                    Room room = rooms.FirstOrDefault(r => r.Id == x.RoomId);

                    return string.Format("{0:dd.MM.yyyy} | {1:hh\\:mm}-{2:hh\\:mm} | {3} | {4}",
                        x.Date, x.StartTime, x.EndTime,
                        room == null ? "Аудитория неизвестна" : room.Number,
                        user == null ? "Пользователь неизвестен" : user.Name);
                })
                .ToList();

            BookingsListBox.ItemsSource = items;
        }
    }
}
