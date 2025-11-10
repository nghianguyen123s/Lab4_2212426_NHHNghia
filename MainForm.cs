using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Lab4_2212426_NHHNghia
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // Force correct Vietnamese texts at runtime in case designer/resource encoding got corrupted
            try
            {
                this.Text = "Quản lý bàn";
                if (btnAddTable != null) btnAddTable.Text = "Thêm bàn";
                if (btnUpdateTable != null) btnUpdateTable.Text = "Cập nhật";
                if (btnDeleteTable != null) btnDeleteTable.Text = "Xóa bàn";
                if (btnViewAllBills != null) btnViewAllBills.Text = "Xem hóa đơn";
            }
            catch
            {
                // ignore if controls not initialized yet
            }

            EnsureSchema();
            LoadTables();
        }

        // Add a small helper to open the repair tool
        private void OpenRepairTool()
        {
            try
            {
                var f = new RepairForm();
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open repair tool: " + ex.Message);
            }
        }

        private void btnViewAllBills_Click(object sender, EventArgs e)
        {
            var f = new BillsForm();
            f.ShowDialog(this);
        }

        private void mnuManageFood_Click(object sender, EventArgs e)
        {
            var f = new FoodForm();
            // Show all foods if the user opens from main menu
            try
            {
                f.LoadAllFoods();
            }
            catch
            {
                // fallback to LoadFood if schema expects a category
                try { f.LoadFood(0); } catch { }
            }
            f.ShowDialog(this);
        }

        private void mnuManageCategories_Click(object sender, EventArgs e)
        {
            var f = new Form1();
            f.ShowDialog(this);
        }

        private void mnuManageAccounts_Click(object sender, EventArgs e)
        {
            var f = new AccountManager();
            f.ShowDialog(this);
        }

        // Simple input dialog to replace Microsoft.VisualBasic.Interaction.InputBox
        private static string ShowInputBox(string prompt, string title, string defaultValue = "")
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new System.Drawing.Size(400, 110);

                var lbl = new Label() { Left = 10, Top = 10, Text = prompt, AutoSize = true };
                var txt = new TextBox() { Left = 10, Top = 35, Width = 380, Text = defaultValue };
                var btnOk = new Button() { Text = "OK", Left = 220, Width = 80, Top = 70, DialogResult = DialogResult.OK };
                var btnCancel = new Button() { Text = "Cancel", Left = 310, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

                form.Controls.Add(lbl);
                form.Controls.Add(txt);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                return form.ShowDialog() == DialogResult.OK ? txt.Text : null;
            }
        }

        private void EnsureSchema()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS \"Table\" (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Status INTEGER)";
                    cmd.ExecuteNonQuery();

                    // Ensure Bill table has TableID for linking (if Bill exists)
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Bill (ID INTEGER PRIMARY KEY AUTOINCREMENT, TableID INTEGER, DateCheckOut DATETIME, TotalPrice REAL, Discount REAL, Tax REAL, EmployeeName TEXT)";
                    cmd.ExecuteNonQuery();

                    // After ensuring the table exists, verify schema and add TableID if missing
                    try
                    {
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.CommandText = "PRAGMA table_info('Bill')";
                            var dtInfo = new DataTable();
                            using (var adapter = new SQLiteDataAdapter(checkCmd))
                            {
                                adapter.Fill(dtInfo);
                            }

                            bool hasTableId = false;
                            foreach (DataRow r in dtInfo.Rows)
                            {
                                var nm = r["name"] as string;
                                if (!string.IsNullOrEmpty(nm) && string.Equals(nm, "TableID", StringComparison.OrdinalIgnoreCase))
                                {
                                    hasTableId = true;
                                    break;
                                }
                            }

                            if (!hasTableId)
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Bill ADD COLUMN TableID INTEGER";
                                        alter.ExecuteNonQuery();
                                    }

                                    // Populate existing rows with default 0 to avoid NULLs
                                    try
                                    {
                                        using (var upd = conn.CreateCommand())
                                        {
                                            upd.CommandText = "UPDATE Bill SET TableID = 0 WHERE TableID IS NULL";
                                            upd.ExecuteNonQuery();
                                        }
                                    }
                                    catch { /* ignore update failure */ }

                                    string cols = "(added TableID)";
                                    MessageBox.Show("Added 'TableID' column to Bill table. Existing rows set to 0.", "Schema Migration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                catch (Exception exAlter)
                                {
                                    MessageBox.Show("Failed to add 'TableID' column to Bill: " + exAlter.Message, "Schema Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch
                    {
                        // ignore PRAGMA errors
                    }

                    // Ensure BillInfo table
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS BillInfo (ID INTEGER PRIMARY KEY AUTOINCREMENT, BillID INTEGER, FoodID INTEGER, Quantity INTEGER, UnitPrice REAL)";
                    cmd.ExecuteNonQuery();

                    // Ensure Category table exists with ID and Name and Type
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Category (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Type INTEGER)";
                    cmd.ExecuteNonQuery();

                    // Ensure Food table exists with common columns
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Food (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Unit TEXT, FoodCategoryID INTEGER, Price REAL, Notes TEXT)";
                    cmd.ExecuteNonQuery();

                    // Verify Category schema and add missing columns if necessary
                    try
                    {
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.CommandText = "PRAGMA table_info('Category')";
                            var dtInfo = new DataTable();
                            using (var adapter = new SQLiteDataAdapter(checkCmd))
                            {
                                adapter.Fill(dtInfo);
                            }

                            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            foreach (DataRow r in dtInfo.Rows) cols.Add(r["name"] as string);

                            if (!cols.Contains("ID"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Category ADD COLUMN ID INTEGER";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Name"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Category ADD COLUMN Name TEXT";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Type"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Category ADD COLUMN Type INTEGER";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }

                    // Verify Food schema and add missing columns if necessary
                    try
                    {
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.CommandText = "PRAGMA table_info('Food')";
                            var dtInfo = new DataTable();
                            using (var adapter = new SQLiteDataAdapter(checkCmd))
                            {
                                adapter.Fill(dtInfo);
                            }

                            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            foreach (DataRow r in dtInfo.Rows) cols.Add(r["name"] as string);

                            if (!cols.Contains("ID"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN ID INTEGER";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Name"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN Name TEXT";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Unit"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN Unit TEXT";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("FoodCategoryID") && !cols.Contains("CategoryID") && !cols.Contains("CategoryId"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN FoodCategoryID INTEGER";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Price"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN Price REAL";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                            if (!cols.Contains("Notes"))
                            {
                                try
                                {
                                    using (var alter = conn.CreateCommand())
                                    {
                                        alter.CommandText = "ALTER TABLE Food ADD COLUMN Notes TEXT";
                                        alter.ExecuteNonQuery();
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }

                    // Seed sample tables if none exist
                    cmd.CommandText = "SELECT COUNT(1) FROM \"Table\"";
                    var cntObj = cmd.ExecuteScalar();
                    int cnt = 0;
                    if (cntObj != null && cntObj != DBNull.Value) int.TryParse(cntObj.ToString(), out cnt);
                    if (cnt == 0)
                    {
                        cmd.CommandText = "INSERT INTO \"Table\" (Name, Status) VALUES ('Bàn 1', 1), ('Bàn 2', 1), ('Bàn 3', 0)";
                        try { cmd.ExecuteNonQuery(); } catch { /* ignore if multi-row insert not supported */ }

                        // Fallback to single inserts if previous failed
                        if (cnt == 0)
                        {
                            cmd.CommandText = "INSERT INTO \"Table\" (Name, Status) VALUES (@n1, 1)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@n1", "Bàn 1");
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                            cmd.CommandText = "INSERT INTO \"Table\" (Name, Status) VALUES (@n2, 1)";
                            cmd.Parameters.AddWithValue("@n2", "Bàn 2");
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                            cmd.CommandText = "INSERT INTO \"Table\" (Name, Status) VALUES (@n3, 0)";
                            cmd.Parameters.AddWithValue("@n3", "Bàn 3");
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Seed Category table if empty
                    try
                    {
                        cmd.CommandText = "SELECT COUNT(1) FROM Category";
                        var catCntObj = cmd.ExecuteScalar();
                        int catCnt = 0;
                        if (catCntObj != null && catCntObj != DBNull.Value) int.TryParse(catCntObj.ToString(), out catCnt);
                        if (catCnt == 0)
                        {
                            cmd.CommandText = "INSERT INTO Category (Name, Type) VALUES ('Đồ uống', 0), ('Món ăn', 1)";
                            try { cmd.ExecuteNonQuery(); } catch
                            {
                                // fallback to single inserts
                                cmd.CommandText = "INSERT INTO Category (Name, Type) VALUES (@c1, 0)";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@c1", "Đồ uống");
                                cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();
                                cmd.CommandText = "INSERT INTO Category (Name, Type) VALUES (@c2, 1)";
                                cmd.Parameters.AddWithValue("@c2", "Món ăn");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Ensure some sample foods exist
                        cmd.CommandText = "SELECT COUNT(1) FROM Food";
                        var foodCntObj = cmd.ExecuteScalar();
                        int foodCnt = 0;
                        if (foodCntObj != null && foodCntObj != DBNull.Value) int.TryParse(foodCntObj.ToString(), out foodCnt);
                        if (foodCnt == 0)
                        {
                            // get category ids
                            long drinkCat = -1, foodCat = -1;
                            using (var q = conn.CreateCommand())
                            {
                                q.CommandText = "SELECT ID, Name FROM Category";
                                using (var adapter2 = new SQLiteDataAdapter(q))
                                {
                                    var dtc = new DataTable();
                                    adapter2.Fill(dtc);
                                    foreach (DataRow r in dtc.Rows)
                                    {
                                        var idv = r["ID"];
                                        var namev = (r["Name"] ?? string.Empty).ToString();
                                        if (string.Equals(namev, "Đồ uống", StringComparison.OrdinalIgnoreCase) || namev.IndexOf("uống", StringComparison.OrdinalIgnoreCase) >= 0)
                                            drinkCat = Convert.ToInt64(idv);
                                        if (string.Equals(namev, "Món ăn", StringComparison.OrdinalIgnoreCase) || namev.IndexOf("món", StringComparison.OrdinalIgnoreCase) >= 0)
                                            foodCat = Convert.ToInt64(idv);
                                    }
                                }
                            }

                            // If IDs not found, pick any available
                            if (drinkCat == -1 || foodCat == -1)
                            {
                                using (var q = conn.CreateCommand())
                                {
                                    q.CommandText = "SELECT ID FROM Category ORDER BY ID LIMIT 2";
                                    using (var rdr = q.ExecuteReader())
                                    {
                                        var list = new List<long>();
                                        while (rdr.Read()) list.Add(Convert.ToInt64(rdr[0]));
                                        if (list.Count > 0)
                                        {
                                            if (drinkCat == -1) drinkCat = list[0];
                                            if (foodCat == -1) foodCat = list.Count > 1 ? list[1] : list[0];
                                        }
                                    }
                                }
                            }

                            // Insert sample rows
                            using (var ins = conn.CreateCommand())
                            {
                                ins.CommandText = "INSERT INTO Food (Name, Unit, FoodCategoryID, Price, Notes) VALUES (@n, @u, @cid, @p, @note)";
                                ins.Parameters.Add(new SQLiteParameter("@n"));
                                ins.Parameters.Add(new SQLiteParameter("@u"));
                                ins.Parameters.Add(new SQLiteParameter("@cid"));
                                ins.Parameters.Add(new SQLiteParameter("@p"));
                                ins.Parameters.Add(new SQLiteParameter("@note"));

                                void DoInsert(string name, string unit, long catid, decimal price, string note)
                                {
                                    ins.Parameters["@n"].Value = name;
                                    ins.Parameters["@u"].Value = unit;
                                    ins.Parameters["@cid"].Value = catid;
                                    ins.Parameters["@p"].Value = price;
                                    ins.Parameters["@note"].Value = note;
                                    try { ins.ExecuteNonQuery(); } catch { }
                                }

                                DoInsert("Cà phê", "Ly", drinkCat, 20000m, "Cà phê đen/ sữa");
                                DoInsert("Trà sữa", "Ly", drinkCat, 25000m, "Trân châu");
                                DoInsert("Nước ép cam", "Ly", drinkCat, 30000m, "Tươi");
                                DoInsert("Phở bò", "Tô", foodCat, 45000m, "Phở truyền thống");
                                DoInsert("Bún chả", "Đĩa", foodCat, 50000m, "Hà Nội");
                                DoInsert("Bánh mì", "Cái", foodCat, 20000m, "Thịt/ chả");
                            }

                            MessageBox.Show("Đã thêm mẫu dữ liệu cho Category và Food.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra/khởi tạo cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTables()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT ID, Name, Status FROM \"Table\" ORDER BY ID";
                    var adapter = new SQLiteDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTables.DataSource = dt;
                    // hide new row placeholder
                    dgvTables.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedTableId()
        {
            if (dgvTables.SelectedRows.Count > 0)
            {
                var row = dgvTables.SelectedRows[0];
                if (row.Cells["ID"] != null && row.Cells["ID"].Value != null && row.Cells["ID"].Value != DBNull.Value)
                    return Convert.ToInt32(row.Cells["ID"].Value);
                if (row.Cells.Count > 0 && row.Cells[0].Value != null && row.Cells[0].Value != DBNull.Value)
                    return Convert.ToInt32(row.Cells[0].Value);
            }
            if (dgvTables.CurrentRow != null)
            {
                var cell = dgvTables.CurrentRow.Cells["ID"] ?? dgvTables.CurrentRow.Cells[0];
                if (cell != null && cell.Value != null && cell.Value != DBNull.Value)
                    return Convert.ToInt32(cell.Value);
            }
            return null;
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            string name = ShowInputBox("Nhập tên bàn mới:", "Thêm bàn", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "INSERT INTO \"Table\" (Name, Status) VALUES (@name, 1)";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.ExecuteNonQuery();
                }
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateTable_Click(object sender, EventArgs e)
        {
            var id = GetSelectedTableId();
            if (id == null) { MessageBox.Show("Chọn bàn để cập nhật."); return; }
            string name = ShowInputBox("Nhập tên bàn mới:", "Cập nhật bàn", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "UPDATE \"Table\" SET Name=@name WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTable_Click(object sender, EventArgs e)
        {
            var id = GetSelectedTableId();
            if (id == null) { MessageBox.Show("Chọn bàn để xóa."); return; }
            var res = MessageBox.Show("Bạn có chắc muốn xóa bàn này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res != DialogResult.Yes) return;
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    // Optionally delete related bills - here we keep bills but remove table
                    cmd.CommandText = "DELETE FROM \"Table\" WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTables_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvTables.ClearSelection();
                dgvTables.Rows[e.RowIndex].Selected = true;
                dgvTables.CurrentCell = dgvTables.Rows[e.RowIndex].Cells[0];
                ctxTable.Show(Cursor.Position);
            }
        }

        private void mnuDeleteTable_Click(object sender, EventArgs e)
        {
            btnDeleteTable_Click(sender, e);
        }

        private void mnuViewBills_Click(object sender, EventArgs e)
        {
            var id = GetSelectedTableId();
            if (id == null) { MessageBox.Show("Chọn bàn để xem hóa đơn."); return; }
            var f = new TableBillsForm(id.Value);
            f.ShowDialog(this);
        }

        private void mnuViewLog_Click(object sender, EventArgs e)
        {
            var f = new PurchaseLogForm();
            f.ShowDialog(this);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
