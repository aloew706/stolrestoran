using System;
using System.Data;
using System.Data.OleDb;

namespace Бронирование_столов
{
    // Работа с базой Access (стол_ресторан.accdb): подключение и запросы
    public static class База
    {
        public static string Путь
        {
            get { return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "стол_ресторан.accdb"); }
        }

        // Какой драйвер Access установлен на компьютере: сначала ищем ACE 16.0, потом ACE 12.0
        private static string _провайдер;

        public static string Провайдер
        {
            get
            {
                if (_провайдер == null)
                {
                    string найден = null;
                    try
                    {
                        DataTable список = new OleDbEnumerator().GetElements();
                        foreach (DataRow r in список.Rows)
                        {
                            string имя = Convert.ToString(r["SOURCES_NAME"]);
                            if (имя == "Microsoft.ACE.OLEDB.16.0") { найден = имя; break; }
                            if (имя == "Microsoft.ACE.OLEDB.12.0") найден = имя;
                        }
                    }
                    catch (Exception) { }
                    _провайдер = найден ?? "";
                }
                return _провайдер;
            }
        }

        public static bool ДрайверУстановлен
        {
            get { return Провайдер != ""; }
        }

        public static string СтрокаПодключения
        {
            get { return "Provider=" + (Провайдер == "" ? "Microsoft.ACE.OLEDB.12.0" : Провайдер) + ";Data Source=" + Путь; }
        }

        private static void ДобавитьПараметры(OleDbCommand cmd, object[] args)
        {
            foreach (object a in args)
            {
                OleDbParameter p = new OleDbParameter();
                p.Value = a ?? DBNull.Value;
                if (a is DateTime) p.OleDbType = OleDbType.Date;
                cmd.Parameters.Add(p);   // в OleDb параметры идут по порядку знаков "?"
            }
        }

        // SELECT -> таблица
        public static DataTable Таблица(string sql, params object[] args)
        {
            using (OleDbConnection conn = new OleDbConnection(СтрокаПодключения))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                ДобавитьПараметры(cmd, args);
                DataTable dt = new DataTable();
                new OleDbDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE
        public static int Выполнить(string sql, params object[] args)
        {
            using (OleDbConnection conn = new OleDbConnection(СтрокаПодключения))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                ДобавитьПараметры(cmd, args);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Одно значение (например, COUNT)
        public static object Значение(string sql, params object[] args)
        {
            using (OleDbConnection conn = new OleDbConnection(СтрокаПодключения))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                ДобавитьПараметры(cmd, args);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
