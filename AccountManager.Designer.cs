namespace Lab4_2212426_NHHNghia
{
    partial class AccountManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cbGroup;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.ContextMenuStrip ctxAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuDeleteAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuViewRoles;

        /// <summary>
        /// Initialize UI components (Designer generated)
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cbGroup = new System.Windows.Forms.ComboBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.ctxAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDeleteAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewRoles = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.ctxAccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbGroup
            // 
            this.cbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGroup.Location = new System.Drawing.Point(12, 12);
            this.cbGroup.Name = "cbGroup";
            this.cbGroup.Size = new System.Drawing.Size(200, 24);
            this.cbGroup.TabIndex = 0;
            this.cbGroup.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Location = new System.Drawing.Point(230, 12);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(150, 24);
            this.cbStatus.TabIndex = 1;
            this.cbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(400, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 26);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(490, 10);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 26);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Location = new System.Drawing.Point(587, 10);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(110, 26);
            this.btnResetPassword.TabIndex = 4;
            this.btnResetPassword.Text = "Reset mật khẩu";
            this.btnResetPassword.UseVisualStyleBackColor = true;
            this.btnResetPassword.Click += new System.EventHandler(this.BtnResetPassword_Click);
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.ColumnHeadersHeight = 29;
            this.dgvAccounts.Location = new System.Drawing.Point(12, 50);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersWidth = 51;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(860, 480);
            this.dgvAccounts.TabIndex = 5;
            this.dgvAccounts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvAccounts_CellDoubleClick);
            // 
            // ctxAccount
            // 
            this.ctxAccount.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDeleteAccount,
            this.mnuViewRoles});
            this.ctxAccount.Name = "ctxAccount";
            this.ctxAccount.Size = new System.Drawing.Size(225, 52);
            // 
            // mnuDeleteAccount
            // 
            this.mnuDeleteAccount.Name = "mnuDeleteAccount";
            this.mnuDeleteAccount.Size = new System.Drawing.Size(224, 24);
            this.mnuDeleteAccount.Text = "Xóa tài khoản";
            this.mnuDeleteAccount.Click += new System.EventHandler(this.MnuDeleteAccount_Click);
            // 
            // mnuViewRoles
            // 
            this.mnuViewRoles.Name = "mnuViewRoles";
            this.mnuViewRoles.Size = new System.Drawing.Size(224, 24);
            this.mnuViewRoles.Text = "Xem danh sách vai trò";
            this.mnuViewRoles.Click += new System.EventHandler(this.MnuViewRoles_Click);
            // 
            // AccountManager
            // 
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.cbGroup);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnResetPassword);
            this.Controls.Add(this.dgvAccounts);
            this.Name = "AccountManager";
            this.Text = "Quản lý tài khoản";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.ctxAccount.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        /// <summary>
        /// Clean up resources
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
