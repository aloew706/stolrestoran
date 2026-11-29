namespace Бронирование_столов
{
    partial class Бронирование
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
            this.lblClient = new System.Windows.Forms.Label();
            this.cbClient = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblGuests = new System.Windows.Forms.Label();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.lblHall = new System.Windows.Forms.Label();
            this.cbHall = new System.Windows.Forms.ComboBox();
            this.lblOccasion = new System.Windows.Forms.Label();
            this.cbOccasion = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.cbEmployee = new System.Windows.Forms.ComboBox();
            this.chkChild = new System.Windows.Forms.CheckBox();
            this.chkWindow = new System.Windows.Forms.CheckBox();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblFound = new System.Windows.Forms.Label();
            this.gridFree = new System.Windows.Forms.DataGridView();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridFree)).BeginInit();
            this.SuspendLayout();
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Text = "Клиент";
            this.lblClient.Location = new System.Drawing.Point(20, 18);
            this.lblClient.Name = "lblClient";
            this.lblClient.TabIndex = 0;
            this.Controls.Add(this.lblClient);
            // 
            // cbClient
            // 
            this.cbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClient.FormattingEnabled = true;
            this.cbClient.Location = new System.Drawing.Point(160, 15);
            this.cbClient.Name = "cbClient";
            this.cbClient.Size = new System.Drawing.Size(360, 21);
            this.cbClient.TabIndex = 1;
            this.Controls.Add(this.cbClient);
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
            this.dtpDate.ValueChanged += new System.EventHandler(this.ResetFree);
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
            this.dtpStart.ValueChanged += new System.EventHandler(this.ResetFree);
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
            this.dtpEnd.ValueChanged += new System.EventHandler(this.ResetFree);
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
            this.nudGuests.ValueChanged += new System.EventHandler(this.ResetFree);
            this.Controls.Add(this.nudGuests);
            // 
            // lblHall
            // 
            this.lblHall.AutoSize = true;
            this.lblHall.Text = "Зал";
            this.lblHall.Location = new System.Drawing.Point(20, 183);
            this.lblHall.Name = "lblHall";
            this.lblHall.TabIndex = 10;
            this.Controls.Add(this.lblHall);
            // 
            // cbHall
            // 
            this.cbHall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHall.FormattingEnabled = true;
            this.cbHall.Location = new System.Drawing.Point(160, 180);
            this.cbHall.Name = "cbHall";
            this.cbHall.Size = new System.Drawing.Size(360, 21);
            this.cbHall.TabIndex = 11;
            this.cbHall.SelectedIndexChanged += new System.EventHandler(this.ResetFree);
            this.Controls.Add(this.cbHall);
            // 
            // lblOccasion
            // 
            this.lblOccasion.AutoSize = true;
            this.lblOccasion.Text = "Повод";
            this.lblOccasion.Location = new System.Drawing.Point(20, 216);
            this.lblOccasion.Name = "lblOccasion";
            this.lblOccasion.TabIndex = 12;
            this.Controls.Add(this.lblOccasion);
            // 
            // cbOccasion
            // 
            this.cbOccasion.Items.AddRange(new object[] { "Без повода", "День рождения", "Годовщина", "Деловая встреча", "Другое" });
            this.cbOccasion.SelectedIndex = 0;
            this.cbOccasion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOccasion.FormattingEnabled = true;
            this.cbOccasion.Location = new System.Drawing.Point(160, 213);
            this.cbOccasion.Name = "cbOccasion";
            this.cbOccasion.Size = new System.Drawing.Size(360, 21);
            this.cbOccasion.TabIndex = 13;
            this.Controls.Add(this.cbOccasion);
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Text = "Сотрудник";
            this.lblEmployee.Location = new System.Drawing.Point(20, 249);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.TabIndex = 14;
            this.Controls.Add(this.lblEmployee);
            // 
            // cbEmployee
            // 
            this.cbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmployee.FormattingEnabled = true;
            this.cbEmployee.Location = new System.Drawing.Point(160, 246);
            this.cbEmployee.Name = "cbEmployee";
            this.cbEmployee.Size = new System.Drawing.Size(360, 21);
            this.cbEmployee.TabIndex = 15;
            this.Controls.Add(this.cbEmployee);
            // 
            // chkChild
            // 
            this.chkChild.AutoSize = true;
            this.chkChild.Text = "Детский стул";
            this.chkChild.UseVisualStyleBackColor = true;
            this.chkChild.Location = new System.Drawing.Point(160, 279);
            this.chkChild.Name = "chkChild";
            this.chkChild.TabIndex = 16;
            this.Controls.Add(this.chkChild);
            // 
            // chkWindow
            // 
            this.chkWindow.AutoSize = true;
            this.chkWindow.Text = "Стол у окна";
            this.chkWindow.UseVisualStyleBackColor = true;
            this.chkWindow.Location = new System.Drawing.Point(300, 279);
            this.chkWindow.Name = "chkWindow";
            this.chkWindow.TabIndex = 17;
            this.Controls.Add(this.chkWindow);
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Text = "Пожелания";
            this.lblComment.Location = new System.Drawing.Point(20, 310);
            this.lblComment.Name = "lblComment";
            this.lblComment.TabIndex = 18;
            this.Controls.Add(this.lblComment);
            // 
            // txtComment
            // 
            this.txtComment.Location = new System.Drawing.Point(160, 307);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(360, 20);
            this.txtComment.TabIndex = 19;
            this.Controls.Add(this.txtComment);
            // 
            // btnFind
            // 
            this.btnFind.Text = "Найти свободные столы";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Location = new System.Drawing.Point(160, 343);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(170, 28);
            this.btnFind.TabIndex = 20;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            this.Controls.Add(this.btnFind);
            // 
            // lblFound
            // 
            this.lblFound.AutoSize = true;
            this.lblFound.Location = new System.Drawing.Point(20, 379);
            this.lblFound.Name = "lblFound";
            this.lblFound.TabIndex = 21;
            this.Controls.Add(this.lblFound);
            // 
            // gridFree
            // 
            this.gridFree.AllowUserToAddRows = false;
            this.gridFree.AllowUserToDeleteRows = false;
            this.gridFree.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridFree.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridFree.MultiSelect = false;
            this.gridFree.ReadOnly = true;
            this.gridFree.RowHeadersVisible = false;
            this.gridFree.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridFree.Location = new System.Drawing.Point(20, 399);
            this.gridFree.Name = "gridFree";
            this.gridFree.Size = new System.Drawing.Size(500, 120);
            this.gridFree.TabIndex = 22;
            this.gridFree.SelectionChanged += new System.EventHandler(this.gridFree_SelectionChanged);
            this.Controls.Add(this.gridFree);
            // 
            // btnBook
            // 
            this.btnBook.Text = "Забронировать выбранный стол";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Enabled = false;
            this.btnBook.Location = new System.Drawing.Point(160, 529);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(200, 30);
            this.btnBook.TabIndex = 23;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            this.Controls.Add(this.btnBook);
            // 
            // btnClose
            // 
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Location = new System.Drawing.Point(370, 529);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 24;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.Controls.Add(this.btnClose);
            // 
            // Бронирование
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 574);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Бронирование стола";
            this.Name = "Бронирование";
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridFree)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cbClient;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.ComboBox cbHall;
        private System.Windows.Forms.Label lblOccasion;
        private System.Windows.Forms.ComboBox cbOccasion;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cbEmployee;
        private System.Windows.Forms.CheckBox chkChild;
        private System.Windows.Forms.CheckBox chkWindow;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblFound;
        private System.Windows.Forms.DataGridView gridFree;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnClose;
    }
}
