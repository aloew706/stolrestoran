using System;
using System.Data;
using System.Windows.Forms;

namespace Бронирование_столов
{
    public partial class Столы : Form
    {
        public Столы()
        {
            InitializeComponent();
            try
            {
                this.cbHall.DisplayMember = "название";
                this.cbHall.ValueMember = "Код_зала";
                this.cbHall.DataSource = База.Таблица("SELECT Код_зала, название FROM зал ORDER BY Код_зала");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить залы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cbHall.SelectedValue == null)
                {
                    MessageBox.Show("Выберите зал.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int номер = (int)this.nudNumber.Value;
                if (Convert.ToInt32(База.Значение("SELECT COUNT(*) FROM столы WHERE номер_стола = ?", номер)) > 0)
                {
                    MessageBox.Show("Стол с таким номером уже есть.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                База.Выполнить("INSERT INTO столы (номер_стола, Код_зала, вместимость, статус) VALUES (?, ?, ?, ?)",
                    номер, Convert.ToInt32(this.cbHall.SelectedValue), (int)this.nudCapacity.Value, this.cbStatus.Text);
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
