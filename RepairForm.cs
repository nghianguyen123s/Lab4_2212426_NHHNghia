using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    public class RepairForm : Form
    {
        private Button btnExportFood;
        private Button btnImportFood;
        private Button btnExportCategory;
        private Button btnImportCategory;

        public RepairForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "DB Export/Import Repair Tool";
            this.Width = 420;
            this.Height = 180;
            this.StartPosition = FormStartPosition.CenterParent;

            btnExportFood = new Button() { Left = 20, Top = 20, Width = 160, Text = "Export Food (UTF-8)" };
            btnImportFood = new Button() { Left = 200, Top = 20, Width = 160, Text = "Import Food (UTF-8)" };
            btnExportCategory = new Button() { Left = 20, Top = 70, Width = 160, Text = "Export Category (UTF-8)" };
            btnImportCategory = new Button() { Left = 200, Top = 70, Width = 160, Text = "Import Category (UTF-8)" };

            btnExportFood.Click += BtnExportFood_Click;
            btnImportFood.Click += BtnImportFood_Click;
            btnExportCategory.Click += BtnExportCategory_Click;
            btnImportCategory.Click += BtnImportCategory_Click;

            this.Controls.Add(btnExportFood);
            this.Controls.Add(btnImportFood);
            this.Controls.Add(btnExportCategory);
            this.Controls.Add(btnImportCategory);
        }

        private string GetConn() => "Data Source=RestaurantManagement.db;Version=3;";

        private void BtnExportFood_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv|All files|*.*";
            sfd.FileName = "Food_export.csv";
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using (var conn = new SQLiteConnection(GetConn()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT ID, Name, Unit, FoodCategoryID, Price, Notes FROM Food ORDER BY ID";
                    using (var rdr = cmd.ExecuteReader())
                    using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                    using (var sw = new StreamWriter(fs, new UTF8Encoding(true))) // BOM
                    {
                        // use semicolon as separator to avoid comma issues
                        sw.WriteLine("ID;Name;Unit;FoodCategoryID;Price;Notes");
                        while (rdr.Read())
                        {
                            var id = rdr[0]?.ToString();
                            var name = (rdr[1] ?? string.Empty).ToString();
                            var unit = (rdr[2] ?? string.Empty).ToString();
                            var cat = rdr[3]?.ToString();
                            var price = rdr[4]?.ToString();
                            var notes = (rdr[5] ?? string.Empty).ToString();

                            // escape semicolon and newlines by wrapping in quotes and doubling quotes
                            string Escape(string s)
                            {
                                if (s == null) return string.Empty;
                                if (s.IndexOf(';') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0)
                                {
                                    return '"' + s.Replace("\"", "\"\"") + '"';
                                }
                                return s;
                            }

                            sw.WriteLine(string.Join(";", id, Escape(name), Escape(unit), cat, price, Escape(notes)));
                        }
                        sw.Flush();
                    }
                }
                MessageBox.Show(this, "Export Food completed (UTF-8 with BOM).", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImportFood_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var lines = File.ReadAllLines(ofd.FileName, new UTF8Encoding(true));
                if (lines.Length <= 1)
                {
                    MessageBox.Show(this, "File empty or no data.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = new SQLiteConnection(GetConn()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    int updated = 0;
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var line = lines[i];
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var parts = SplitCsvLine(line);
                        if (parts.Length < 6) continue;

                        var id = parts[0];
                        var name = parts[1];
                        var unit = parts[2];
                        var cat = parts[3];
                        var price = parts[4];
                        var notes = parts[5];

                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE Food SET Name=@name, Unit=@unit, FoodCategoryID=@cid, Price=@price, Notes=@notes WHERE ID=@id";
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@unit", unit);
                        cmd.Parameters.AddWithValue("@cid", string.IsNullOrEmpty(cat) ? (object)DBNull.Value : (object)Convert.ToInt32(cat));
                        cmd.Parameters.AddWithValue("@price", string.IsNullOrEmpty(price) ? (object)DBNull.Value : (object)Convert.ToDecimal(price));
                        cmd.Parameters.AddWithValue("@notes", notes);
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt64(id));

                        try
                        {
                            var r = cmd.ExecuteNonQuery();
                            if (r > 0) updated += r;
                        }
                        catch { }
                    }
                    MessageBox.Show(this, $"Import completed. Rows updated: {updated}", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Import failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportCategory_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv|All files|*.*";
            sfd.FileName = "Category_export.csv";
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using (var conn = new SQLiteConnection(GetConn()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SELECT ID, Name, Type FROM Category ORDER BY ID";
                    using (var rdr = cmd.ExecuteReader())
                    using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                    using (var sw = new StreamWriter(fs, new UTF8Encoding(true)))
                    {
                        sw.WriteLine("ID;Name;Type");
                        while (rdr.Read())
                        {
                            var id = rdr[0]?.ToString();
                            var name = (rdr[1] ?? string.Empty).ToString();
                            var type = rdr[2]?.ToString();

                            string Escape(string s)
                            {
                                if (s == null) return string.Empty;
                                if (s.IndexOf(';') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0)
                                {
                                    return '"' + s.Replace("\"", "\"\"") + '"';
                                }
                                return s;
                            }

                            sw.WriteLine(string.Join(";", id, Escape(name), type));
                        }
                        sw.Flush();
                    }
                }
                MessageBox.Show(this, "Export Category completed (UTF-8 with BOM).", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImportCategory_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var lines = File.ReadAllLines(ofd.FileName, new UTF8Encoding(true));
                if (lines.Length <= 1)
                {
                    MessageBox.Show(this, "File empty or no data.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = new SQLiteConnection(GetConn()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    int updated = 0;
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var line = lines[i];
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var parts = SplitCsvLine(line);
                        if (parts.Length < 3) continue;

                        var id = parts[0];
                        var name = parts[1];
                        var type = parts[2];

                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE Category SET Name=@name, Type=@type WHERE ID=@id";
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@type", string.IsNullOrEmpty(type) ? (object)DBNull.Value : (object)Convert.ToInt32(type));
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt64(id));

                        try
                        {
                            var r = cmd.ExecuteNonQuery();
                            if (r > 0) updated += r;
                        }
                        catch { }
                    }
                    MessageBox.Show(this, $"Import completed. Rows updated: {updated}", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Import failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Simple CSV splitter that handles quoted fields with doubled quotes, separator is semicolon
        private static string[] SplitCsvLine(string line)
        {
            if (line == null) return new string[0];
            var parts = new System.Collections.Generic.List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                var c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        // double quote escape
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++; // skip next
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                else
                {
                    if (c == '"') { inQuotes = true; }
                    else if (c == ';') { parts.Add(sb.ToString()); sb.Clear(); }
                    else sb.Append(c);
                }
            }
            parts.Add(sb.ToString());
            return parts.ToArray();
        }
    }
}
