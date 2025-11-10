namespace Lab4_2212426_NHHNghia
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.Button btnAddTable;
        private System.Windows.Forms.Button btnUpdateTable;
        private System.Windows.Forms.Button btnDeleteTable;
        private System.Windows.Forms.Button btnViewAllBills;
        private System.Windows.Forms.ContextMenuStrip ctxTable;
        private System.Windows.Forms.ToolStripMenuItem mnuDeleteTable;
        private System.Windows.Forms.ToolStripMenuItem mnuViewBills;
        private System.Windows.Forms.ToolStripMenuItem mnuViewLog;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuManage;
        private System.Windows.Forms.ToolStripMenuItem mnuManageFood;
        private System.Windows.Forms.ToolStripMenuItem mnuManageAccounts;
        private System.Windows.Forms.ToolStripMenuItem mnuManageCategories;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.btnAddTable = new System.Windows.Forms.Button();
            this.btnUpdateTable = new System.Windows.Forms.Button();
            this.btnDeleteTable = new System.Windows.Forms.Button();
            this.btnViewAllBills = new System.Windows.Forms.Button();
            this.ctxTable = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDeleteTable = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewBills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuManage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageFood = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageCategories = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageAccounts = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).BeginInit();
            this.ctxTable.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuManage
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(640, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuManage
            // 
            this.mnuManage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuManageFood,
                this.mnuManageCategories,
                this.mnuManageAccounts
            });
            this.mnuManage.Name = "mnuManage";
            this.mnuManage.Size = new System.Drawing.Size(66, 24);
            this.mnuManage.Text = "Quản lý";
            // 
            // mnuManageFood
            // 
            this.mnuManageFood.Name = "mnuManageFood";
            this.mnuManageFood.Size = new System.Drawing.Size(180, 26);
            this.mnuManageFood.Text = "Món ăn";
            this.mnuManageFood.Click += new System.EventHandler(this.mnuManageFood_Click);
            // 
            // mnuManageCategories
            // 
            this.mnuManageCategories.Name = "mnuManageCategories";
            this.mnuManageCategories.Size = new System.Drawing.Size(180, 26);
            this.mnuManageCategories.Text = "Nhóm món";
            this.mnuManageCategories.Click += new System.EventHandler(this.mnuManageCategories_Click);
            // 
            // mnuManageAccounts
            // 
            this.mnuManageAccounts.Name = "mnuManageAccounts";
            this.mnuManageAccounts.Size = new System.Drawing.Size(180, 26);
            this.mnuManageAccounts.Text = "Tài khoản";
            this.mnuManageAccounts.Click += new System.EventHandler(this.mnuManageAccounts_Click);
            // 
            // dgvTables
            // 
            this.dgvTables.Location = new System.Drawing.Point(12, 80);
            this.dgvTables.Name = "dgvTables";
            this.dgvTables.Size = new System.Drawing.Size(600, 360);
            this.dgvTables.TabIndex = 1;
            this.dgvTables.ReadOnly = true;
            this.dgvTables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTables.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTables.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvTables_CellMouseClick);
            // 
            // btnAddTable
            // 
            this.btnAddTable.Location = new System.Drawing.Point(12, 36);
            this.btnAddTable.Name = "btnAddTable";
            this.btnAddTable.Size = new System.Drawing.Size(90, 30);
            this.btnAddTable.TabIndex = 2;
            this.btnAddTable.Text = "Thêm bàn";
            this.btnAddTable.UseVisualStyleBackColor = true;
            this.btnAddTable.Click += new System.EventHandler(this.btnAddTable_Click);
            // 
            // btnUpdateTable
            // 
            this.btnUpdateTable.Location = new System.Drawing.Point(120, 36);
            this.btnUpdateTable.Name = "btnUpdateTable";
            this.btnUpdateTable.Size = new System.Drawing.Size(90, 30);
            this.btnUpdateTable.TabIndex = 3;
            this.btnUpdateTable.Text = "Cập nhật";
            this.btnUpdateTable.UseVisualStyleBackColor = true;
            this.btnUpdateTable.Click += new System.EventHandler(this.btnUpdateTable_Click);
            // 
            // btnDeleteTable
            // 
            this.btnDeleteTable.Location = new System.Drawing.Point(230, 36);
            this.btnDeleteTable.Name = "btnDeleteTable";
            this.btnDeleteTable.Size = new System.Drawing.Size(90, 30);
            this.btnDeleteTable.TabIndex = 4;
            this.btnDeleteTable.Text = "Xóa bàn";
            this.btnDeleteTable.UseVisualStyleBackColor = true;
            this.btnDeleteTable.Click += new System.EventHandler(this.btnDeleteTable_Click);
            // 
            // btnViewAllBills
            // 
            this.btnViewAllBills.Location = new System.Drawing.Point(340, 36);
            this.btnViewAllBills.Name = "btnViewAllBills";
            this.btnViewAllBills.Size = new System.Drawing.Size(110, 30);
            this.btnViewAllBills.TabIndex = 5;
            this.btnViewAllBills.Text = "Xem hóa đơn";
            this.btnViewAllBills.UseVisualStyleBackColor = true;
            this.btnViewAllBills.Click += new System.EventHandler(this.btnViewAllBills_Click);
            // 
            // ctxTable
            // 
            this.ctxTable.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuDeleteTable,
                this.mnuViewBills,
                this.mnuViewLog});
            this.ctxTable.Name = "ctxTable";
            this.ctxTable.Size = new System.Drawing.Size(181, 70);
            // 
            // mnuDeleteTable
            // 
            this.mnuDeleteTable.Name = "mnuDeleteTable";
            this.mnuDeleteTable.Size = new System.Drawing.Size(180, 22);
            this.mnuDeleteTable.Text = "Xóa bàn";
            this.mnuDeleteTable.Click += new System.EventHandler(this.mnuDeleteTable_Click);
            // 
            // mnuViewBills
            // 
            this.mnuViewBills.Name = "mnuViewBills";
            this.mnuViewBills.Size = new System.Drawing.Size(180, 22);
            this.mnuViewBills.Text = "Xem danh mục hóa đơn";
            this.mnuViewBills.Click += new System.EventHandler(this.mnuViewBills_Click);
            // 
            // mnuViewLog
            // 
            this.mnuViewLog.Name = "mnuViewLog";
            this.mnuViewLog.Size = new System.Drawing.Size(180, 22);
            this.mnuViewLog.Text = "Xem nhật ký hóa đơn";
            this.mnuViewLog.Click += new System.EventHandler(this.mnuViewLog_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(640, 470);
            this.Controls.Add(this.btnViewAllBills);
            this.Controls.Add(this.btnAddTable);
            this.Controls.Add(this.btnUpdateTable);
            this.Controls.Add(this.btnDeleteTable);
            this.Controls.Add(this.dgvTables);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Quản lý bàn";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).EndInit();
            this.ctxTable.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
