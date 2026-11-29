namespace Бронирование_столов
{
    partial class Регистрация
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPass2 = new System.Windows.Forms.Label();
            this.txtPass2 = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Text = "ФИО";
            this.lblName.Location = new System.Drawing.Point(15, 18);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            this.Controls.Add(this.lblName);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(140, 15);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(185, 20);
            this.txtName.TabIndex = 1;
            this.Controls.Add(this.txtName);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Text = "Телефон (цифры)";
            this.lblPhone.Location = new System.Drawing.Point(15, 50);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 2;
            this.Controls.Add(this.lblPhone);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(140, 47);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(185, 20);
            this.txtPhone.TabIndex = 3;
            this.Controls.Add(this.txtPhone);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Text = "Почта";
            this.lblEmail.Location = new System.Drawing.Point(15, 82);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 4;
            this.Controls.Add(this.lblEmail);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(140, 79);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(185, 20);
            this.txtEmail.TabIndex = 5;
            this.Controls.Add(this.txtEmail);
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Text = "Пароль";
            this.lblPass.Location = new System.Drawing.Point(15, 114);
            this.lblPass.Name = "lblPass";
            this.lblPass.TabIndex = 6;
            this.Controls.Add(this.lblPass);
            // 
            // txtPass
            // 
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Location = new System.Drawing.Point(140, 111);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(185, 20);
            this.txtPass.TabIndex = 7;
            this.Controls.Add(this.txtPass);
            // 
            // lblPass2
            // 
            this.lblPass2.AutoSize = true;
            this.lblPass2.Text = "Повтор пароля";
            this.lblPass2.Location = new System.Drawing.Point(15, 146);
            this.lblPass2.Name = "lblPass2";
            this.lblPass2.TabIndex = 8;
            this.Controls.Add(this.lblPass2);
            // 
            // txtPass2
            // 
            this.txtPass2.UseSystemPasswordChar = true;
            this.txtPass2.Location = new System.Drawing.Point(140, 143);
            this.txtPass2.Name = "txtPass2";
            this.txtPass2.Size = new System.Drawing.Size(185, 20);
            this.txtPass2.TabIndex = 9;
            this.Controls.Add(this.txtPass2);
            // 
            // btnOk
            // 
            this.btnOk.Text = "Зарегистрироваться";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Location = new System.Drawing.Point(125, 187);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(120, 28);
            this.btnOk.TabIndex = 10;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.Controls.Add(this.btnOk);
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Location = new System.Drawing.Point(255, 187);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 28);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.Controls.Add(this.btnCancel);
            // 
            // Регистрация
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnOk;
            this.ClientSize = new System.Drawing.Size(340, 230);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Регистрация";
            this.Name = "Регистрация";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblPass2;
        private System.Windows.Forms.TextBox txtPass2;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
