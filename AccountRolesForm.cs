using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public partial class AccountRolesForm : Form
    {
        private int accountId;

        public AccountRolesForm(int accountId)
        {
            this.accountId = accountId;
            InitializeComponent();
            // Do not call LoadRoles here to avoid design-time DB access
            this.Load += AccountRolesForm_Load;
        }

        private void AccountRolesForm_Load(object sender, EventArgs e)
        {
            LoadRoles();
        }

        private void LoadRoles()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT ar.ID, r.Name AS RoleName, ar.Active
                                    FROM AccountRole ar
                                    JOIN Role r ON ar.RoleID = r.ID
                                    WHERE ar.AccountID = @acc";
                cmd.Parameters.AddWithValue("@acc", accountId);

                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("L?i khi t?i vai trò: " + ex.Message);
                    return;
                }

                dgvRoles.DataSource = dt;
                if (dt.Columns.Contains("Active")) dgvRoles.Columns["Active"].HeaderText = "Kích ho?t";
                if (dt.Columns.Contains("RoleName")) dgvRoles.Columns["RoleName"].HeaderText = "Vai trò";
            }
        }
    }
}
