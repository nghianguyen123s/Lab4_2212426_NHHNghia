using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public partial class TableBillsLogForm : Form
    {
        public TableBillsLogForm()
        {
            InitializeComponent();
            LoadLog();
        }
        private void LoadLog()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT b.ID, b.DateCheckOut, b.TotalPrice, b.Discount, b.Tax, b.EmployeeName FROM Bill b ORDER BY b.DateCheckOut DESC";
                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                var dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
                dgv.DataSource = dt;
                this.Controls.Add(dgv);
            }
        }
    }
}
