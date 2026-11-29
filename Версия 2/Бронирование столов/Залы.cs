using System;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Залы : Form
    {
        public Залы()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string название = this.txtName.Text.Trim();
                if (название == "")
                {
                    MessageBox.Show("Введите название зала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                База.Выполнить("INSERT INTO зал (название) VALUES (?)", название);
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
