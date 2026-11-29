using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Главная : Form
    {
        public Главная()
        {
            InitializeComponent();
            this.dtpDate.MinDate = DateTime.Today;   // нельзя бронировать на прошедшие даты

            try
            {
                ЗагрузитьСтолы();
                ЗагрузитьБрони();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ЗагрузитьСтолы()
        {
            DataTable dt = База.Таблица(
                "SELECT столы.Код_стола, столы.номер_стола, столы.вместимость, зал.название " +
                "FROM столы INNER JOIN зал ON столы.Код_зала = зал.Код_зала " +
                "WHERE столы.статус = 'активен' ORDER BY столы.номер_стола");

            dt.Columns.Add("Текст", typeof(string));
            foreach (DataRow r in dt.Rows)
                r["Текст"] = "Стол " + r["номер_стола"] + " — " + r["название"] + ", мест: " + r["вместимость"];

            this.cbTable.DisplayMember = "Текст";
            this.cbTable.ValueMember = "Код_стола";
            this.cbTable.DataSource = dt;
        }

        private void ЗагрузитьБрони()
        {
            DataTable dt = База.Таблица(
                "SELECT столы.номер_стола AS Стол, клиент.ФИО AS Клиент, " +
                "бронь.время_начала AS Начало, бронь.время_конца AS Конец, " +
                "бронь.количество_гостей AS Гостей, бронь.статус AS Статус " +
                "FROM (бронь INNER JOIN столы ON бронь.Код_стола = столы.Код_стола) " +
                "INNER JOIN клиент ON бронь.Код_клиента = клиент.Код_клиента " +
                "WHERE бронь.дата_брони = ? ORDER BY бронь.время_начала",
                this.dtpDate.Value.Date);

            this.gridBookings.DataSource = dt;
            this.gridBookings.Columns["Начало"].DefaultCellStyle.Format = "HH:mm";
            this.gridBookings.Columns["Конец"].DefaultCellStyle.Format = "HH:mm";
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            try { ЗагрузитьБрони(); }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView стол = this.cbTable.SelectedItem as DataRowView;
                if (стол == null)
                {
                    MessageBox.Show("Выберите стол.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string фио = this.txtName.Text.Trim();
                string телефон = this.txtPhone.Text.Trim();
                if (фио == "" || телефон == "")
                {
                    MessageBox.Show("Введите имя и телефон.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!фио.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                {
                    MessageBox.Show("Имя должно содержать только буквы, пробелы и дефис.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!телефон.All(char.IsDigit))
                {
                    MessageBox.Show("Номер телефона должен содержать только цифры.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime дата = this.dtpDate.Value.Date;
                TimeSpan с = this.dtpStart.Value.TimeOfDay;
                TimeSpan по = this.dtpEnd.Value.TimeOfDay;
                int гостей = (int)this.nudGuests.Value;
                int кодСтола = Convert.ToInt32(стол["Код_стола"]);

                if (по <= с)
                {
                    MessageBox.Show("Время окончания должно быть позже времени начала.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (гостей > Convert.ToInt32(стол["вместимость"]))
                {
                    MessageBox.Show("Гостей больше, чем мест за этим столом.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!Бронь.Свободен(кодСтола, дата, с, по))
                {
                    MessageBox.Show("Этот стол уже занят на выбранное время.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int кодКлиента = Бронь.НайтиИлиСоздатьКлиента(фио, телефон);
                Бронь.Создать(кодСтола, кодКлиента, Бронь.СотрудникПоУмолчанию(), дата, с, по, гостей);

                MessageBox.Show("Стол забронирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ЗагрузитьБрони();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
