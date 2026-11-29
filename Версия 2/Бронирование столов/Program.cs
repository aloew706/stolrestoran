using System;
using System.Windows.Forms;

namespace Бронирование_столов
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!База.ДрайверУстановлен)
            {
                MessageBox.Show(
                    "Не найден драйвер для работы с базой Access (Microsoft.ACE.OLEDB).\n\n" +
                    "Установите «Microsoft Access Database Engine 2016 Redistributable» — " +
                    (Environment.Is64BitProcess ? "64-разрядную версию (AccessDatabaseEngine_X64.exe)" : "32-разрядную версию (AccessDatabaseEngine.exe)") +
                    " — и запустите программу снова.",
                    "Нет драйвера Access", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            База.Подготовить();
            using (Вход вход = new Вход())
            {
                if (вход.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new Главная());
        }
    }
}
