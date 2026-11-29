using System;
using System.Linq;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Сотрудники : Form
    {
        public Сотрудники()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string фио = this.txtName.Text.Trim();
                string должность = this.txtPosition.Text.Trim();
                string телефон = this.txtPhone.Text.Trim();
                if (фио == "" || должность == "")
                {
                    MessageBox.Show("Заполните ФИО и должность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!фио.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                {
                    MessageBox.Show("ФИО должно содержать только буквы, пробелы и дефис.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (телефон != "" && !телефон.All(char.IsDigit))
                {
                    MessageBox.Show("Номер телефона должен содержать только цифры.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                База.Выполнить("INSERT INTO сотрудники (ФИО, должность, телефон) VALUES (?, ?, ?)",
                    фио, должность, телефон == "" ? (object)DBNull.Value : телефон);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
