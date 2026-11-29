using System;
using System.Data;

namespace Бронирование_столов
{
    // Общая логика бронирования
    public static class Бронь
    {
        // В Access время хранится как дата 30.12.1899 + время
        private static readonly DateTime НачалоОтсчёта = new DateTime(1899, 12, 30);

        public static DateTime Время(TimeSpan t)
        {
            return НачалоОтсчёта + t;
        }

        // Свободен ли стол в это время (отменённые брони не считаются)
        public static bool Свободен(int кодСтола, DateTime дата, TimeSpan с, TimeSpan по)
        {
            DataTable dt = База.Таблица(
                "SELECT время_начала, время_конца FROM бронь " +
                "WHERE Код_стола = ? AND дата_брони = ? AND статус <> 'Отменена'",
                кодСтола, дата.Date);

            foreach (DataRow r in dt.Rows)
            {
                TimeSpan s = Convert.ToDateTime(r["время_начала"]).TimeOfDay;
                TimeSpan e = Convert.ToDateTime(r["время_конца"]).TimeOfDay;
                if (s < по && e > с) return false;   // интервалы пересекаются
            }
            return true;
        }

        public static void Создать(int кодСтола, int кодКлиента, int кодСотрудника, DateTime дата,
                                   TimeSpan с, TimeSpan по, int гостей, string комментарий)
        {
            База.Выполнить(
                "INSERT INTO бронь (Код_стола, Код_клиента, Код_сотрудника, дата_брони, " +
                "время_начала, время_конца, количество_гостей, статус, комментарий) " +
                "VALUES (?, ?, ?, ?, ?, ?, ?, 'Подтверждена', ?)",
                кодСтола, кодКлиента, кодСотрудника, дата.Date, Время(с), Время(по), гостей,
                string.IsNullOrWhiteSpace(комментарий) ? (object)DBNull.Value : комментарий);
        }
    }
}
