using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Lab4_2212426_NHHNghia
{
    public partial class FoodForm : Form
    {
        public FoodForm()
        {
            InitializeComponent();

            // Use a Unicode-capable font so Vietnamese glyphs render correctly
            try
            {
                var uniFont = new Font("Segoe UI", 9F);
                this.Font = uniFont;
                if (dgvFood != null) dgvFood.Font = uniFont;
            }
            catch { }

            // Attach context menu to grid
            dgvFood.ContextMenuStrip = ctxFood;
        }

        // helper: export DataTable to CSV (UTF-8 BOM) using semicolon separator
        private void ExportFoodDataTableToCsv(DataTable dt, string defaultFileName)
        {
            if (dt == null || dt.Rows.Count == 0) return;
            var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv|All files|*.*";
            sfd.FileName = defaultFileName;
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                using (var sw = new StreamWriter(fs, new UTF8Encoding(true))) // BOM
                {
                    // header
                    sw.WriteLine("ID;Name;Unit;FoodCategoryID;Price;Notes");

                    foreach (DataRow r in dt.Rows)
                    {
                        var id = r.Table.Columns.Contains("ID") ? r["ID"]?.ToString() : string.Empty;
                        var name = r.Table.Columns.Contains("Name") ? (r["Name"] ?? string.Empty).ToString() : string.Empty;
                        var unit = r.Table.Columns.Contains("Unit") ? (r["Unit"] ?? string.Empty).ToString() : string.Empty;
                        var cat = r.Table.Columns.Contains("FoodCategoryID") ? (r["FoodCategoryID"] ?? string.Empty).ToString() : string.Empty;
                        var price = r.Table.Columns.Contains("Price") ? (r["Price"] ?? string.Empty).ToString() : string.Empty;
                        var notes = r.Table.Columns.Contains("Notes") ? (r["Notes"] ?? string.Empty).ToString() : string.Empty;

                        string Escape(string s)
                        {
                            if (s == null) return string.Empty;
                            if (s.IndexOf(';') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0)
                                return '"' + s.Replace("\"", "\"\"") + '"';
                            return s;
                        }

                        sw.WriteLine(string.Join(";", id, Escape(name), Escape(unit), cat, price, Escape(notes)));
                    }
                    sw.Flush();
                }
                MessageBox.Show(this, "Export Food completed (UTF-8 with BOM).", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadFood(int categoryID)
        {
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";

            // quick check DB file exists (helps debugging when running from IDE)
            try
            {
                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RestaurantManagement.db");
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show($"Database file not found: {dbPath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch
            {
                // ignore any IO errors here
            }

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString))
            {
                sqliteConnection.Open();

                // Ensure Category exists
                using (var catCmd = sqliteConnection.CreateCommand())
                {
                    catCmd.CommandText = "SELECT Name FROM Category WHERE ID = @CategoryID";
                    catCmd.Parameters.AddWithValue("@CategoryID", categoryID);
                    object catNameObj = null;
                    try
                    {
                        catNameObj = catCmd.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi truy vấn nhóm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (catNameObj != null)
                    {
                        string catName = catNameObj.ToString();
                        this.Text = "Danh sách các món ăn thuộc nhóm: " + catName;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhóm món ăn.");
                        return;
                    }
                }

                // Inspect Food table schema
                var available = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var pragma = sqliteConnection.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA table_info('Food')";
                    using (var adapter = new SQLiteDataAdapter(pragma))
                    {
                        var schema = new DataTable();
                        try
                        {
                            adapter.Fill(schema);
                            foreach (DataRow r in schema.Rows)
                            {
                                var nm = r["name"] as string;
                                if (!string.IsNullOrEmpty(nm))
                                    available.Add(nm);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi đọc cấu trúc bảng Food: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // Required columns we want to show
                var wanted = new[] { "ID", "Name", "Unit", "FoodCategoryID", "Price", "Notes" };

                // Determine FK column to filter by category
                string fkColumn = null;
                var fkCandidates = new[] { "FoodCategoryID", "CategoryID", "CategoryId", "Category" };
                foreach (var c in fkCandidates)
                {
                    if (available.Contains(c))
                    {
                        fkColumn = c;
                        break;
                    }
                }

                // Build select list of existing columns
                var selectCols = new List<string>();
                foreach (var w in wanted)
                {
                    if (available.Contains(w))
                        selectCols.Add("f." + w + " AS " + w);
                }

                // If ID or Name missing, abort
                if (!available.Contains("ID") || !available.Contains("Name"))
                {
                    MessageBox.Show("Bảng Food thiếu cột ID hoặc Name. Không thể hiển thị danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // If no select columns (shouldn't happen), select ID and Name
                if (selectCols.Count == 0)
                {
                    selectCols.Add("f.ID AS ID");
                    selectCols.Add("f.Name AS Name");
                }

                string selectList = string.Join(", ", selectCols);
                string sql = "SELECT " + selectList + " FROM Food f";
                if (!string.IsNullOrEmpty(fkColumn))
                    sql += " WHERE f." + fkColumn + " = @CategoryID";

                // Ensure deterministic ordering by ID
                sql += " ORDER BY f.ID";

                using (var selectCmd = sqliteConnection.CreateCommand())
                {
                    selectCmd.CommandText = sql;
                    if (!string.IsNullOrEmpty(fkColumn))
                        selectCmd.Parameters.AddWithValue("@CategoryID", categoryID);

                    var adapter = new SQLiteDataAdapter(selectCmd);
                    var dt = new DataTable();
                    try
                    {
                        adapter.Fill(dt);

                        // Allow ID to be nullable while the user is editing/adding new rows in the grid
                        if (dt.Columns.Contains("ID"))
                        {
                            try
                            {
                                dt.Columns["ID"].AllowDBNull = true;
                            }
                            catch
                            {
                                // ignore
                            }
                        }

                        // NOTE: Do not set dt.PrimaryKey here because that forces ID to be non-null and
                        // causes exception when the user adds a new row (DataGridView creates a new DataRow
                        // with null ID). We update the DataRow ID after insert using last_insert_rowid().
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // If fkColumn not present, filter in-memory
                    if (string.IsNullOrEmpty(fkColumn))
                    {
                        // try to find any column that might hold category id and filter via provided categoryID
                        // if no candidate, leave all rows
                        if (dt.Columns.Contains("FoodCategoryID") || dt.Columns.Contains("CategoryID") || dt.Columns.Contains("CategoryId") || dt.Columns.Contains("Category"))
                        {
                            string col = dt.Columns.Contains("FoodCategoryID") ? "FoodCategoryID" : (dt.Columns.Contains("CategoryID") ? "CategoryID" : (dt.Columns.Contains("CategoryId") ? "CategoryId" : "Category"));
                            for (int i = dt.Rows.Count - 1; i >= 0; i--)
                            {
                                var val = dt.Rows[i][col];
                                if (val == DBNull.Value || Convert.ToInt32(val) != categoryID)
                                    dt.Rows.RemoveAt(i);
                            }
                        }
                        else
                        {
                            // no category info available in table — can't filter; warn
                            // continue showing all foods
                            MessageBox.Show("Bảng Food không có cột liên kết nhóm (không thể lọc theo nhóm). Hiển thị tất cả món.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    // Detect garbled data (contains '?' or replacement char)
                    bool garbled = false;
                    foreach (DataRow r in dt.Rows)
                    {
                        if (dt.Columns.Contains("Name") && r["Name"] != DBNull.Value)
                        {
                            var s = r["Name"].ToString();
                            if (s.IndexOf('?') >= 0 || s.IndexOf('�') >= 0) { garbled = true; break; }
                        }
                        if (dt.Columns.Contains("Notes") && r["Notes"] != DBNull.Value)
                        {
                            var s = r["Notes"].ToString();
                            if (s.IndexOf('?') >= 0 || s.IndexOf('�') >= 0) { garbled = true; break; }
                        }
                    }

                    // Ensure display columns exist in DataTable so binding works
                    if (!dt.Columns.Contains("Unit"))
                        dt.Columns.Add("Unit", typeof(string));
                    if (!dt.Columns.Contains("FoodCategoryID"))
                        dt.Columns.Add("FoodCategoryID", typeof(int));
                    if (!dt.Columns.Contains("Price"))
                        dt.Columns.Add("Price", typeof(decimal));
                    if (!dt.Columns.Contains("Notes"))
                        dt.Columns.Add("Notes", typeof(string));

                    // Thiết lập DataGridView chỉ có các cột tiếng Việt mong muốn
                    dgvFood.AutoGenerateColumns = false;
                    dgvFood.Columns.Clear();

                    // Mã món (ID) - keep as DB ID but also add a sequential STT column before it
                    var colNo = new DataGridViewTextBoxColumn();
                    colNo.HeaderText = "STT";
                    colNo.Name = "colNo";
                    colNo.ReadOnly = true;
                    colNo.Width = 60;
                    dgvFood.Columns.Add(colNo);

                    var colId = new DataGridViewTextBoxColumn();
                    colId.DataPropertyName = "ID";
                    colId.HeaderText = "Mã món";
                    colId.Name = "colID";
                    colId.ReadOnly = true;
                    dgvFood.Columns.Add(colId);

                    // Tên món
                    var colName = new DataGridViewTextBoxColumn();
                    colName.DataPropertyName = "Name";
                    colName.HeaderText = "Tên món";
                    colName.Name = "colName";
                    dgvFood.Columns.Add(colName);

                    // Đơn vị tính
                    var colUnit = new DataGridViewTextBoxColumn();
                    colUnit.DataPropertyName = "Unit";
                    colUnit.HeaderText = "Đơn vị tính";
                    colUnit.Name = "colUnit";
                    dgvFood.Columns.Add(colUnit);

                    // Mã nhóm
                    var colCategory = new DataGridViewTextBoxColumn();
                    colCategory.DataPropertyName = "FoodCategoryID";
                    colCategory.HeaderText = "Mã nhóm";
                    colCategory.Name = "colCategory";
                    colCategory.ReadOnly = true;
                    dgvFood.Columns.Add(colCategory);

                    // Đơn giá (numeric)
                    var colPrice = new DataGridViewTextBoxColumn();
                    colPrice.DataPropertyName = "Price";
                    colPrice.HeaderText = "Đơn giá";
                    colPrice.Name = "colPrice";
                    colPrice.ValueType = typeof(decimal);
                    colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvFood.Columns.Add(colPrice);

                    // Ghi chú (Notes)
                    var colNotes = new DataGridViewTextBoxColumn();
                    colNotes.DataPropertyName = "Notes";
                    colNotes.HeaderText = "Ghi chú";
                    colNotes.Name = "colNotes";
                    dgvFood.Columns.Add(colNotes);

                    // Gán nguồn dữ liệu
                    dgvFood.DataSource = dt;

                    // If garbled detected, prompt user to export for manual fix
                    if (garbled)
                    {
                        // Automatically open export SaveFileDialog (no extra confirmation)
                        ExportFoodDataTableToCsv(dt, $"Food_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
                    }

                    // Populate STT after binding
                    dgvFood.DataBindingComplete -= DgvFood_DataBindingComplete;
                    dgvFood.DataBindingComplete += DgvFood_DataBindingComplete;

                    // Save the categoryID into Tag for Save/Delete operations
                    dgvFood.Tag = categoryID;

                    // Attach handlers for validation and input
                    dgvFood.EditingControlShowing -= DgvFood_EditingControlShowing;
                    dgvFood.EditingControlShowing += DgvFood_EditingControlShowing;
                    dgvFood.CellValidating -= DgvFood_CellValidating;
                    dgvFood.CellValidating += DgvFood_CellValidating;

                }

                sqliteConnection.Close();
            }
        }

        // New: load all foods without filtering by category
        public void LoadAllFoods()
        {
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString))
            {
                sqliteConnection.Open();

                // Inspect Food table schema
                var available = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var pragma = sqliteConnection.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA table_info('Food')";
                    using (var adapter = new SQLiteDataAdapter(pragma))
                    {
                        var schema = new DataTable();
                        try
                        {
                            adapter.Fill(schema);
                            foreach (DataRow r in schema.Rows)
                            {
                                var nm = r["name"] as string;
                                if (!string.IsNullOrEmpty(nm))
                                    available.Add(nm);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi đọc cấu trúc bảng Food: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // Required columns we want to show
                var wanted = new[] { "ID", "Name", "Unit", "FoodCategoryID", "Price", "Notes" };

                // Build select list of existing columns
                var selectCols = new System.Collections.Generic.List<string>();
                foreach (var w in wanted)
                {
                    if (available.Contains(w))
                        selectCols.Add("f." + w + " AS " + w);
                }

                // If ID or Name missing, abort
                if (!available.Contains("ID") || !available.Contains("Name"))
                {
                    MessageBox.Show("Bảng Food thiếu cột ID hoặc Name. Không thể hiển thị danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (selectCols.Count == 0)
                {
                    selectCols.Add("f.ID AS ID");
                    selectCols.Add("f.Name AS Name");
                }

                string selectList = string.Join(", ", selectCols);
                string sql = "SELECT " + selectList + " FROM Food f ORDER BY f.ID";

                using (var selectCmd = sqliteConnection.CreateCommand())
                {
                    selectCmd.CommandText = sql;

                    var adapter = new SQLiteDataAdapter(selectCmd);
                    var dt = new DataTable();
                    try
                    {
                        adapter.Fill(dt);

                        if (dt.Columns.Contains("ID"))
                        {
                            try { dt.Columns["ID"].AllowDBNull = true; } catch { }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Ensure display columns exist in DataTable so binding works
                    if (!dt.Columns.Contains("Unit"))
                        dt.Columns.Add("Unit", typeof(string));
                    if (!dt.Columns.Contains("FoodCategoryID"))
                        dt.Columns.Add("FoodCategoryID", typeof(int));
                    if (!dt.Columns.Contains("Price"))
                        dt.Columns.Add("Price", typeof(decimal));
                    if (!dt.Columns.Contains("Notes"))
                        dt.Columns.Add("Notes", typeof(string));

                    // Thiết lập DataGridView chỉ có các cột tiếng Việt mong muốn
                    dgvFood.AutoGenerateColumns = false;
                    dgvFood.Columns.Clear();

                    // Mã món (ID) - keep as DB ID but also add a sequential STT column before it
                    var colNo = new DataGridViewTextBoxColumn();
                    colNo.HeaderText = "STT";
                    colNo.Name = "colNo";
                    colNo.ReadOnly = true;
                    colNo.Width = 60;
                    dgvFood.Columns.Add(colNo);

                    var colId = new DataGridViewTextBoxColumn();
                    colId.DataPropertyName = "ID";
                    colId.HeaderText = "Mã món";
                    colId.Name = "colID";
                    colId.ReadOnly = true;
                    dgvFood.Columns.Add(colId);

                    // Tên món
                    var colName = new DataGridViewTextBoxColumn();
                    colName.DataPropertyName = "Name";
                    colName.HeaderText = "Tên món";
                    colName.Name = "colName";
                    dgvFood.Columns.Add(colName);

                    // Đơn vị tính
                    var colUnit = new DataGridViewTextBoxColumn();
                    colUnit.DataPropertyName = "Unit";
                    colUnit.HeaderText = "Đơn vị tính";
                    colUnit.Name = "colUnit";
                    dgvFood.Columns.Add(colUnit);

                    // Mã nhóm
                    var colCategory = new DataGridViewTextBoxColumn();
                    colCategory.DataPropertyName = "FoodCategoryID";
                    colCategory.HeaderText = "Mã nhóm";
                    colCategory.Name = "colCategory";
                    colCategory.ReadOnly = true;
                    dgvFood.Columns.Add(colCategory);

                    // Đơn giá (numeric)
                    var colPrice = new DataGridViewTextBoxColumn();
                    colPrice.DataPropertyName = "Price";
                    colPrice.HeaderText = "Đơn giá";
                    colPrice.Name = "colPrice";
                    colPrice.ValueType = typeof(decimal);
                    colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvFood.Columns.Add(colPrice);

                    // Ghi chú (Notes)
                    var colNotes = new DataGridViewTextBoxColumn();
                    colNotes.DataPropertyName = "Notes";
                    colNotes.HeaderText = "Ghi chú";
                    colNotes.Name = "colNotes";
                    dgvFood.Columns.Add(colNotes);

                    dgvFood.DataSource = dt;

                    dgvFood.DataBindingComplete -= DgvFood_DataBindingComplete;
                    dgvFood.DataBindingComplete += DgvFood_DataBindingComplete;

                    dgvFood.Tag = 0; // indicate all

                    dgvFood.EditingControlShowing -= DgvFood_EditingControlShowing;
                    dgvFood.EditingControlShowing += DgvFood_EditingControlShowing;
                    dgvFood.CellValidating -= DgvFood_CellValidating;
                    dgvFood.CellValidating += DgvFood_CellValidating;
                }

                sqliteConnection.Close();
            }
        }

        private void DgvFood_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvFood.CurrentCell == null)
                return;

            // Only for Price column
            if (dgvFood.CurrentCell.OwningColumn.Name == "colPrice")
            {
                if (e.Control is TextBox tb)
                {
                    tb.KeyPress -= PriceTextBox_KeyPress;
                    tb.KeyPress += PriceTextBox_KeyPress;
                }
            }
            else
            {
                if (e.Control is TextBox tb)
                    tb.KeyPress -= PriceTextBox_KeyPress;
            }
        }

        private void PriceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            var culture = CultureInfo.CurrentCulture;
            string dec = culture.NumberFormat.NumberDecimalSeparator;
            string group = culture.NumberFormat.NumberGroupSeparator;

            // allow control, digits
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            // allow decimal separator and group separator
            if (e.KeyChar.ToString() == dec || e.KeyChar.ToString() == group)
            {
                // ensure only one decimal separator
                var tb = sender as TextBox;
                if (tb != null && tb.Text.Contains(dec) && e.KeyChar.ToString() == dec)
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            // otherwise block
            e.Handled = true;
        }

        private void DgvFood_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            var col = dgvFood.Columns[e.ColumnIndex];
            if (col.Name != "colPrice")
                return;

            var culture = CultureInfo.CurrentCulture;
            string value = e.FormattedValue?.ToString();
            if (string.IsNullOrWhiteSpace(value))
                return; // allow empty

            if (!decimal.TryParse(value, NumberStyles.Number, culture, out decimal d))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        private void dgvFood_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            // Save changes from dgvFood to Food table
            if (!(dgvFood.DataSource is DataTable dt))
                return;

            // Build summary of changes
            int added = 0, modified = 0;
            var addedNames = new System.Text.StringBuilder();
            var modNames = new System.Text.StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                    continue;

                if (row.RowState == DataRowState.Added)
                {
                    added++;
                    addedNames.AppendLine(row["Name"]?.ToString());
                }
                else if (row.RowState == DataRowState.Modified)
                {
                    modified++;
                    modNames.AppendLine(row["Name"]?.ToString());
                }
            }

            if (added == 0 && modified == 0)
            {
                MessageBox.Show("Không có thay đổi để lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var msg = $"Bạn sắp lưu {added} mục mới và {modified} mục sửa đổi.\n";
            if (added > 0)
                msg += "Mục mới:\n" + addedNames.ToString();
            if (modified > 0)
                msg += "\nMục sửa:\n" + modNames.ToString();
            msg += "\nBạn có muốn tiếp tục?";

            var res = MessageBox.Show(msg, "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes)
                return;

            // Validate Price column values are numeric (final check)
            var culture2 = CultureInfo.CurrentCulture;
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Unchanged || row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                    continue;

                object priceObj = row["Price"];
                if (priceObj == null || priceObj == System.DBNull.Value)
                    continue; // allow empty

                var priceStr = priceObj.ToString();
                if (string.IsNullOrWhiteSpace(priceStr))
                    continue;

                if (!decimal.TryParse(priceStr, NumberStyles.Number, culture2, out _))
                {
                    MessageBox.Show($"Giá trị Đơn giá không hợp lệ: '{priceStr}'. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            int categoryID = (int)dgvFood.Tag;
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // Read Food table schema once to adapt INSERT/UPDATE statements
                var available = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var pragma = conn.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA table_info('Food')";
                    using (var adapter = new SQLiteDataAdapter(pragma))
                    {
                        var schema = new DataTable();
                        adapter.Fill(schema);
                        foreach (DataRow r in schema.Rows)
                        {
                            var nm = r["name"] as string;
                            if (!string.IsNullOrEmpty(nm))
                                available.Add(nm);
                        }
                    }
                }

                // Determine FK column name in Food table
                string fkColumn = null;
                var fkCandidates = new[] { "FoodCategoryID", "CategoryID", "CategoryId", "Category" };
                foreach (var c in fkCandidates)
                {
                    if (available.Contains(c))
                    {
                        fkColumn = c;
                        break;
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    // Skip DataRows that are Deleted (or Detached) to avoid DeletedRowInaccessibleException
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    if (row.RowState == DataRowState.Unchanged)
                        continue;

                    object idObj = row["ID"];
                    bool isNew = idObj == null || idObj == System.DBNull.Value || string.IsNullOrWhiteSpace(idObj.ToString());

                    if (isNew)
                    {
                        // Build INSERT using only available columns
                        var cols = new List<string>();
                        var paramNames = new List<string>();
                        var parameters = new List<SQLiteParameter>();

                        if (available.Contains("Name"))
                        {
                            cols.Add("Name");
                            paramNames.Add("@Name");
                            parameters.Add(new SQLiteParameter("@Name", row["Name"] ?? string.Empty));
                        }
                        if (available.Contains("Unit"))
                        {
                            cols.Add("Unit");
                            paramNames.Add("@Unit");
                            parameters.Add(new SQLiteParameter("@Unit", row["Unit"] ?? string.Empty));
                        }
                        if (!string.IsNullOrEmpty(fkColumn) && available.Contains(fkColumn))
                        {
                            cols.Add(fkColumn);
                            paramNames.Add("@CategoryID");
                            parameters.Add(new SQLiteParameter("@CategoryID", categoryID));
                        }
                        if (available.Contains("Price"))
                        {
                            cols.Add("Price");
                            paramNames.Add("@Price");
                            // ensure numeric
                            parameters.Add(new SQLiteParameter("@Price", row["Price"] == DBNull.Value ? 0 : row["Price"]));
                        }
                        if (available.Contains("Notes"))
                        {
                            cols.Add("Notes");
                            paramNames.Add("@Notes");
                            parameters.Add(new SQLiteParameter("@Notes", row["Notes"] ?? string.Empty));
                        }

                        if (cols.Count == 0)
                        {
                            MessageBox.Show("Không có cột phù hợp để chèn vào Food.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            conn.Close();
                            return;
                        }

                        string sql = $"INSERT INTO Food ({string.Join(", ", cols)}) VALUES ({string.Join(", ", paramNames)})";
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = sql;
                            foreach (var p in parameters)
                                cmd.Parameters.Add(p);

                            try
                            {
                                cmd.ExecuteNonQuery();

                                // Retrieve last inserted row id and update DataRow so grid shows correct ID immediately
                                using (var lastCmd = conn.CreateCommand())
                                {
                                    lastCmd.CommandText = "SELECT last_insert_rowid()";
                                    object lastObj = lastCmd.ExecuteScalar();
                                    if (lastObj != null && lastObj != DBNull.Value)
                                    {
                                        long last = Convert.ToInt64(lastObj);
                                        try
                                        {
                                            row["ID"] = Convert.ToInt32(last);
                                        }
                                        catch { row["ID"] = last; }

                                        // Mark row as unchanged now
                                        row.AcceptChanges();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                var sb = new System.Text.StringBuilder();
                                sb.AppendLine("Lỗi khi chèn món:");
                                sb.AppendLine(ex.Message);
                                sb.AppendLine("SQL: " + cmd.CommandText);
                                foreach (SQLiteParameter p in cmd.Parameters)
                                {
                                    sb.AppendLine($"{p.ParameterName} = {p.Value}");
                                }
                                MessageBox.Show(sb.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                conn.Close();
                                return;
                            }
                        }
                    }
                    else
                    {
                        // Build UPDATE using only available updatable columns
                        var setParts = new List<string>();
                        var parameters = new List<SQLiteParameter>();

                        if (available.Contains("Name"))
                        {
                            setParts.Add("Name = @Name");
                            parameters.Add(new SQLiteParameter("@Name", row["Name"] ?? string.Empty));
                        }
                        if (available.Contains("Unit"))
                        {
                            setParts.Add("Unit = @Unit");
                            parameters.Add(new SQLiteParameter("@Unit", row["Unit"] ?? string.Empty));
                        }
                        if (available.Contains("Price"))
                        {
                            setParts.Add("Price = @Price");
                            parameters.Add(new SQLiteParameter("@Price", row["Price"] == DBNull.Value ? 0 : row["Price"]));
                        }
                        if (available.Contains("Notes"))
                        {
                            setParts.Add("Notes = @Notes");
                            parameters.Add(new SQLiteParameter("@Notes", row["Notes"] ?? string.Empty));
                        }

                        if (setParts.Count == 0)
                        {
                            // nothing to update
                            continue;
                        }

                        string sql = $"UPDATE Food SET {string.Join(", ", setParts)} WHERE ID = @ID";
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = sql;
                            foreach (var p in parameters)
                                cmd.Parameters.Add(p);
                            cmd.Parameters.AddWithValue("@ID", idObj);

                            try
                            {
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                var sb = new System.Text.StringBuilder();
                                sb.AppendLine("Lỗi khi cập nhật món:");
                                sb.AppendLine(ex.Message);
                                sb.AppendLine("SQL: " + cmd.CommandText);
                                foreach (SQLiteParameter p in cmd.Parameters)
                                {
                                    sb.AppendLine($"{p.ParameterName} = {p.Value}");
                                }
                                MessageBox.Show(sb.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                conn.Close();
                                return;
                            }
                        }
                    }
                }

                conn.Close();
            }

            // Reload data to refresh IDs and states
            LoadFood((int)dgvFood.Tag);
        }

        private void btnDelete_Click(object sender, System.EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0)
                return;

            var dgvr = dgvFood.SelectedRows[0];
            if (dgvr == null)
                return;

            // If it's the new row placeholder, just remove it
            if (dgvr.IsNewRow)
            {
                dgvFood.Rows.Remove(dgvr);
                return;
            }

            // Confirm delete
            var res = MessageBox.Show("Bạn có chắc muốn xóa món này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res != DialogResult.Yes)
                return;

            // Try to get ID from the column named colID (or by DataPropertyName = "ID")
            object idObj = null;
            if (dgvFood.Columns.Contains("colID"))
            {
                idObj = dgvr.Cells["colID"].Value;
            }
            else
            {
                // find column whose DataPropertyName is ID
                foreach (DataGridViewColumn c in dgvFood.Columns)
                {
                    if (string.Equals(c.DataPropertyName, "ID", StringComparison.OrdinalIgnoreCase))
                    {
                        idObj = dgvr.Cells[c.Index].Value;
                        break;
                    }
                }
            }

            // If no ID (new/unpersisted row) -> remove from DataTable / grid
            if (idObj == null || idObj == DBNull.Value || string.IsNullOrWhiteSpace(idObj.ToString()))
            {
                // If bound to a DataRowView, delete the underlying DataRow
                if (dgvr.DataBoundItem is DataRowView drv)
                {
                    try
                    {
                        drv.Row.Delete();
                    }
                    catch
                    {
                        // fallback: remove grid row
                        dgvFood.Rows.Remove(dgvr);
                    }
                }
                else
                {
                    dgvFood.Rows.Remove(dgvr);
                }

                return;
            }

            int id = System.Convert.ToInt32(idObj);
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Food WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }

            // Reload
            LoadFood((int)dgvFood.Tag);
        }

        private void DgvFood_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                for (int i = 0; i < dgvFood.Rows.Count; i++)
                {
                    var row = dgvFood.Rows[i];
                    if (row.IsNewRow) continue;
                    if (dgvFood.Columns.Contains("colNo"))
                        row.Cells["colNo"].Value = i + 1;
                }
            }
            catch
            {
                // ignore
            }
        }

        // New: handle checkout -> open BillsForm
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            var f = new BillsForm();
            f.ShowDialog(this);
        }

        // Context menu: show variants for selected food
        private void mnuViewVariants_Click(object sender, EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0) return;
            var row = dgvFood.SelectedRows[0];
            object idObj = null;
            if (dgvFood.Columns.Contains("colID")) idObj = row.Cells["colID"].Value;
            else if (row.Cells.Count > 0) idObj = row.Cells[0].Value;
            if (idObj == null || idObj == DBNull.Value) return;
            int id = Convert.ToInt32(idObj);

            // For now show a simple MessageBox — replace with a VariantForm if desired
            MessageBox.Show($"Xem các biến thể cho món ID={id}", "Biến thể", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuDeleteContext_Click(object sender, EventArgs e)
        {
            // reuse btnDelete_Click logic
            btnDelete_Click(sender, e);
        }

        // Add handler to capture right-click row selection
        private void dgvFood_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dgvFood.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvFood.ClearSelection();
                    dgvFood.Rows[hit.RowIndex].Selected = true;
                }
            }
        }
    }
}
