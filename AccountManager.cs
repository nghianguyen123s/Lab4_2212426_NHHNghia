using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace Lab4_2212426_NHHNghia
{
    // Note: This form assumes the database has tables named `Account`, `AccountGroup`, `AccountRole`, and `Role`.
    // If your schema uses different names or columns, update the SQL strings accordingly.
    public partial class AccountManager : Form
    {
        private readonly string _dbPath;
        private readonly string _connStr;

        public AccountManager()
        {
            InitializeComponent();

            // Use an absolute path for the database in the application folder
            _dbPath = Path.Combine(Application.StartupPath, "RestaurantManagement.db");
            _connStr = $"Data Source={_dbPath};Version=3;";

            EnsureDatabase();

            LoadGroups();
            LoadAccounts();
        }

        private void EnsureDatabase()
        {
            try
            {
                var needsInit = !File.Exists(_dbPath);
                // Ensure directory exists (usually Application.StartupPath does)
                var dir = Path.GetDirectoryName(_dbPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                // Create empty file if not exists - SQLite will create on first connection too, but do it explicitly
                if (needsInit)
                {
                    SQLiteConnection.CreateFile(_dbPath);
                }

                using (var conn = new SQLiteConnection(_connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Create tables if they do not exist to avoid "no such table" errors
                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Account (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserName TEXT NOT NULL UNIQUE,
                    DisplayName TEXT,
                    Password TEXT,
                    Active INTEGER DEFAULT 1,
                    GroupID INTEGER
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS AccountGroup (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Role (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS AccountRole (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    AccountID INTEGER NOT NULL,
                    RoleID INTEGER NOT NULL,
                    Active INTEGER DEFAULT 1,
                    FOREIGN KEY(AccountID) REFERENCES Account(ID),
                    FOREIGN KEY(RoleID) REFERENCES Role(ID)
                    );";
                    cmd.ExecuteNonQuery();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo cơ sở dữ liệu: " + ex.Message);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        private void LoadGroups()
        {
            // Load groups into cbGroup. If no AccountGroup table, add a default item.
            cbGroup.Items.Clear();
            cbGroup.Items.Add(new ComboBoxItem { Text = "Tất cả nhóm", Value = null });

            using (var conn = new SQLiteConnection(_connStr))
            using (var cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = "SELECT ID, Name FROM AccountGroup";
                    var adapter = new SQLiteDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    foreach (DataRow r in dt.Rows)
                    {
                        cbGroup.Items.Add(new ComboBoxItem { Text = r["Name"].ToString(), Value = r["ID"] });
                    }
                }
                catch
                {
                    // If table not exist, silently ignore and only show All groups
                }
            }
            cbGroup.SelectedIndex = 0;
        }

        private void LoadAccounts()
        {
            using (var conn = new SQLiteConnection(_connStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                // Build SQL with optional filters
                string sql = "SELECT ID, UserName, DisplayName, Active, GroupID FROM Account WHERE 1=1";
                if (cbGroup.SelectedItem is ComboBoxItem gi && gi.Value != null)
                {
                    sql += " AND GroupID = @groupId";
                    cmd.Parameters.AddWithValue("@groupId", gi.Value);
                }
                if (cbStatus.SelectedItem != null && cbStatus.SelectedItem.ToString() != "Tất cả")
                {
                    if (cbStatus.SelectedItem.ToString() == "Kích hoạt")
                    {
                        sql += " AND Active = 1";
                    }
                    else
                    {
                        sql += " AND Active = 0";
                    }
                }
                cmd.CommandText = sql;

                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách tài khoản: " + ex.Message);
                    return;
                }

                dgvAccounts.DataSource = dt;
                // format Active as Yes/No
                if (dt.Columns.Contains("Active"))
                {
                    dgvAccounts.Columns["Active"].HeaderText = "Kích hoạt";
                }
                if (dt.Columns.Contains("UserName")) dgvAccounts.Columns["UserName"].HeaderText = "Tài khoản";
                if (dt.Columns.Contains("DisplayName")) dgvAccounts.Columns["DisplayName"].HeaderText = "Tên hiển thị";
            }
        }

        private DataRow GetSelectedAccountRow()
        {
            if (dgvAccounts.SelectedRows.Count == 0) return null;
            if (dgvAccounts.DataSource is DataTable dt)
            {
                var idVal = dgvAccounts.SelectedRows[0].Cells[0].Value;
                if (idVal == null) return null;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["ID"].ToString() == idVal.ToString()) return r;
                }
            }
            return null;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Open a small dialog to enter account info
            using (var dlg = new AccountEditForm())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    // Insert into DB
                    using (var conn = new SQLiteConnection(_connStr))
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "INSERT INTO Account (UserName, DisplayName, Password, Active, GroupID) VALUES (@user, @disp, @pwd, @active, @group)";
                        cmd.Parameters.AddWithValue("@user", dlg.UserName);
                        cmd.Parameters.AddWithValue("@disp", dlg.DisplayName);
                        cmd.Parameters.AddWithValue("@pwd", dlg.Password);
                        cmd.Parameters.AddWithValue("@active", dlg.Active ? 1 : 0);
                        cmd.Parameters.AddWithValue("@group", dlg.GroupId ?? (object)DBNull.Value);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message);
                        }
                    }
                    LoadAccounts();
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            var row = GetSelectedAccountRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để cập nhật.");
                return;
            }

            int id = Convert.ToInt32(row["ID"]);
            using (var dlg = new AccountEditForm())
            {
                dlg.UserName = row["UserName"]?.ToString();
                dlg.DisplayName = row["DisplayName"]?.ToString();
                dlg.Active = row.Table.Columns.Contains("Active") && row["Active"] != DBNull.Value && Convert.ToInt32(row["Active"]) == 1;
                dlg.GroupId = row.Table.Columns.Contains("GroupID") && row["GroupID"] != DBNull.Value ? (int?)Convert.ToInt32(row["GroupID"]) : null;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    using (var conn = new SQLiteConnection(_connStr))
                    using (var cmd = conn.CreateCommand())
                    {
                        conn.Open();
                        cmd.CommandText = "UPDATE Account SET UserName=@user, DisplayName=@disp, Active=@active, GroupID=@group WHERE ID=@id";
                        cmd.Parameters.AddWithValue("@user", dlg.UserName);
                        cmd.Parameters.AddWithValue("@disp", dlg.DisplayName);
                        cmd.Parameters.AddWithValue("@active", dlg.Active ? 1 : 0);
                        cmd.Parameters.AddWithValue("@group", dlg.GroupId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@id", id);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi cập nhật tài khoản: " + ex.Message);
                        }
                    }
                    LoadAccounts();
                }
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            var row = GetSelectedAccountRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để reset mật khẩu.");
                return;
            }
            int id = Convert.ToInt32(row["ID"]);

            var res = MessageBox.Show("Reset mật khẩu về '123456' cho tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            using (var conn = new SQLiteConnection(_connStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = "UPDATE Account SET Password=@pwd WHERE ID=@id";
                cmd.Parameters.AddWithValue("@pwd", "123456");
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mật khẩu đã được reset.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi reset mật khẩu: " + ex.Message);
                }
            }
        }

        private void DgvAccounts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvAccounts.Rows[e.RowIndex];
            if (row == null) return;
            var idObj = row.Cells[0].Value;
            if (idObj == null) return;
            int id = Convert.ToInt32(idObj);
            // open edit dialog
            BtnUpdate_Click(this, EventArgs.Empty);
        }

        private void MnuDeleteAccount_Click(object sender, EventArgs e)
        {
            var row = GetSelectedAccountRow();
            if (row == null) { MessageBox.Show("Vui lòng chọn tài khoản."); return; }
            int id = Convert.ToInt32(row["ID"]);

            var res = MessageBox.Show("Xóa tài khoản (đánh dấu tất cả vai trò là không kích hoạt)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res != DialogResult.Yes) return;

            using (var conn = new SQLiteConnection(_connStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                // mark roles inactive
                cmd.CommandText = "UPDATE AccountRole SET Active = 0 WHERE AccountID = @id";
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đánh dấu vai trò: " + ex.Message);
                }
                conn.Close();
            }

            MessageBox.Show("Vai trò của tài khoản đã được đánh dấu không kích hoạt.");
        }

        private void MnuViewRoles_Click(object sender, EventArgs e)
        {
            var row = GetSelectedAccountRow();
            if (row == null) { MessageBox.Show("Vui lòng chọn tài khoản."); return; }
            int id = Convert.ToInt32(row["ID"]);
            var f = new AccountRolesForm(id);
            f.ShowDialog(this);
        }
    }

    // Simple helper to store combo items
    internal class ComboBoxItem
    {
        public string Text { get; set; }
        public object Value { get; set; }
        public override string ToString() => Text;
    }
}
