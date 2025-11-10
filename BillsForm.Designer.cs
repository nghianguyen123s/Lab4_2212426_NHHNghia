namespace Lab4_2212426_NHHNghia
{
    partial class BillsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvBills;
        private System.Windows.Forms.Label lblTotalLabel;
        private System.Windows.Forms.Label lblDiscountLabel;
        private System.Windows.Forms.Label lblRealLabel;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.TextBox txtReal;

        private void InitializeComponent()
        {
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoad = new System.Windows.Forms.Button();
            this.dgvBills = new System.Windows.Forms.DataGridView();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblDiscountLabel = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblRealLabel = new System.Windows.Forms.Label();
            this.txtReal = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(12, 12);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(120, 22);
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(150, 12);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(120, 22);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(300, 10);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(80, 26);
            this.btnLoad.Text = "Xem";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.BtnLoad_Click);
            // 
            // dgvBills
            // 
            this.dgvBills.Location = new System.Drawing.Point(12, 50);
            this.dgvBills.Name = "dgvBills";
            this.dgvBills.Size = new System.Drawing.Size(860, 420);
            this.dgvBills.ReadOnly = true;
            this.dgvBills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBills.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvBills_CellDoubleClick);
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.Location = new System.Drawing.Point(12, 485);
            this.lblTotalLabel.Text = "T\u00F2ng tr\u01B0\u1EDDc gi\u1EBFm:";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(120, 480);
            this.txtTotal.Width = 150;
            this.txtTotal.ReadOnly = true;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDiscountLabel
            // 
            this.lblDiscountLabel.Location = new System.Drawing.Point(300, 485);
            this.lblDiscountLabel.Text = "T\u00F2ng gi\u1EBFm:";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(380, 480);
            this.txtDiscount.Width = 150;
            this.txtDiscount.ReadOnly = true;
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblRealLabel
            // 
            this.lblRealLabel.Location = new System.Drawing.Point(560, 485);
            this.lblRealLabel.Text = "Th\u1EF1c thu:";
            // 
            // txtReal
            // 
            this.txtReal.Location = new System.Drawing.Point(630, 480);
            this.txtReal.Width = 150;
            this.txtReal.ReadOnly = true;
            this.txtReal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // BillsForm
            // 
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgvBills);
            this.Controls.Add(this.lblTotalLabel);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.lblDiscountLabel);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.lblRealLabel);
            this.Controls.Add(this.txtReal);
            this.Name = "BillsForm";
            this.Text = "Danh s\u00E1ch h\u00F3a \u0111\u01A1n";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
