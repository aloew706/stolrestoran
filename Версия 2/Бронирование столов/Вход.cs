using System;
using System.Data;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Вход : Form
    {
        public Вход()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string почта = this.txtLogin.Text.Trim();
            string пароль = this.txtPass.Text;

            if (почта == "" || пароль == "")
            {
                MessageBox.Show("Введите почту и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Вход для администратора
            if (почта == "admin" && пароль == "1234")
            {
                Сессия.ЭтоАдмин = true;
                Сессия.ID_Клиента = 0;
                Сессия.ФИО = "Администратор";
                this.DialogResult = DialogResult.OK;
                return;
            }

            try
            {
                DataTable dt = База.Таблица("SELECT Код_клиента, ФИО, пароль FROM клиент WHERE email = ?", почта);
                foreach (DataRow r in dt.Rows)
                {
                    int код = Convert.ToInt32(r["Код_клиента"]);
                    string фио = Convert.ToString(r["ФИО"]);
                    string сохранённый = Convert.ToString(r["пароль"]);

                    // клиент уже был в базе, а пароля у него ещё нет - даём задать пароль при первом входе
                    if (сохранённый == "")
                    {
                        if (MessageBox.Show("У клиента «" + фио + "» ещё не задан пароль.\nУстановить введённый пароль?",
                                "Первый вход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;
                        База.Выполнить("UPDATE клиент SET пароль = ? WHERE Код_клиента = ?", пароль, код);
                        сохранённый = пароль;
                    }

                    if (сохранённый == пароль)
                    {
                        Сессия.ЭтоАдмин = false;
                        Сессия.ID_Клиента = код;
                        Сессия.ФИО = фио;
                        this.DialogResult = DialogResult.OK;
                        return;
                    }
                }
                MessageBox.Show("Неверная почта или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при входе: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (Регистрация f = new Регистрация())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    this.txtLogin.Text = f.Почта;
                    this.txtPass.Clear();
                    this.txtPass.Focus();
                }
            }
        }
    }
}
