using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{ 
    public partial class BillsForm : Form
    {
        public BillsForm()
        {
            InitializeComponent();
            // Tránh truy cập DB khi thiết kế; thực hiện cài đặt khi Form Tải
            this.Load += BillsForm_Load;
        }

        private void BillsForm_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureSchemaAndSeed();
            }
            catch (Exception ex)
            {
                // Không phải lỗi nghiêm trọng: hiển thị thông báo
                MessageBox.Show("Lỗi khi chuẩn bị cơ sở dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EnsureSchemaAndSeed()
        {
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;

                    // Tạo bảng Bill
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Bill (ID INTEGER PRIMARY KEY AUTOINCREMENT, DateCheckOut DATETIME, TotalPrice REAL, Discount REAL)";
                    cmd.ExecuteNonQuery();

                    // Tạo bảng BillInfo
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS BillInfo (ID INTEGER PRIMARY KEY AUTOINCREMENT, BillID INTEGER, FoodID INTEGER, Quantity INTEGER, UnitPrice REAL, FOREIGN KEY(BillID) REFERENCES Bill(ID), FOREIGN KEY(FoodID) REFERENCES Food(ID))";
                    cmd.ExecuteNonQuery();

                    // Nếu không có hóa đơn nào, chèn một hóa đơn mẫu và thông tin hóa đơn tùy chọn
                    cmd.CommandText = "SELECT COUNT(1) FROM Bill";
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        // Chèn hóa đơn mẫu
                        cmd.CommandText = "INSERT INTO Bill (DateCheckOut, TotalPrice, Discount) VALUES (@date, @total, @discount)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@total", 0);
                        cmd.Parameters.AddWithValue("@discount", 0);
                        cmd.ExecuteNonQuery();

                        // Lấy ID hóa đơn vừa chèn
                        cmd.CommandText = "SELECT last_insert_rowid()";
                        long billId = (long)cmd.ExecuteScalar();

                        // Thử tìm một ID món ăn để tham chiếu
                        cmd.CommandText = "SELECT ID FROM Food LIMIT 1";
                        object foodObj = null;
                        try
                        {
                            foodObj = cmd.ExecuteScalar();
                        }
                        catch
                        {
                            foodObj = null;
                        }

                        if (foodObj != null && foodObj != DBNull.Value)
                        {
                            long foodId = Convert.ToInt64(foodObj);
                            // Chèn một thông tin hóa đơn mẫu
                            cmd.CommandText = "INSERT INTO BillInfo (BillID, FoodID, Quantity, UnitPrice) VALUES (@b, @f, @q, @p)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@b", billId);
                            cmd.Parameters.AddWithValue("@f", foodId);
                            cmd.Parameters.AddWithValue("@q", 1);
                            cmd.Parameters.AddWithValue("@p", 10000);
                            cmd.ExecuteNonQuery();

                            // Cập nhật tổng hóa đơn
                            cmd.CommandText = "UPDATE Bill SET TotalPrice = @tp, Discount = @d WHERE ID = @id";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@tp", 10000);
                            cmd.Parameters.AddWithValue("@d", 0);
                            cmd.Parameters.AddWithValue("@id", billId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                }

                conn.Close();
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            LoadBills(dtpFrom.Value.Date, dtpTo.Value.Date);
        }

        public void LoadBills(DateTime fromDate, DateTime toDate)
        {
            // Đảm bảo toDate bao gồm cả ngày
            toDate = toDate.Date.AddDays(1).AddSeconds(-1);

            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                // Truy vấn giả định các bảng Bill (ID, DateCheckOut, TotalPrice, Discount) hoặc tương tự
                cmd.CommandText = "SELECT ID, DateCheckOut AS Date, TotalPrice, Discount, (IFNULL(TotalPrice,0) - IFNULL(Discount,0)) AS RealTotal FROM Bill WHERE DateCheckOut BETWEEN @from AND @to";
                cmd.Parameters.AddWithValue("@from", fromDate);
                cmd.Parameters.AddWithValue("@to", toDate);

                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    // Nếu không tìm thấy bảng, liệt kê các bảng hiện có để trợ giúp người dùng
                    try
                    {
                        conn.Open();
                        using (var tcmd = conn.CreateCommand())
                        {
                            tcmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;";
                            var ta = new SQLiteDataAdapter(tcmd);
                            var tdt = new DataTable();
                            ta.Fill(tdt);
                            string tables = string.Join("; ", tdt.Rows.Cast<DataRow>().Select(r => r[0].ToString()));
                            MessageBox.Show($"Lỗi khi truy vấn hóa đơn: {ex.Message}\nCác bảng hiện có trong DB:\n{tables}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        conn.Close();
                    }
                    catch (Exception ex2)
                    {
                        MessageBox.Show($"Lỗi khi truy vấn hóa đơn: {ex.Message}\n(khi cố gắng liệt kê bảng: {ex2.Message})", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                dgvBills.DataSource = dt;

                // Định dạng các cột nếu có
                if (dt.Columns.Contains("Date"))
                    dgvBills.Columns["Date"].DefaultCellStyle.Format = "g"; // định dạng ngày/giờ chung
                if (dt.Columns.Contains("TotalPrice"))
                    dgvBills.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";
                if (dt.Columns.Contains("Discount"))
                    dgvBills.Columns["Discount"].DefaultCellStyle.Format = "N0";
                if (dt.Columns.Contains("RealTotal"))
                    dgvBills.Columns["RealTotal"].DefaultCellStyle.Format = "N0";

                // Tính tổng
                decimal sumTotal = 0, sumDiscount = 0, sumReal = 0;
                foreach (DataRow r in dt.Rows)
                {
                    decimal tp = 0, dc = 0, rt = 0;
                    if (dt.Columns.Contains("TotalPrice") && r["TotalPrice"] != DBNull.Value) Decimal.TryParse(r["TotalPrice"].ToString(), out tp);
                    if (dt.Columns.Contains("Discount") && r["Discount"] != DBNull.Value) Decimal.TryParse(r["Discount"].ToString(), out dc);
                    if (dt.Columns.Contains("RealTotal") && r["RealTotal"] != DBNull.Value) Decimal.TryParse(r["RealTotal"].ToString(), out rt);
                    sumTotal += tp; sumDiscount += dc; sumReal += rt;
                }

                txtTotal.Text = sumTotal.ToString("N0");
                txtDiscount.Text = sumDiscount.ToString("N0");
                txtReal.Text = sumReal.ToString("N0");
            }
        }

        private void DgvBills_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBills.Rows[e.RowIndex];
            if (row == null) return;

            object idObj = null;
            if (dgvBills.DataSource is DataTable dt && dt.Columns.Contains("ID"))
                idObj = row.Cells["ID"].Value;
            else if (row.Cells.Count > 0)
                idObj = row.Cells[0].Value;

            if (idObj == null || idObj == DBNull.Value) return;

            int billId;
            if (!int.TryParse(idObj.ToString(), out billId)) return;

            var detailsForm = new BillDetailsForm(billId);
            detailsForm.ShowDialog(this);
        }
    }
}
