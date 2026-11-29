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
            this.lblUser = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.pageBookings = new System.Windows.Forms.TabPage();
            this.pageTables = new System.Windows.Forms.TabPage();
            this.pageHalls = new System.Windows.Forms.TabPage();
            this.pageClients = new System.Windows.Forms.TabPage();
            this.pageStaff = new System.Windows.Forms.TabPage();
            this.gridBookings = new System.Windows.Forms.DataGridView();
            this.gridTables = new System.Windows.Forms.DataGridView();
            this.gridHalls = new System.Windows.Forms.DataGridView();
            this.gridClients = new System.Windows.Forms.DataGridView();
            this.gridStaff = new System.Windows.Forms.DataGridView();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTables)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHalls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridStaff)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Text = "Пользователь";
            this.lblUser.Location = new System.Drawing.Point(12, 12);
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 0;
            this.Controls.Add(this.lblUser);
            // 
            // tabs
            // 
            this.tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabs.Location = new System.Drawing.Point(12, 36);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(916, 470);
            this.tabs.TabIndex = 1;
            this.Controls.Add(this.tabs);
            // 
            // pageBookings
            // 
            this.pageBookings.Padding = new System.Windows.Forms.Padding(3);
            this.pageBookings.Text = "Брони";
            this.pageBookings.UseVisualStyleBackColor = true;
            this.pageBookings.Name = "pageBookings";
            this.pageBookings.TabIndex = 2;
            this.tabs.Controls.Add(this.pageBookings);
            // 
            // pageTables
            // 
            this.pageTables.Padding = new System.Windows.Forms.Padding(3);
            this.pageTables.Text = "Столы";
            this.pageTables.UseVisualStyleBackColor = true;
            this.pageTables.Name = "pageTables";
            this.pageTables.TabIndex = 3;
            this.tabs.Controls.Add(this.pageTables);
            // 
            // pageHalls
            // 
            this.pageHalls.Padding = new System.Windows.Forms.Padding(3);
            this.pageHalls.Text = "Залы";
            this.pageHalls.UseVisualStyleBackColor = true;
            this.pageHalls.Name = "pageHalls";
            this.pageHalls.TabIndex = 4;
            this.tabs.Controls.Add(this.pageHalls);
            // 
            // pageClients
            // 
            this.pageClients.Padding = new System.Windows.Forms.Padding(3);
            this.pageClients.Text = "Клиенты";
            this.pageClients.UseVisualStyleBackColor = true;
            this.pageClients.Name = "pageClients";
            this.pageClients.TabIndex = 5;
            this.tabs.Controls.Add(this.pageClients);
            // 
            // pageStaff
            // 
            this.pageStaff.Padding = new System.Windows.Forms.Padding(3);
            this.pageStaff.Text = "Сотрудники";
            this.pageStaff.UseVisualStyleBackColor = true;
            this.pageStaff.Name = "pageStaff";
            this.pageStaff.TabIndex = 6;
            this.tabs.Controls.Add(this.pageStaff);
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
            this.gridBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBookings.Name = "gridBookings";
            this.gridBookings.TabIndex = 7;
            this.pageBookings.Controls.Add(this.gridBookings);
            // 
            // gridTables
            // 
            this.gridTables.AllowUserToAddRows = false;
            this.gridTables.AllowUserToDeleteRows = false;
            this.gridTables.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTables.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridTables.MultiSelect = false;
            this.gridTables.ReadOnly = true;
            this.gridTables.RowHeadersVisible = false;
            this.gridTables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTables.Name = "gridTables";
            this.gridTables.TabIndex = 8;
            this.pageTables.Controls.Add(this.gridTables);
            // 
            // gridHalls
            // 
            this.gridHalls.AllowUserToAddRows = false;
            this.gridHalls.AllowUserToDeleteRows = false;
            this.gridHalls.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridHalls.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridHalls.MultiSelect = false;
            this.gridHalls.ReadOnly = true;
            this.gridHalls.RowHeadersVisible = false;
            this.gridHalls.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHalls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHalls.Name = "gridHalls";
            this.gridHalls.TabIndex = 9;
            this.pageHalls.Controls.Add(this.gridHalls);
            // 
            // gridClients
            // 
            this.gridClients.AllowUserToAddRows = false;
            this.gridClients.AllowUserToDeleteRows = false;
            this.gridClients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridClients.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridClients.MultiSelect = false;
            this.gridClients.ReadOnly = true;
            this.gridClients.RowHeadersVisible = false;
            this.gridClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridClients.Name = "gridClients";
            this.gridClients.TabIndex = 10;
            this.pageClients.Controls.Add(this.gridClients);
            // 
            // gridStaff
            // 
            this.gridStaff.AllowUserToAddRows = false;
            this.gridStaff.AllowUserToDeleteRows = false;
            this.gridStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridStaff.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridStaff.MultiSelect = false;
            this.gridStaff.ReadOnly = true;
            this.gridStaff.RowHeadersVisible = false;
            this.gridStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStaff.Name = "gridStaff";
            this.gridStaff.TabIndex = 11;
            this.pageStaff.Controls.Add(this.gridStaff);
            // 
            // btnBook
            // 
            this.btnBook.Text = "Забронировать стол";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnBook.Location = new System.Drawing.Point(12, 520);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(150, 32);
            this.btnBook.TabIndex = 12;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            this.Controls.Add(this.btnBook);
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Отменить бронь";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.Location = new System.Drawing.Point(172, 520);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 32);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.Controls.Add(this.btnCancel);
            // 
            // btnComplete
            // 
            this.btnComplete.Text = "Завершить бронь";
            this.btnComplete.UseVisualStyleBackColor = true;
            this.btnComplete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnComplete.Location = new System.Drawing.Point(312, 520);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(130, 32);
            this.btnComplete.TabIndex = 14;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            this.Controls.Add(this.btnComplete);
            // 
            // btnAdd
            // 
            this.btnAdd.Text = "Добавить запись";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAdd.Location = new System.Drawing.Point(452, 520);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 32);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.Controls.Add(this.btnAdd);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRefresh.Location = new System.Drawing.Point(592, 520);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.TabIndex = 16;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.Controls.Add(this.btnRefresh);
            // 
            // Главная
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 570);
            this.MinimumSize = new System.Drawing.Size(720, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ресторан";
            this.Name = "Главная";
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTables)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHalls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridStaff)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage pageBookings;
        private System.Windows.Forms.TabPage pageTables;
        private System.Windows.Forms.TabPage pageHalls;
        private System.Windows.Forms.TabPage pageClients;
        private System.Windows.Forms.TabPage pageStaff;
        private System.Windows.Forms.DataGridView gridBookings;
        private System.Windows.Forms.DataGridView gridTables;
        private System.Windows.Forms.DataGridView gridHalls;
        private System.Windows.Forms.DataGridView gridClients;
        private System.Windows.Forms.DataGridView gridStaff;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRefresh;
    }
}
