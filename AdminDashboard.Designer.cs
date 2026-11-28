namespace AgriConnect.AdminDesktop
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.TextBox txtAdminToken;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabRegisterOfficer;
        private System.Windows.Forms.TabPage tabUsersStats;
        private System.Windows.Forms.TabPage tabLogs;
        private System.Windows.Forms.TabPage tabInventory;
        private System.Windows.Forms.TabPage tabTransactions;

        // Register Officer Controls
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegisterOfficer;

        // Users & Stats Controls
        private System.Windows.Forms.Button btnLoadStatsUsers;
        private System.Windows.Forms.Label lblStatsSummary;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label lblUserIdAction;
        private System.Windows.Forms.TextBox txtTargetUserId;
        private System.Windows.Forms.ComboBox cmbNewStatus;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnDeleteUser;

        // Logs Controls
        private System.Windows.Forms.Button btnLoadLogs;
        private System.Windows.Forms.DataGridView dgvLogs;

        // Supplier Inventory Controls
        private System.Windows.Forms.Button btnLoadInventory;
        private System.Windows.Forms.DataGridView dgvInventory;
        // Transactions Controls
        private System.Windows.Forms.Button btnLoadTransactions;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Button btnExportExcel;

        // Bottom Status
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblToken = new System.Windows.Forms.Label();
            this.txtAdminToken = new System.Windows.Forms.TextBox();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabRegisterOfficer = new System.Windows.Forms.TabPage();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegisterOfficer = new System.Windows.Forms.Button();
            this.tabUsersStats = new System.Windows.Forms.TabPage();
            this.btnLoadStatsUsers = new System.Windows.Forms.Button();
            this.lblStatsSummary = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.lblUserIdAction = new System.Windows.Forms.Label();
            this.txtTargetUserId = new System.Windows.Forms.TextBox();
            this.cmbNewStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.tabLogs = new System.Windows.Forms.TabPage();
            this.btnLoadLogs = new System.Windows.Forms.Button();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.btnLoadInventory = new System.Windows.Forms.Button();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.tabTransactions = new System.Windows.Forms.TabPage();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnLoadTransactions = new System.Windows.Forms.Button();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabRegisterOfficer.SuspendLayout();
            this.tabUsersStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.tabInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.tabTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblToken);
            this.pnlTop.Controls.Add(this.txtAdminToken);
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(764, 108);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(288, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AgriConnect - Admin Dashboard";
            // 
            // lblToken
            // 
            this.lblToken.AutoSize = true;
            this.lblToken.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToken.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(200)))), ((int)(((byte)(106)))));
            this.lblToken.Location = new System.Drawing.Point(16, 40);
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(159, 15);
            this.lblToken.TabIndex = 1;
            this.lblToken.Text = "Admin JWT Token (Bearer):";
            // 
            // txtAdminToken
            // 
            this.txtAdminToken.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAdminToken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdminToken.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtAdminToken.Location = new System.Drawing.Point(16, 58);
            this.txtAdminToken.Multiline = true;
            this.txtAdminToken.Name = "txtAdminToken";
            this.txtAdminToken.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdminToken.Size = new System.Drawing.Size(728, 40);
            this.txtAdminToken.TabIndex = 1;
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabRegisterOfficer);
            this.tabMain.Controls.Add(this.tabUsersStats);
            this.tabMain.Controls.Add(this.tabLogs);
            this.tabMain.Controls.Add(this.tabInventory);
            this.tabMain.Controls.Add(this.tabTransactions);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(16, 118);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(728, 326);
            this.tabMain.TabIndex = 1;
            // 
            // tabRegisterOfficer
            // 
            this.tabRegisterOfficer.BackColor = System.Drawing.Color.White;
            this.tabRegisterOfficer.Controls.Add(this.lblFullName);
            this.tabRegisterOfficer.Controls.Add(this.txtFullName);
            this.tabRegisterOfficer.Controls.Add(this.lblEmail);
            this.tabRegisterOfficer.Controls.Add(this.txtEmail);
            this.tabRegisterOfficer.Controls.Add(this.lblPhone);
            this.tabRegisterOfficer.Controls.Add(this.txtPhone);
            this.tabRegisterOfficer.Controls.Add(this.lblPassword);
            this.tabRegisterOfficer.Controls.Add(this.txtPassword);
            this.tabRegisterOfficer.Controls.Add(this.lblConfirmPassword);
            this.tabRegisterOfficer.Controls.Add(this.txtConfirmPassword);
            this.tabRegisterOfficer.Controls.Add(this.btnRegisterOfficer);
            this.tabRegisterOfficer.Location = new System.Drawing.Point(4, 26);
            this.tabRegisterOfficer.Name = "tabRegisterOfficer";
            this.tabRegisterOfficer.Padding = new System.Windows.Forms.Padding(12);
            this.tabRegisterOfficer.Size = new System.Drawing.Size(720, 296);
            this.tabRegisterOfficer.TabIndex = 0;
            this.tabRegisterOfficer.Text = "Register Officer";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblFullName.Location = new System.Drawing.Point(20, 18);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(121, 17);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Officer Full Name:";
            // 
            // txtFullName
            // 
            this.txtFullName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFullName.Location = new System.Drawing.Point(20, 40);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(664, 24);
            this.txtFullName.TabIndex = 1;
            this.txtFullName.TextChanged += new System.EventHandler(this.txtFullName_TextChanged);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblEmail.Location = new System.Drawing.Point(20, 76);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(46, 17);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(20, 98);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(330, 24);
            this.txtEmail.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblPhone.Location = new System.Drawing.Point(370, 76);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(51, 17);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(370, 98);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(330, 24);
            this.txtPhone.TabIndex = 5;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblPassword.Location = new System.Drawing.Point(20, 134);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(70, 17);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(20, 156);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(330, 24);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(370, 134);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(124, 17);
            this.lblConfirmPassword.TabIndex = 8;
            this.lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(370, 156);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(330, 24);
            this.txtConfirmPassword.TabIndex = 9;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnRegisterOfficer
            // 
            this.btnRegisterOfficer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegisterOfficer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnRegisterOfficer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegisterOfficer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterOfficer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegisterOfficer.ForeColor = System.Drawing.Color.White;
            this.btnRegisterOfficer.Location = new System.Drawing.Point(20, 198);
            this.btnRegisterOfficer.Name = "btnRegisterOfficer";
            this.btnRegisterOfficer.Size = new System.Drawing.Size(664, 36);
            this.btnRegisterOfficer.TabIndex = 10;
            this.btnRegisterOfficer.Text = "Register Officer";
            this.btnRegisterOfficer.UseVisualStyleBackColor = false;
            this.btnRegisterOfficer.Click += new System.EventHandler(this.btnRegisterOfficer_Click);
            // 
            // tabUsersStats
            // 
            this.tabUsersStats.BackColor = System.Drawing.Color.White;
            this.tabUsersStats.Controls.Add(this.btnLoadStatsUsers);
            this.tabUsersStats.Controls.Add(this.lblStatsSummary);
            this.tabUsersStats.Controls.Add(this.dgvUsers);
            this.tabUsersStats.Controls.Add(this.lblUserIdAction);
            this.tabUsersStats.Controls.Add(this.txtTargetUserId);
            this.tabUsersStats.Controls.Add(this.cmbNewStatus);
            this.tabUsersStats.Controls.Add(this.btnUpdateStatus);
            this.tabUsersStats.Controls.Add(this.btnDeleteUser);
            this.tabUsersStats.Location = new System.Drawing.Point(4, 26);
            this.tabUsersStats.Name = "tabUsersStats";
            this.tabUsersStats.Size = new System.Drawing.Size(809, 337);
            this.tabUsersStats.TabIndex = 1;
            this.tabUsersStats.Text = "Users & Status";
            // 
            // btnLoadStatsUsers
            // 
            this.btnLoadStatsUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnLoadStatsUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadStatsUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadStatsUsers.ForeColor = System.Drawing.Color.White;
            this.btnLoadStatsUsers.Location = new System.Drawing.Point(16, 12);
            this.btnLoadStatsUsers.Name = "btnLoadStatsUsers";
            this.btnLoadStatsUsers.Size = new System.Drawing.Size(170, 30);
            this.btnLoadStatsUsers.TabIndex = 0;
            this.btnLoadStatsUsers.Text = "Refresh Status & Users";
            this.btnLoadStatsUsers.UseVisualStyleBackColor = false;
            this.btnLoadStatsUsers.Click += new System.EventHandler(this.btnLoadStatsUsers_Click);
            // 
            // lblStatsSummary
            // 
            this.lblStatsSummary.AutoSize = true;
            this.lblStatsSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatsSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.lblStatsSummary.Location = new System.Drawing.Point(198, 18);
            this.lblStatsSummary.Name = "lblStatsSummary";
            this.lblStatsSummary.Size = new System.Drawing.Size(321, 15);
            this.lblStatsSummary.TabIndex = 1;
            this.lblStatsSummary.Text = "Farmers: - | Suppliers: - | Officers: - | Pending Requests: -";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.ColumnHeadersHeight = 29;
            this.dgvUsers.Location = new System.Drawing.Point(16, 50);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(700, 222);
            this.dgvUsers.TabIndex = 2;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);
            // 
            // lblUserIdAction
            // 
            this.lblUserIdAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUserIdAction.AutoSize = true;
            this.lblUserIdAction.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserIdAction.Location = new System.Drawing.Point(16, 286);
            this.lblUserIdAction.Name = "lblUserIdAction";
            this.lblUserIdAction.Size = new System.Drawing.Size(52, 15);
            this.lblUserIdAction.TabIndex = 3;
            this.lblUserIdAction.Text = "User ID:";
            // 
            // txtTargetUserId
            // 
            this.txtTargetUserId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTargetUserId.Location = new System.Drawing.Point(72, 282);
            this.txtTargetUserId.Name = "txtTargetUserId";
            this.txtTargetUserId.Size = new System.Drawing.Size(130, 24);
            this.txtTargetUserId.TabIndex = 4;
            // 
            // cmbNewStatus
            // 
            this.cmbNewStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbNewStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewStatus.Items.AddRange(new object[] {
            "Active",
            "Suspended",
            "Inactive"});
            this.cmbNewStatus.Location = new System.Drawing.Point(212, 282);
            this.cmbNewStatus.Name = "cmbNewStatus";
            this.cmbNewStatus.Size = new System.Drawing.Size(130, 25);
            this.cmbNewStatus.TabIndex = 5;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnUpdateStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(354, 281);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(135, 28);
            this.btnUpdateStatus.TabIndex = 6;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnDeleteUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(498, 281);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(120, 28);
            this.btnDeleteUser.TabIndex = 7;
            this.btnDeleteUser.Text = "Delete User";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // tabLogs
            // 
            this.tabLogs.BackColor = System.Drawing.Color.White;
            this.tabLogs.Controls.Add(this.btnLoadLogs);
            this.tabLogs.Controls.Add(this.dgvLogs);
            this.tabLogs.Location = new System.Drawing.Point(4, 26);
            this.tabLogs.Name = "tabLogs";
            this.tabLogs.Size = new System.Drawing.Size(809, 337);
            this.tabLogs.TabIndex = 2;
            this.tabLogs.Text = "System Logs";
            // 
            // btnLoadLogs
            // 
            this.btnLoadLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnLoadLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadLogs.ForeColor = System.Drawing.Color.White;
            this.btnLoadLogs.Location = new System.Drawing.Point(16, 12);
            this.btnLoadLogs.Name = "btnLoadLogs";
            this.btnLoadLogs.Size = new System.Drawing.Size(140, 30);
            this.btnLoadLogs.TabIndex = 0;
            this.btnLoadLogs.Text = "Load System Logs";
            this.btnLoadLogs.UseVisualStyleBackColor = false;
            this.btnLoadLogs.Click += new System.EventHandler(this.btnLoadLogs_Click);
            // 
            // dgvLogs
            // 
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.ColumnHeadersHeight = 29;
            this.dgvLogs.Location = new System.Drawing.Point(16, 50);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.RowHeadersWidth = 51;
            this.dgvLogs.Size = new System.Drawing.Size(700, 268);
            this.dgvLogs.TabIndex = 1;
            // 
            // tabInventory
            // 
            this.tabInventory.BackColor = System.Drawing.Color.White;
            this.tabInventory.Controls.Add(this.btnLoadInventory);
            this.tabInventory.Controls.Add(this.dgvInventory);
            this.tabInventory.Location = new System.Drawing.Point(4, 26);
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Size = new System.Drawing.Size(809, 337);
            this.tabInventory.TabIndex = 3;
            this.tabInventory.Text = "Supplier Inventory";
            // 
            // btnLoadInventory
            // 
            this.btnLoadInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnLoadInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadInventory.ForeColor = System.Drawing.Color.White;
            this.btnLoadInventory.Location = new System.Drawing.Point(16, 12);
            this.btnLoadInventory.Name = "btnLoadInventory";
            this.btnLoadInventory.Size = new System.Drawing.Size(165, 30);
            this.btnLoadInventory.TabIndex = 0;
            this.btnLoadInventory.Text = "Load Inventory";
            this.btnLoadInventory.UseVisualStyleBackColor = false;
            this.btnLoadInventory.Click += new System.EventHandler(this.btnLoadInventory_Click);
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.ColumnHeadersHeight = 29;
            this.dgvInventory.Location = new System.Drawing.Point(16, 50);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.RowHeadersWidth = 51;
            this.dgvInventory.Size = new System.Drawing.Size(700, 268);
            this.dgvInventory.TabIndex = 1;
            // 
            // tabTransactions
            // 
            this.tabTransactions.BackColor = System.Drawing.Color.White;
            this.tabTransactions.Controls.Add(this.btnExportExcel);
            this.tabTransactions.Controls.Add(this.btnLoadTransactions);
            this.tabTransactions.Controls.Add(this.dgvTransactions);
            this.tabTransactions.Location = new System.Drawing.Point(4, 26);
            this.tabTransactions.Name = "tabTransactions";
            this.tabTransactions.Size = new System.Drawing.Size(809, 337);
            this.tabTransactions.TabIndex = 4;
            this.tabTransactions.Text = "Transactions";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(32)))));
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(610, 12);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(105, 30);
            this.btnExportExcel.TabIndex = 2;
            this.btnExportExcel.Text = "Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnLoadTransactions
            // 
            this.btnLoadTransactions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(88)))), ((int)(((byte)(50)))));
            this.btnLoadTransactions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadTransactions.ForeColor = System.Drawing.Color.White;
            this.btnLoadTransactions.Location = new System.Drawing.Point(16, 12);
            this.btnLoadTransactions.Name = "btnLoadTransactions";
            this.btnLoadTransactions.Size = new System.Drawing.Size(165, 30);
            this.btnLoadTransactions.TabIndex = 0;
            this.btnLoadTransactions.Text = "Load Transactions";
            this.btnLoadTransactions.UseVisualStyleBackColor = false;
            this.btnLoadTransactions.Click += new System.EventHandler(this.btnLoadTransactions_Click);
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.ColumnHeadersHeight = 29;
            this.dgvTransactions.Location = new System.Drawing.Point(16, 50);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersWidth = 51;
            this.dgvTransactions.Size = new System.Drawing.Size(700, 268);
            this.dgvTransactions.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(16, 454);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(728, 34);
            this.lblStatus.TabIndex = 0;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(764, 500);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(780, 539);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AgriConnect - Admin Dashboard";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabRegisterOfficer.ResumeLayout(false);
            this.tabRegisterOfficer.PerformLayout();
            this.tabUsersStats.ResumeLayout(false);
            this.tabUsersStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.tabInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.tabTransactions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);

        }
    }
}