using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Бронирование : Form
    {
        public Бронирование()
        {
            InitializeComponent();
            this.dtpDate.MinDate = DateTime.Today;   // нельзя бронировать на прошедшие даты

            try { ЗагрузитьСписки(); }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- выпадающие списки ----------
        private void ЗагрузитьСписки()
        {
            // клиент: администратор выбирает любого, клиент видит только себя
            DataTable клиенты;
            if (Сессия.ЭтоАдмин)
                клиенты = База.Таблица("SELECT Код_клиента, ФИО FROM клиент ORDER BY ФИО");
            else
                клиенты = База.Таблица("SELECT Код_клиента, ФИО FROM клиент WHERE Код_клиента = ?", Сессия.ID_Клиента);
            this.cbClient.DisplayMember = "ФИО";
            this.cbClient.ValueMember = "Код_клиента";
            this.cbClient.DataSource = клиенты;
            this.cbClient.Enabled = Сессия.ЭтоАдмин;

            // залы + пункт «Все залы» первым
            DataTable залы = База.Таблица("SELECT Код_зала, название FROM зал ORDER BY Код_зала");
            DataRow все = залы.NewRow();
            все[0] = 0;
            все[1] = "Все залы";
            залы.Rows.InsertAt(все, 0);
            this.cbHall.DisplayMember = "название";
            this.cbHall.ValueMember = "Код_зала";
            this.cbHall.DataSource = залы;

            DataTable сотрудники = База.Таблица("SELECT Код_сотрудника, ФИО & ' (' & должность & ')' AS Имя FROM сотрудники ORDER BY Код_сотрудника");
            this.cbEmployee.DisplayMember = "Имя";
            this.cbEmployee.ValueMember = "Код_сотрудника";
            this.cbEmployee.DataSource = сотрудники;
        }

        // при смене даты, времени, гостей или зала старый список свободных столов сбрасываем
        private void ResetFree(object sender, EventArgs e)
        {
            this.gridFree.DataSource = null;
            this.lblFound.Text = "";
            this.btnBook.Enabled = false;
        }

        private void gridFree_SelectionChanged(object sender, EventArgs e)
        {
            this.btnBook.Enabled = this.gridFree.CurrentRow != null && this.gridFree.Rows.Count > 0;
        }

        // ---------- поиск свободных столов ----------
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime дата = this.dtpDate.Value.Date;
                TimeSpan с = this.dtpStart.Value.TimeOfDay;
                TimeSpan по = this.dtpEnd.Value.TimeOfDay;
                if (по <= с)
                {
                    MessageBox.Show("Время окончания должно быть позже времени начала.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql =
                    "SELECT столы.Код_стола, столы.номер_стола AS Стол, зал.название AS Зал, столы.вместимость AS Мест " +
                    "FROM столы INNER JOIN зал ON столы.Код_зала = зал.Код_зала " +
                    "WHERE столы.статус = 'активен' AND столы.вместимость >= ?";
                List<object> параметры = new List<object>();
                параметры.Add((int)this.nudGuests.Value);

                if (this.cbHall.SelectedIndex > 0)
                {
                    sql += " AND столы.Код_зала = ?";
                    параметры.Add(Convert.ToInt32(this.cbHall.SelectedValue));
                }
                sql += " ORDER BY столы.вместимость, столы.номер_стола";

                DataTable dt = База.Таблица(sql, параметры.ToArray());

                // убираем занятые на это время
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    if (!Бронь.Свободен(Convert.ToInt32(dt.Rows[i]["Код_стола"]), дата, с, по))
                        dt.Rows.RemoveAt(i);
                }

                this.gridFree.DataSource = dt;
                this.gridFree.Columns["Код_стола"].Visible = false;
                this.lblFound.Text = dt.Rows.Count > 0
                    ? "Свободных столов: " + dt.Rows.Count + ". Выберите стол в списке."
                    : "Свободных столов на это время нет.";
                this.btnBook.Enabled = dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- бронирование ----------
        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView строка = this.gridFree.CurrentRow == null ? null : this.gridFree.CurrentRow.DataBoundItem as DataRowView;
                if (строка == null)
                {
                    MessageBox.Show("Сначала найдите и выберите стол.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (this.cbClient.SelectedValue == null || this.cbEmployee.SelectedValue == null)
                {
                    MessageBox.Show("Выберите клиента и сотрудника.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int кодСтола = Convert.ToInt32(строка["Код_стола"]);
                DateTime дата = this.dtpDate.Value.Date;
                TimeSpan с = this.dtpStart.Value.TimeOfDay;
                TimeSpan по = this.dtpEnd.Value.TimeOfDay;

                // пока выбирали, стол мог занять кто-то другой
                if (!Бронь.Свободен(кодСтола, дата, с, по))
                {
                    MessageBox.Show("Этот стол только что заняли. Выполните поиск ещё раз.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnFind_Click(sender, e);
                    return;
                }

                List<string> части = new List<string>();
                if (this.cbOccasion.SelectedIndex > 0) части.Add(this.cbOccasion.Text);
                if (this.chkChild.Checked) части.Add("Детский стул");
                if (this.chkWindow.Checked) части.Add("У окна");
                if (this.txtComment.Text.Trim() != "") части.Add(this.txtComment.Text.Trim());

                Бронь.Создать(кодСтола, Convert.ToInt32(this.cbClient.SelectedValue),
                    Convert.ToInt32(this.cbEmployee.SelectedValue), дата, с, по,
                    (int)this.nudGuests.Value, string.Join("; ", части));

                MessageBox.Show("Стол забронирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
