using System;
using System.Data;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Главная : Form
    {
        public Главная()
        {
            InitializeComponent();

            this.lblUser.Text = Сессия.ЭтоАдмин
                ? "Вы вошли как администратор"
                : "Вы вошли как: " + Сессия.ФИО;
            this.Text = "Ресторан — бронирование столов";

            // обычному клиенту доступны только брони (свои) и столы
            if (!Сессия.ЭтоАдмин)
            {
                this.tabs.TabPages.Remove(this.pageHalls);
                this.tabs.TabPages.Remove(this.pageClients);
                this.tabs.TabPages.Remove(this.pageStaff);
                this.btnComplete.Visible = false;
                this.btnAdd.Visible = false;
            }

            ОбновитьВсё();
        }

        private void ОбновитьВсё()
        {
            try
            {
                ЗагрузитьБрони();
                ЗагрузитьСтолы();
                if (Сессия.ЭтоАдмин)
                {
                    ЗагрузитьЗалы();
                    ЗагрузитьКлиентов();
                    ЗагрузитьСотрудников();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ЗагрузитьБрони()
        {
            string sql =
                "SELECT бронь.Код_брони, бронь.дата_брони AS Дата, " +
                "бронь.время_начала AS Начало, бронь.время_конца AS Конец, " +
                "столы.номер_стола AS Стол, клиент.ФИО AS Клиент, " +
                "бронь.количество_гостей AS Гостей, бронь.статус AS Статус, бронь.комментарий AS Комментарий " +
                "FROM (бронь INNER JOIN столы ON бронь.Код_стола = столы.Код_стола) " +
                "INNER JOIN клиент ON бронь.Код_клиента = клиент.Код_клиента ";

            DataTable dt;
            if (Сессия.ЭтоАдмин)
                dt = База.Таблица(sql + "ORDER BY бронь.дата_брони DESC, бронь.время_начала");
            else
                dt = База.Таблица(sql + "WHERE бронь.Код_клиента = ? ORDER BY бронь.дата_брони DESC, бронь.время_начала",
                    Сессия.ID_Клиента);

            this.gridBookings.DataSource = dt;
            this.gridBookings.Columns["Код_брони"].Visible = false;
            this.gridBookings.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy";
            this.gridBookings.Columns["Начало"].DefaultCellStyle.Format = "HH:mm";
            this.gridBookings.Columns["Конец"].DefaultCellStyle.Format = "HH:mm";
            // у клиента в списке только его брони, столбец с именем не нужен
            this.gridBookings.Columns["Клиент"].Visible = Сессия.ЭтоАдмин;
        }

        private void ЗагрузитьСтолы()
        {
            DataTable dt = База.Таблица(
                "SELECT столы.Код_стола, столы.номер_стола AS Номер, зал.название AS Зал, " +
                "столы.вместимость AS Вместимость, столы.статус AS Статус " +
                "FROM столы INNER JOIN зал ON столы.Код_зала = зал.Код_зала ORDER BY столы.номер_стола");
            this.gridTables.DataSource = dt;
            this.gridTables.Columns["Код_стола"].Visible = false;
        }

        private void ЗагрузитьЗалы()
        {
            this.gridHalls.DataSource = База.Таблица("SELECT Код_зала, название AS Название FROM зал ORDER BY Код_зала");
            this.gridHalls.Columns["Код_зала"].Visible = false;
        }

        private void ЗагрузитьКлиентов()
        {
            this.gridClients.DataSource = База.Таблица("SELECT Код_клиента, ФИО, телефон AS Телефон, email AS Почта FROM клиент ORDER BY ФИО");
            this.gridClients.Columns["Код_клиента"].Visible = false;
        }

        private void ЗагрузитьСотрудников()
        {
            this.gridStaff.DataSource = База.Таблица("SELECT Код_сотрудника, ФИО, должность AS Должность, телефон AS Телефон FROM сотрудники ORDER BY Код_сотрудника");
            this.gridStaff.Columns["Код_сотрудника"].Visible = false;
        }

        // ---------- кнопки ----------

        private void btnBook_Click(object sender, EventArgs e)
        {
            using (Бронирование f = new Бронирование())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    ОбновитьВсё();
                    this.tabs.SelectedTab = this.pageBookings;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ИзменитьСтатус("Отменена", "Отменить выбранную бронь?");
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            ИзменитьСтатус("Завершена", "Отметить выбранную бронь как завершённую?");
        }

        private void ИзменитьСтатус(string новыйСтатус, string вопрос)
        {
            try
            {
                DataRowView строка = this.gridBookings.CurrentRow == null ? null : this.gridBookings.CurrentRow.DataBoundItem as DataRowView;
                if (строка == null)
                {
                    MessageBox.Show("Выберите бронь на вкладке «Брони».", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.Equals(Convert.ToString(строка["Статус"]).Trim(), "Подтверждена", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Изменить можно только подтверждённую бронь.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show(вопрос, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int код = Convert.ToInt32(строка["Код_брони"]);
                if (Сессия.ЭтоАдмин)
                    База.Выполнить("UPDATE бронь SET статус = ? WHERE Код_брони = ?", новыйСтатус, код);
                else
                    База.Выполнить("UPDATE бронь SET статус = ? WHERE Код_брони = ? AND Код_клиента = ?", новыйСтатус, код, Сессия.ID_Клиента);

                ЗагрузитьБрони();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form форма = null;
            if (this.tabs.SelectedTab == this.pageHalls) форма = new Залы();
            else if (this.tabs.SelectedTab == this.pageTables) форма = new Столы();
            else if (this.tabs.SelectedTab == this.pageStaff) форма = new Сотрудники();
            else if (this.tabs.SelectedTab == this.pageBookings) форма = new Бронирование();
            else
            {
                MessageBox.Show("Клиенты добавляются через форму регистрации при входе.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (форма)
            {
                if (форма.ShowDialog() == DialogResult.OK) ОбновитьВсё();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ОбновитьВсё();
        }
    }
}
