namespace Бронирование_столов
{
    partial class Главная
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTable = new System.Windows.Forms.Label();
            this.cbTable = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblGuests = new System.Windows.Forms.Label();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.lblGrid = new System.Windows.Forms.Label();
            this.gridBookings = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Text = "Стол";
            this.lblTable.Location = new System.Drawing.Point(20, 18);
            this.lblTable.Name = "lblTable";
            this.lblTable.TabIndex = 0;
            this.Controls.Add(this.lblTable);
            // 
            // cbTable
            // 
            this.cbTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTable.FormattingEnabled = true;
            this.cbTable.Location = new System.Drawing.Point(160, 15);
            this.cbTable.Name = "cbTable";
            this.cbTable.Size = new System.Drawing.Size(360, 21);
            this.cbTable.TabIndex = 1;
            this.Controls.Add(this.cbTable);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Text = "Дата";
            this.lblDate.Location = new System.Drawing.Point(20, 51);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 2;
            this.Controls.Add(this.lblDate);
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(160, 48);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(120, 20);
            this.dtpDate.TabIndex = 3;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            this.Controls.Add(this.dtpDate);
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Text = "Время с";
            this.lblStart.Location = new System.Drawing.Point(20, 84);
            this.lblStart.Name = "lblStart";
            this.lblStart.TabIndex = 4;
            this.Controls.Add(this.lblStart);
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStart.ShowUpDown = true;
            this.dtpStart.Value = new System.DateTime(2026, 1, 1, 18, 0, 0, 0);
            this.dtpStart.Location = new System.Drawing.Point(160, 81);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(80, 20);
            this.dtpStart.TabIndex = 5;
            this.Controls.Add(this.dtpStart);
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Text = "Время до";
            this.lblEnd.Location = new System.Drawing.Point(20, 117);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.TabIndex = 6;
            this.Controls.Add(this.lblEnd);
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEnd.ShowUpDown = true;
            this.dtpEnd.Value = new System.DateTime(2026, 1, 1, 20, 0, 0, 0);
            this.dtpEnd.Location = new System.Drawing.Point(160, 114);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(80, 20);
            this.dtpEnd.TabIndex = 7;
            this.Controls.Add(this.dtpEnd);
            // 
            // lblGuests
            // 
            this.lblGuests.AutoSize = true;
            this.lblGuests.Text = "Гостей";
            this.lblGuests.Location = new System.Drawing.Point(20, 150);
            this.lblGuests.Name = "lblGuests";
            this.lblGuests.TabIndex = 8;
            this.Controls.Add(this.lblGuests);
            // 
            // nudGuests
            // 
            this.nudGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudGuests.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudGuests.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.nudGuests.Location = new System.Drawing.Point(160, 147);
            this.nudGuests.Name = "nudGuests";
            this.nudGuests.Size = new System.Drawing.Size(80, 20);
            this.nudGuests.TabIndex = 9;
            this.Controls.Add(this.nudGuests);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Text = "Ваше имя";
            this.lblName.Location = new System.Drawing.Point(20, 183);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 10;
            this.Controls.Add(this.lblName);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(160, 180);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(360, 20);
            this.txtName.TabIndex = 11;
            this.Controls.Add(this.txtName);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Text = "Телефон (цифры)";
            this.lblPhone.Location = new System.Drawing.Point(20, 216);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 12;
            this.Controls.Add(this.lblPhone);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(160, 213);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(360, 20);
            this.txtPhone.TabIndex = 13;
            this.Controls.Add(this.txtPhone);
            // 
            // btnBook
            // 
            this.btnBook.Text = "Забронировать";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Location = new System.Drawing.Point(160, 255);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(160, 30);
            this.btnBook.TabIndex = 14;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            this.Controls.Add(this.btnBook);
            // 
            // lblGrid
            // 
            this.lblGrid.AutoSize = true;
            this.lblGrid.Text = "Брони на выбранную дату:";
            this.lblGrid.Location = new System.Drawing.Point(20, 300);
            this.lblGrid.Name = "lblGrid";
            this.lblGrid.TabIndex = 15;
            this.Controls.Add(this.lblGrid);
            // 
            // gridBookings
            // 
            this.gridBookings.AllowUserToAddRows = false;
            this.gridBookings.AllowUserToDeleteRows = false;
            this.gridBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBookings.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridBookings.MultiSelect = false;
            this.gridBookings.ReadOnly = true;
            this.gridBookings.RowHeadersVisible = false;
            this.gridBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridBookings.Location = new System.Drawing.Point(20, 319);
            this.gridBookings.Name = "gridBookings";
            this.gridBookings.Size = new System.Drawing.Size(500, 236);
            this.gridBookings.TabIndex = 16;
            this.Controls.Add(this.gridBookings);
            // 
            // Главная
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 570);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ресторан — бронирование стола";
            this.Name = "Главная";
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.ComboBox cbTable;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label lblGrid;
        private System.Windows.Forms.DataGridView gridBookings;
    }
}
