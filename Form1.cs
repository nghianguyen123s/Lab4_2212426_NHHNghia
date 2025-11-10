using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using System.Globalization;
using Lab4_2212426_NHHNghia;

namespace Lab4_2212426_NHHNghia
{
    public partial class Form1 : Form
    {
        // Flags to manage programmatic vs user edits of txtType
        private bool suppressTypeTextChanged = false;
        private bool typeEditedByUser = false;

        public Form1()
        {
            InitializeComponent();

            // Ensure controls use a Unicode-capable font so Vietnamese renders if data is correct
            try
            {
                var uniFont = new Font("Segoe UI", 9F);
                if (lvCategory != null) lvCategory.Font = uniFont;
                if (txtName != null) txtName.Font = uniFont;
                if (txtType != null) txtType.Font = uniFont;
            }
            catch { }

            // Hook up event handlers
            txtName.TextChanged += TxtName_TextChanged;
            txtType.TextChanged += TxtType_TextChanged;

            // Ensure update button disabled initially
            btnUpdate.Enabled = false;

            // Auto-load categories on form show
            try
            {
                // If btnLoad exists, invoke its click handler to populate lvCategory
                btnLoad?.PerformClick();
            }
            catch { }
        }

        private string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var formD = input.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }

            var cleaned = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
            // Replace multiple non-letter/digit with single space
            cleaned = Regex.Replace(cleaned, "[^a-z0-9]+", " ");
            cleaned = cleaned.Trim();
            return cleaned;
        }

        private bool IsDrink(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string norm = NormalizeText(name);

            // Multi-word phrases to check inside normalized text
            string[] multiWord = new[] { "nuoc ep", "tra sua", "ca phe", "nuoc chanh" };
            foreach (var phrase in multiWord)
            {
                // match whole phrase with word boundaries to avoid partial matches
                if (Regex.IsMatch(norm, "\\b" + Regex.Escape(phrase) + "\\b"))
                    return true;
            }

            // Single-word keywords
            string[] keywords = new[]
            {
                "thuc", "uong", // non-accented forms
                "soda", "chanh", "nuoc", "tra", "sua", "cafe", "coffee",
                "juice", "bia", "ruou", "pepsi", "coke", "cola", "lemon", "lemonade", "smoothie", "sinh to", "sinhto"
            };

            // Check keywords with word boundaries
            foreach (var kw in keywords)
            {
                if (Regex.IsMatch(norm, "\\b" + Regex.Escape(kw) + "\\b"))
                    return true;
            }

            return false;
        }

        private void lvCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvCategory.SelectedItems.Count == 0)
                return;

            // Lấy thông tin từ mục được chọn trong ListView
            ListViewItem item = lvCategory.SelectedItems[0];

            // Hiển thị thông tin vào các ô nhập
            suppressTypeTextChanged = true;
            txtName.Text = item.SubItems[1].Text; // Tên món ăn
            txtType.Text = item.SubItems[2].Text; // Loại
            suppressTypeTextChanged = false;

            // Lưu ID của món ăn được chọn
            selectedID = item.SubItems[0].Text; // Mã loại
            btnUpdate.Enabled = true; // Kích hoạt nút cập nhật

            // Reset user edit flag because we just populated from DB
            typeEditedByUser = false;
        }

        private void TxtType_TextChanged(object sender, EventArgs e)
        {
            // If this change was caused programmatically, do not mark as user edit
            if (suppressTypeTextChanged)
                return;

            // Otherwise the user edited the Type box
            typeEditedByUser = true;
        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            // Derive Type from Name: food (món ăn) -> 1, drink (thức uống) -> 0
            // Only auto-derive when the user hasn't edited Type manually
            if (typeEditedByUser)
                return;

            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                suppressTypeTextChanged = true;
                txtType.Text = string.Empty;
                suppressTypeTextChanged = false;
                return;
            }

            string derived = IsDrink(name) ? "0" : "1";
            suppressTypeTextChanged = true;
            txtType.Text = derived;
            suppressTypeTextChanged = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            // Tạo chuỗi kết nối tới cơ sở dữ liệu SQLite
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";

            // Tạo đối tượng kết nối
            SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString);

            // Tạo đối tượng truy vấn
            SQLiteCommand sqliteCommand = sqliteConnection.CreateCommand();

            // Thiết lập lệnh truy vấn cho đối tượng Command
            string query = "SELECT ID, Name, Type FROM Category";
            sqliteCommand.CommandText = query;

            // Mở kết nối tới cơ sở dữ liệu
            sqliteConnection.Open();

            // Thực thi lệnh bằng phương thức ExecuteReader
            SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();

            // Gọi hàm hiển thị dữ liệu lên màn hình
            this.DisplayCategory(sqliteDataReader);

            // Đóng kết nối
            sqliteConnection.Close();
        }

        private void DisplayCategory(SQLiteDataReader reader)
        {
            // Xóa tất cả các dòng hiện tại
            lvCategory.Items.Clear();

            // Đọc một dòng dữ liệu
            while (reader.Read())
            {
                // Tạo một dòng mới trong ListView
                ListViewItem item = new ListViewItem(reader["ID"].ToString());

                // Thêm dòng mới vào ListView
                lvCategory.Items.Add(item);

                // Bổ sung các thông tin khác cho ListViewItem
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Type"].ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate: Name is required
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm.");
                return;
            }

            // Determine expected type from name
            string expectedType = IsDrink(txtName.Text) ? "0" : "1";

            // If user provided Type, validate it matches expected; otherwise derive it
            string providedType = txtType.Text?.Trim();
            string finalType;
            if (string.IsNullOrEmpty(providedType))
            {
                finalType = expectedType;
            }
            else
            {
                // Validate provided value
                if (providedType != "0" && providedType != "1")
                {
                    MessageBox.Show("Giá trị 'Type' không hợp lệ. Chỉ chấp nhận '0' (thức uống) hoặc '1' (món ăn)." );
                    return;
                }

                // If user edited type but it contradicts auto-detection, block and show message
                if (typeEditedByUser && providedType != expectedType)
                {
                    string detected = expectedType == "0" ? "thức uống" : "món ăn";
                    MessageBox.Show($"Tên '{txtName.Text}' được nhận diện là '{detected}'. Vui lòng để Type tương ứng hoặc sửa tên.");
                    return;
                }

                finalType = providedType;
            }

            // Tạo đối tượng kết nối đến cơ sở dữ liệu SQLite
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString);

            // Tạo đối tượng thực thi lệnh
            SQLiteCommand sqliteCommand = sqliteConnection.CreateCommand();

            // Thiết lập lệnh truy vấn cho đối tượng Command
            sqliteCommand.CommandText = "INSERT INTO Category (Name, [Type]) " +
                                        "VALUES (@Name, @Type)";

            // Thêm tham số vào câu lệnh
            sqliteCommand.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            sqliteCommand.Parameters.AddWithValue("@Type", finalType);

            // Mở kết nối đến cơ sở dữ liệu SQLite
            sqliteConnection.Open();

            // Thực thi lệnh SQL
            int numOfRowsEffected = sqliteCommand.ExecuteNonQuery();

            // Đóng kết nối
            sqliteConnection.Close();

            // Kiểm tra kết quả của lệnh SQL
            if (numOfRowsEffected == 1)
            {
                // Thông báo thêm thành công
                MessageBox.Show("Thêm nhóm thành công");

                // Tải lại dữ liệu
                btnLoad.PerformClick();

                // Xóa các ô nhập
                suppressTypeTextChanged = true;
                txtName.Text = "";
                txtType.Text = "";
                suppressTypeTextChanged = false;

                // Reset user edit flag
                typeEditedByUser = false;
            }
            else
            {
                // Thông báo lỗi khi thêm
                MessageBox.Show("Đã có lỗi xảy ra. Vui lòng thử lại");
            }
        }
        private string selectedID;
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure an item is selected
            if (string.IsNullOrEmpty(selectedID))
            {
                MessageBox.Show("Vui lòng chọn một nhóm để cập nhật.");
                return;
            }

            // Validate: Name is required
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm trước khi cập nhật.");
                return;
            }

            // Determine expected type from name
            string expectedType = IsDrink(txtName.Text) ? "0" : "1";

            // Determine provided/derived type
            string providedType = txtType.Text?.Trim();
            string finalType;
            if (string.IsNullOrEmpty(providedType))
            {
                finalType = expectedType;
            }
            else
            {
                if (providedType != "0" && providedType != "1")
                {
                    MessageBox.Show("Giá trị 'Type' không hợp lệ. Chỉ chấp nhận '0' (thức uống) hoặc '1' (món ăn).");
                    return;
                }

                // If user edited type and it contradicts auto-detection, block and show message
                if (typeEditedByUser && providedType != expectedType)
                {
                    string detected = expectedType == "0" ? "thức uống" : "món ăn";
                    MessageBox.Show($"Tên '{txtName.Text}' được nhận diện là '{detected}'. Vui lòng để Type tương ứng hoặc sửa tên.");
                    return;
                }

                finalType = providedType;
            }

            // Reflect final type into box programmatically
            suppressTypeTextChanged = true;
            txtType.Text = finalType;
            suppressTypeTextChanged = false;
            typeEditedByUser = false; // reset after update

            // Tạo đối tượng kết nối đến cơ sở dữ liệu SQLite
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString);

            // Tạo đối tượng thực thi lệnh
            SQLiteCommand sqliteCommand = sqliteConnection.CreateCommand();

            // Thiết lập lệnh SQL để cập nhật dữ liệu
            sqliteCommand.CommandText = "UPDATE Category SET Name = @Name, [Type] = @Type WHERE ID = @ID";

            // Thêm tham số vào câu lệnh
            sqliteCommand.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            sqliteCommand.Parameters.AddWithValue("@Type", finalType);
            sqliteCommand.Parameters.AddWithValue("@ID", selectedID); // selectedID là ID đã được chọn từ ListView

            // Mở kết nối đến cơ sở dữ liệu SQLite
            sqliteConnection.Open();

            // Thực thi lệnh SQL
            int numOfRowsEffected = sqliteCommand.ExecuteNonQuery();

            // Đóng kết nối
            sqliteConnection.Close();

            // Kiểm tra kết quả của lệnh SQL
            if (numOfRowsEffected == 1)
            {
                // Thông báo cập nhật thành công
                MessageBox.Show("Cập nhật nhóm thành công");

                // Tải lại dữ liệu
                btnLoad.PerformClick();

                // Xóa các ô nhập
                suppressTypeTextChanged = true;
                txtName.Text = "";
                txtType.Text = "";
                suppressTypeTextChanged = false;
                btnUpdate.Enabled = false;
            }
            else
            {
                // Thông báo lỗi khi cập nhật
                MessageBox.Show("Đã có lỗi xảy ra. Vui lòng thử lại");
            }
        }

        private void lvCategory_Click(object sender, EventArgs e)
        {
            // Kept for compatibility; real handler is SelectedIndexChanged
            lvCategory_SelectedIndexChanged(sender, e);
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng đã chọn mục nào trong ListView chưa
            if (lvCategory.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món ăn để xóa.");
                return;
            }

            // Tạo đối tượng kết nối đến cơ sở dữ liệu SQLite
            string connectionString = "Data Source=RestaurantManagement.db;Version=3;";
            SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString);

            // Tạo đối tượng thực thi lệnh
            SQLiteCommand sqliteCommand = sqliteConnection.CreateCommand();

            // Lấy ID của món ăn cần xóa từ mục đã chọn trong ListView
            string selectedCategoryID = lvCategory.SelectedItems[0].SubItems[0].Text; // Mã loại

            // Thiết lập lệnh SQL để xóa món ăn khỏi bảng Category
            sqliteCommand.CommandText = "DELETE FROM Category WHERE ID = @ID";

            // Thêm tham số vào câu lệnh
            sqliteCommand.Parameters.AddWithValue("@ID", selectedCategoryID);

            // Mở kết nối đến cơ sở dữ liệu SQLite
            sqliteConnection.Open();

            // Thực thi lệnh SQL DELETE
            int numOfRowsEffected = sqliteCommand.ExecuteNonQuery();

            // Đóng kết nối
            sqliteConnection.Close();

            // Kiểm tra kết quả của lệnh SQL
            if (numOfRowsEffected == 1)
            {
                // Cập nhật lại ListView sau khi xóa
                ListViewItem item = lvCategory.SelectedItems[0];
                lvCategory.Items.Remove(item);

                // Thông báo xóa thành công
                MessageBox.Show("Món ăn đã được xóa thành công.");

                // Disable các ô nhập và nút cập nhật
                btnUpdate.Enabled = false;
                suppressTypeTextChanged = true;
                txtName.Text = "";
                txtType.Text = "";
                suppressTypeTextChanged = false;
            }
            else
            {
                // Thông báo lỗi khi không xóa được
                MessageBox.Show("Đã có lỗi xảy ra. Vui lòng thử lại");
            }
        }

        private void tsmViewFood_Click(object sender, EventArgs e)
        {
            if (lvCategory.SelectedItems.Count > 0)
            {
                // Lấy categoryID từ ListView
                var raw = lvCategory.SelectedItems[0].SubItems[0].Text;
                if (!int.TryParse(raw, out int categoryId))
                {
                    // Show debug info and fallback to load all foods
                    MessageBox.Show($"Mã nhóm không hợp lệ: '{raw}'. Hiển thị tất cả món.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    var foodFormAll = new FoodForm();
                    foodFormAll.Show();
                    foodFormAll.LoadAllFoods();
                    return;
                }

                // Open FoodForm for the specific category, but verify the category exists
                try
                {
                    var foodForm = new FoodForm();
                    foodForm.Show(); // Hiển thị FoodForm
                    foodForm.LoadFood(categoryId); // Gọi phương thức LoadFood
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở danh sách món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhóm món ăn.");
            }
        }

        private void btnBills_Click(object sender, EventArgs e)
        {
            BillsForm billsForm = new BillsForm();
            billsForm.ShowDialog(this);
        }

        private void mnuAccounts_Click(object sender, EventArgs e)
        {
            AccountManager am = new AccountManager();
            am.ShowDialog(this);
        }

        private void btnMainTables_Click(object sender, EventArgs e)
        {
            var mf = new MainForm();
            mf.ShowDialog(this);
        }
    }
}


