using System;
using System.Windows.Forms;
using System.Data;

namespace Lab4_2212426_NHHNghia
{
    public class AccountEditForm : Form
    {
        private TextBox txtUser;
        private TextBox txtDisplay;
        private TextBox txtPassword;
        private CheckBox chkActive;
        private ComboBox cbGroup;
        private Button btnOk;
        private Button btnCancel;

        public string UserName { get => txtUser.Text; set => txtUser.Text = value; }
        public string DisplayName { get => txtDisplay.Text; set => txtDisplay.Text = value; }
        public string Password { get => txtPassword.Text; set => txtPassword.Text = value; }
        public bool Active { get => chkActive.Checked; set => chkActive.Checked = value; }
        public int? GroupId { get; set; }

        public AccountEditForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Thông tin tài khoản";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblUser = new Label() { Location = new System.Drawing.Point(12, 12), Text = "Tài khoản" };
            txtUser = new TextBox() { Location = new System.Drawing.Point(120, 10), Width = 240 };
            var lblDisplay = new Label() { Location = new System.Drawing.Point(12, 44), Text = "Tên hiển thị" };
            txtDisplay = new TextBox() { Location = new System.Drawing.Point(120, 42), Width = 240 };
            var lblPwd = new Label() { Location = new System.Drawing.Point(12, 76), Text = "Mật khẩu" };
            txtPassword = new TextBox() { Location = new System.Drawing.Point(120, 74), Width = 240 };
            chkActive = new CheckBox() { Location = new System.Drawing.Point(120, 106), Text = "Kích hoạt" };
            cbGroup = new ComboBox() { Location = new System.Drawing.Point(120, 136), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };

            btnOk = new Button() { Location = new System.Drawing.Point(120, 176), Text = "OK", DialogResult = DialogResult.OK };
            btnCancel = new Button() { Location = new System.Drawing.Point(220, 176), Text = "Cancel", DialogResult = DialogResult.Cancel };

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblDisplay);
            this.Controls.Add(txtDisplay);
            this.Controls.Add(lblPwd);
            this.Controls.Add(txtPassword);
            this.Controls.Add(chkActive);
            this.Controls.Add(cbGroup);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            // Load groups into cbGroup
            cbGroup.Items.Add(new ComboBoxItem { Text = "(none)", Value = null });
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new System.Data.SQLite.SQLiteConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = "SELECT ID, Name FROM AccountGroup";
                    var adapter = new System.Data.SQLite.SQLiteDataAdapter(cmd);
                    var dt = new System.Data.DataTable();
                    adapter.Fill(dt);
                    foreach (DataRow r in dt.Rows)
                    {
                        cbGroup.Items.Add(new ComboBoxItem { Text = r["Name"].ToString(), Value = r["ID"] });
                    }
                }
                catch
                {
                }
            }
            cbGroup.SelectedIndex = 0;

            btnOk.Click += (s, e) =>
            {
                // Set GroupId
                if (cbGroup.SelectedItem is ComboBoxItem it && it.Value != null) GroupId = (int)it.Value;
                else GroupId = null;
            };
        }
    }
}
