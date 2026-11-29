using System;
using System.Linq;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Регистрация : Form
    {
        public Регистрация()
        {
            InitializeComponent();
        }

        // Почта, с которой зарегистрировались (чтобы подставить её на форме входа)
        public string Почта
        {
            get { return this.txtEmail.Text.Trim(); }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                string фио = this.txtName.Text.Trim();
                string телефон = this.txtPhone.Text.Trim();
                string почта = this.txtEmail.Text.Trim();

                if (фио == "" || почта == "" || this.txtPass.Text == "")
                {
                    MessageBox.Show("Заполните ФИО, почту и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ФИО - только буквы, пробелы и дефис
                if (!фио.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                {
                    MessageBox.Show("ФИО должно содержать только буквы, пробелы и дефис.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Номер телефона - только цифры (если указан)
                if (телефон != "" && !телефон.All(char.IsDigit))
                {
                    MessageBox.Show("Номер телефона должен содержать только цифры.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Почта - должна содержать знак @
                if (!почта.Contains("@"))
                {
                    MessageBox.Show("Почта должна содержать знак @.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (this.txtPass.Text != this.txtPass2.Text)
                {
                    MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Convert.ToInt32(База.Значение("SELECT COUNT(*) FROM клиент WHERE email = ?", почта)) > 0)
                {
                    MessageBox.Show("Клиент с такой почтой уже зарегистрирован.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                База.Выполнить("INSERT INTO клиент (ФИО, email, телефон, пароль) VALUES (?, ?, ?, ?)",
                    фио, почта, телефон == "" ? (object)DBNull.Value : телефон, this.txtPass.Text);

                MessageBox.Show("Регистрация прошла успешно.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
