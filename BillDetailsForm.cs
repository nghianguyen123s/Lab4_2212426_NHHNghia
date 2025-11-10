using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public partial class BillDetailsForm : Form
    {
        private int billId;
        private bool paymentMode;
        private ComboBox cbAccounts;
        private Button btnPay;

        public BillDetailsForm(int billId) : this(billId, false)
        {
        }

        public BillDetailsForm(int billId, bool paymentMode)
        {
            this.billId = billId;
            this.paymentMode = paymentMode;
            InitializeComponent();

            // If payment mode, add account selector and pay button
            if (paymentMode)
            {
                cbAccounts = new ComboBox { Left = 10, Top = 10, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
                btnPay = new Button { Left = 270, Top = 8, Width = 100, Text = "Thanh toán" };
                btnPay.Click += BtnPay_Click;
                this.Controls.Add(cbAccounts);
                this.Controls.Add(btnPay);
                // move dgvDetails down if exists
                dgvDetails.Top = cbAccounts.Bottom + 10;
                dgvDetails.Height = this.ClientSize.Height - dgvDetails.Top - 10;
            }

            LoadDetails();
        }

        private void LoadDetails()
        {
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT bi.ID, f.Name AS FoodName, bi.Quantity, bi.UnitPrice, (bi.Quantity * bi.UnitPrice) AS Total
                                    FROM BillInfo bi
                                    JOIN Food f ON bi.FoodID = f.ID
                                    WHERE bi.BillID = @billId";
                cmd.Parameters.AddWithValue("@billId", billId);

                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("L?i khi truy v?n chi ti?t hóa ??n: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dgvDetails.DataSource = dt;

                // Set Vietnamese column headers if present
                if (dgvDetails.Columns.Contains("FoodName"))
                    dgvDetails.Columns["FoodName"].HeaderText = "Tên món";
                if (dgvDetails.Columns.Contains("Quantity"))
                    dgvDetails.Columns["Quantity"].HeaderText = "S? l??ng";
                if (dgvDetails.Columns.Contains("UnitPrice"))
                {
                    dgvDetails.Columns["UnitPrice"].HeaderText = "??n giá";
                    dgvDetails.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
                    dgvDetails.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns.Contains("Total"))
                {
                    dgvDetails.Columns["Total"].HeaderText = "Thành ti?n";
                    dgvDetails.Columns["Total"].DefaultCellStyle.Format = "N0";
                    dgvDetails.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Make ID column read-only and small
                if (dgvDetails.Columns.Contains("ID"))
                {
                    dgvDetails.Columns["ID"].HeaderText = "ID";
                    dgvDetails.Columns["ID"].ReadOnly = true;
                    dgvDetails.Columns["ID"].Width = 50;
                }
            }

            if (paymentMode)
            {
                // Load accounts into combobox
                try
                {
                    string connStr = "Data Source=RestaurantManagement.db;Version=3;";
                    using (var conn = new SQLiteConnection(connStr))
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "SELECT ID, UserName FROM Account ORDER BY UserName";
                        var adapter = new SQLiteDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        cbAccounts.Items.Clear();
                        cbAccounts.Items.Add(new ComboBoxItem { Text = "Khách vãng lai", Value = null });
                        foreach (DataRow r in dt.Rows)
                        {
                            cbAccounts.Items.Add(new ComboBoxItem { Text = r["UserName"].ToString(), Value = r["ID"] });
                        }
                        cbAccounts.SelectedIndex = 0;
                    }
                }
                catch
                {
                    // ignore
                }
            }
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            // perform payment: update Bill.DateCheckOut, set AccountID if chosen, and free the table
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    // set checkout time
                    cmd.CommandText = "UPDATE Bill SET DateCheckOut = @dt WHERE ID = @id";
                    cmd.Parameters.AddWithValue("@dt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@id", billId);
                    cmd.ExecuteNonQuery();

                    // set AccountID if selected
                    if (cbAccounts.SelectedItem is ComboBoxItem ci && ci.Value != null)
                    {
                        using (var cmd2 = conn.CreateCommand())
                        {
                            cmd2.CommandText = "UPDATE Bill SET AccountID = @acc WHERE ID = @id";
                            cmd2.Parameters.AddWithValue("@acc", ci.Value);
                            cmd2.Parameters.AddWithValue("@id", billId);
                            cmd2.ExecuteNonQuery();
                        }
                    }

                    // free the table associated with this bill (if any)
                    try
                    {
                        using (var tcmd = conn.CreateCommand())
                        {
                            tcmd.CommandText = "UPDATE \"Table\" SET Status = 0 WHERE ID = (SELECT TableID FROM Bill WHERE ID = @id)";
                            tcmd.Parameters.AddWithValue("@id", billId);
                            tcmd.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        // ignore if Table or TableID missing
                    }

                    conn.Close();
                }

                MessageBox.Show("Thanh toán thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i khi thanh toán: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Simple helper for ComboBox items
        private class ComboBoxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }
            public override string ToString() => Text;
        }
    }
}
