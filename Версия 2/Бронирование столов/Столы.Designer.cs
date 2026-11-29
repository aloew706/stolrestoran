namespace Бронирование_столов
{
    partial class Столы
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
            this.lblNumber = new System.Windows.Forms.Label();
            this.nudNumber = new System.Windows.Forms.NumericUpDown();
            this.lblHall = new System.Windows.Forms.Label();
            this.cbHall = new System.Windows.Forms.ComboBox();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.nudCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Text = "Номер стола";
            this.lblNumber.Location = new System.Drawing.Point(15, 18);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.TabIndex = 0;
            this.Controls.Add(this.lblNumber);
            // 
            // nudNumber
            // 
            this.nudNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNumber.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNumber.Location = new System.Drawing.Point(110, 15);
            this.nudNumber.Name = "nudNumber";
            this.nudNumber.Size = new System.Drawing.Size(80, 20);
            this.nudNumber.TabIndex = 1;
            this.Controls.Add(this.nudNumber);
            // 
            // lblHall
            // 
            this.lblHall.AutoSize = true;
            this.lblHall.Text = "Зал";
            this.lblHall.Location = new System.Drawing.Point(15, 48);
            this.lblHall.Name = "lblHall";
            this.lblHall.TabIndex = 2;
            this.Controls.Add(this.lblHall);
            // 
            // cbHall
            // 
            this.cbHall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHall.FormattingEnabled = true;
            this.cbHall.Location = new System.Drawing.Point(110, 45);
            this.cbHall.Name = "cbHall";
            this.cbHall.Size = new System.Drawing.Size(200, 21);
            this.cbHall.TabIndex = 3;
            this.Controls.Add(this.cbHall);
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Text = "Вместимость";
            this.lblCapacity.Location = new System.Drawing.Point(15, 78);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.TabIndex = 4;
            this.Controls.Add(this.lblCapacity);
            // 
            // nudCapacity
            // 
            this.nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCapacity.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudCapacity.Value = new decimal(new int[] { 4, 0, 0, 0 });
            this.nudCapacity.Location = new System.Drawing.Point(110, 75);
            this.nudCapacity.Name = "nudCapacity";
            this.nudCapacity.Size = new System.Drawing.Size(80, 20);
            this.nudCapacity.TabIndex = 5;
            this.Controls.Add(this.nudCapacity);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Text = "Статус";
            this.lblStatus.Location = new System.Drawing.Point(15, 108);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 6;
            this.Controls.Add(this.lblStatus);
            // 
            // cbStatus
            // 
            this.cbStatus.Items.AddRange(new object[] { "активен", "на ремонте" });
            this.cbStatus.SelectedIndex = 0;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(110, 105);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(200, 21);
            this.cbStatus.TabIndex = 7;
            this.Controls.Add(this.cbStatus);
            // 
            // btnSave
            // 
            this.btnSave.Text = "Добавить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Location = new System.Drawing.Point(110, 145);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 28);
            this.btnSave.TabIndex = 8;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.Controls.Add(this.btnSave);
            // 
            // btnClose
            // 
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Location = new System.Drawing.Point(215, 145);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 28);
            this.btnClose.TabIndex = 9;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.Controls.Add(this.btnClose);
            // 
            // Столы
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnSave;
            this.ClientSize = new System.Drawing.Size(330, 190);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавить стол";
            this.Name = "Столы";
            ((System.ComponentModel.ISupportInitialize)(this.nudNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.NumericUpDown nudNumber;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.ComboBox cbHall;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown nudCapacity;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
