using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public partial class TableBillsForm : Form
    {
        private int tableId;
        public TableBillsForm(int tableId)
        {
            this.tableId = tableId;
            InitializeComponent();
            LoadBills();
        }
        private void LoadBills()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            using (var conn = new SQLiteConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                // Open connection to inspect schema first
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot open database:\n{ex.Message}", "Error - LoadBills", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Inspect Bill table columns
                var billCols = new System.Collections.Generic.List<string>();
                try
                {
                    using (var pragma = conn.CreateCommand())
                    {
                        pragma.CommandText = "PRAGMA table_info('Bill')";
                        using (var adapterP = new SQLiteDataAdapter(pragma))
                        {
                            var tdt = new DataTable();
                            adapterP.Fill(tdt);
                            foreach (DataRow r in tdt.Rows)
                            {
                                var name = r["name"].ToString();
                                billCols.Add(name);
                            }
                        }
                    }
                }
                catch
                {
                    // if PRAGMA fails, leave billCols empty
                }

                bool hasTableId = billCols.Exists(c => string.Equals(c, "TableID", StringComparison.OrdinalIgnoreCase));

                if (hasTableId)
                {
                    cmd.CommandText = "SELECT ID, DateCheckOut FROM Bill WHERE TableID=@tableId ORDER BY DateCheckOut DESC";
                    cmd.Parameters.AddWithValue("@tableId", tableId);
                }
                else
                {
                    // Fallback: select all bills but inform user that TableID column missing
                    cmd.CommandText = "SELECT ID, DateCheckOut FROM Bill ORDER BY DateCheckOut DESC";
                    string colsList = billCols.Count > 0 ? string.Join(", ", billCols) : "(khong co thong tin cau truc)";
                    // Use ASCII-only message to avoid runtime garbling if source file encoding is not preserved
                    string english = $"Table 'Bill' does not contain column 'TableID'. Showing all bills. Columns: {colsList}. To filter by table, add a 'TableID' column to Bill or run a migration.";
                    string vietnameseAscii = $"Bang 'Bill' khong co cot 'TableID'. Hien thi tat ca hoa don. Cot hien co: {colsList}. De loc theo ban, hay them cot TableID vao bang Bill hoac chay migration.";
                    MessageBox.Show(english + "\n\n" + vietnameseAscii, "Schema - Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                var adapter = new SQLiteDataAdapter(cmd);
                var dt = new DataTable();

                // Ensure connection is open before Fill and capture any exception
                try
                {
                    // conn already opened above
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"L?i khi t?i danh sách hóa ??n:\n{ex.Message}", "L?i - LoadBills", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // DEBUG: show number of bills and columns
                try
                {
                    string cols = "";
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (i > 0) cols += ", ";
                        cols += dt.Columns[i].ColumnName;
                    }
                    MessageBox.Show($"Loaded bills: {dt.Rows.Count}\nColumns: {cols}", "Debug - LoadBills", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    // ignore debug failures
                }

                var listBox = new ListBox { Dock = DockStyle.Left, Width = 200 };
                var dgvDetails = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

                // clear existing dynamically-added controls if reloading
                for (int i = this.Controls.Count - 1; i >= 0; i--)
                {
                    var c = this.Controls[i];
                    if (c is ListBox || c is DataGridView)
                    {
                        this.Controls.RemoveAt(i);
                        c.Dispose();
                    }
                }

                this.Controls.Add(dgvDetails);
                this.Controls.Add(listBox);
                listBox.DataSource = dt;
                listBox.DisplayMember = "DateCheckOut";
                listBox.ValueMember = "ID";
                listBox.SelectedIndexChanged += (s, e) =>
                {
                    if (listBox.SelectedValue == null) return;
                    int billId = Convert.ToInt32(listBox.SelectedValue);
                    using (var conn2 = new SQLiteConnection(connStr))
                    using (var cmd2 = conn2.CreateCommand())
                    {
                        cmd2.CommandText = "SELECT f.Name, bi.Quantity, bi.UnitPrice, (bi.Quantity * bi.UnitPrice) AS Total FROM BillInfo bi JOIN Food f ON bi.FoodID = f.ID WHERE bi.BillID = @billId";
                        cmd2.Parameters.AddWithValue("@billId", billId);
                        var adapter2 = new SQLiteDataAdapter(cmd2);
                        var dt2 = new DataTable();

                        try
                        {
                            conn2.Open();
                            adapter2.Fill(dt2);
                        }
                        catch (Exception ex2)
                        {
                            MessageBox.Show($"L?i khi t?i chi ti?t hóa ??n:\n{ex2.Message}", "L?i - LoadBillDetails", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        dgvDetails.DataSource = dt2;
                    }
                };
            }
        }
    }
}
