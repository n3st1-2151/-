using ClassroomBooking.Configuration;
using System;
using System.IO;
using System.Web.Script.Serialization;

namespace ClassroomBooking.Services
{
    public class ConfigService
    {
        public AppSettings Load()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            AppSettings defaults = new AppSettings();

            try
            {
                if (!File.Exists(path))
                {
                    SupportLogger.Warning("Файл appsettings.json не найден. Используются настройки по умолчанию.");
                    return defaults;
                }

                string json = File.ReadAllText(path);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                AppSettings settings = serializer.Deserialize<AppSettings>(json);

                if (settings == null)
                    return defaults;

                TimeSpan start;
                TimeSpan end;

                if (!TimeSpan.TryParse(settings.WorkDayStart, out start) ||
                    !TimeSpan.TryParse(settings.WorkDayEnd, out end) ||
                    start >= end ||
                    settings.MinBookingMinutes < 1 ||
                    settings.MaxBookingHours < 1)
                {
                    SupportLogger.Warning("Конфигурация содержит некорректные значения. Используются настройки по умолчанию.");
                    return defaults;
                }

                return settings;
            }
            catch (Exception ex)
            {
                SupportLogger.Error("Не удалось загрузить appsettings.json. Используются настройки по умолчанию.", ex);
                return defaults;
            }
        }
    }
}
