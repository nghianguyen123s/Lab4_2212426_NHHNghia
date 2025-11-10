using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public class PurchaseLogForm : Form
    {
        private DataGridView dgv;

        public PurchaseLogForm()
        {
            InitializeComponent();
            LoadPurchaseLog();
        }

        private void InitializeComponent()
        {
            this.Text = "Nh?t ký mua hàng";
            this.ClientSize = new System.Drawing.Size(800, 600);
            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            this.Controls.Add(dgv);
        }

        private void LoadPurchaseLog()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                // Aggregate summary: counts and sums over bills
                cmd.CommandText = @"SELECT b.ID, b.DateCheckOut, b.TotalPrice, b.Discount, b.Tax, b.EmployeeName
                                    FROM Bill b
                                    ORDER BY b.DateCheckOut DESC";
                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;

                // Optionally compute totals and show in title
                decimal sumTotal = 0, sumDiscount = 0, sumTax = 0;
                foreach (DataRow r in dt.Rows)
                {
                    sumTotal += r["TotalPrice"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TotalPrice"]);
                    sumDiscount += r["Discount"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Discount"]);
                    sumTax += r["Tax"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Tax"]);
                }

                this.Text = $"Nh?t ký mua hàng - Hóa ??n: {dt.Rows.Count}, T?ng: {sumTotal:N0}, Gi?m: {sumDiscount:N0}, Thu?: {sumTax:N0}";
            }
        }
    }
}