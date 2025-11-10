using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Globalization;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Lab4_2212426_NHHNghia
{
    public static partial class DbInitializer
    {
        public static void EnsureSchema()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RestaurantManagement.db");
                // create file if not exists so SQLiteConnection can open it
                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                }

                using (var conn = new SQLiteConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Basic tables
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS \"Table\" (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Status INTEGER)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Bill (ID INTEGER PRIMARY KEY AUTOINCREMENT, TableID INTEGER, DateCheckOut DATETIME, TotalPrice REAL, Discount REAL, Tax REAL, EmployeeName TEXT)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS BillInfo (ID INTEGER PRIMARY KEY AUTOINCREMENT, BillID INTEGER, FoodID INTEGER, Quantity INTEGER, UnitPrice REAL)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Category (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Type INTEGER)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Food (ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Unit TEXT, FoodCategoryID INTEGER, Price REAL, Notes TEXT)";
                    cmd.ExecuteNonQuery();

                    // Seed Category if empty
                    cmd.CommandText = "SELECT COUNT(1) FROM Category";
                    object catCntObj = null;
                    try { catCntObj = cmd.ExecuteScalar(); } catch { }
                    int catCnt = 0;
                    if (catCntObj != null && catCntObj != DBNull.Value) int.TryParse(catCntObj.ToString(), out catCnt);
                    if (catCnt == 0)
                    {
                        try
                        {
                            cmd.CommandText = "INSERT INTO Category (Name, Type) VALUES (@n1, 0), (@n2, 1)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@n1", "?? u?ng");
                            cmd.Parameters.AddWithValue("@n2", "Món ?n");
                            cmd.ExecuteNonQuery();
                        }
                        catch
                        {
                            // fallback
                            try
                            {
                                cmd.CommandText = "INSERT INTO Category (Name, Type) VALUES (@n, @t)";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@n", "?? u?ng");
                                cmd.Parameters.AddWithValue("@t", 0);
                                cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@n", "Món ?n");
                                cmd.Parameters.AddWithValue("@t", 1);
                                cmd.ExecuteNonQuery();
                            }
                            catch { }
                        }
                    }

                    // Seed Food if empty
                    cmd.CommandText = "SELECT COUNT(1) FROM Food";
                    object foodCntObj = null;
                    try { foodCntObj = cmd.ExecuteScalar(); } catch { }
                    int foodCnt = 0;
                    if (foodCntObj != null && foodCntObj != DBNull.Value) int.TryParse(foodCntObj.ToString(), out foodCnt);
                    if (foodCnt == 0)
                    {
                        long drinkCat = -1, foodCat = -1;
                        try
                        {
                            using (var q = conn.CreateCommand())
                            {
                                q.CommandText = "SELECT ID, Name FROM Category";
                                using (var adapter = new SQLiteDataAdapter(q))
                                {
                                    var dt = new DataTable();
                                    adapter.Fill(dt);
                                    foreach (DataRow r in dt.Rows)
                                    {
                                        var idv = Convert.ToInt64(r["ID"]);
                                        var namev = (r["Name"] ?? string.Empty).ToString();
                                        if (namev.IndexOf("u?ng", StringComparison.OrdinalIgnoreCase) >= 0 || namev.IndexOf("drink", StringComparison.OrdinalIgnoreCase) >= 0)
                                            drinkCat = idv;
                                        if (namev.IndexOf("món", StringComparison.OrdinalIgnoreCase) >= 0 || namev.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0)
                                            foodCat = idv;
                                    }
                                }
                            }
                        }
                        catch { }

                        if (drinkCat == -1 || foodCat == -1)
                        {
                            try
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
                            catch { }
                        }

                        try
                        {
                            using (var ins = conn.CreateCommand())
                            {
                                ins.CommandText = "INSERT INTO Food (Name, Unit, FoodCategoryID, Price, Notes) VALUES (@n, @u, @cid, @p, @note)";
                                ins.Parameters.Add(new SQLiteParameter("@n"));
                                ins.Parameters.Add(new SQLiteParameter("@u"));
                                ins.Parameters.Add(new SQLiteParameter("@cid"));
                                ins.Parameters.Add(new SQLiteParameter("@p"));
                                ins.Parameters.Add(new SQLiteParameter("@note"));

                                Action<string, string, long, decimal, string> DoInsert = (name, unit, catid, price, note) =>
                                {
                                    ins.Parameters["@n"].Value = name;
                                    ins.Parameters["@u"].Value = unit;
                                    ins.Parameters["@cid"].Value = catid;
                                    ins.Parameters["@p"].Value = price;
                                    ins.Parameters["@note"].Value = note;
                                    try { ins.ExecuteNonQuery(); } catch { }
                                };

                                DoInsert("Cà phê", "Ly", drinkCat, 20000m, "Cà phê ?en/ s?a");
                                DoInsert("Trà s?a", "Ly", drinkCat, 25000m, "Trân châu");
                                DoInsert("N??c ép cam", "Ly", drinkCat, 30000m, "T??i");
                                DoInsert("Ph? bò", "Tô", foodCat, 45000m, "Ph? truy?n th?ng");
                                DoInsert("Bún ch?", "??a", foodCat, 50000m, "Hà N?i");
                                DoInsert("Bánh mì", "Cái", foodCat, 20000m, "Th?t/ ch?");
                            }
                        }
                        catch { }
                    }

                    // After seeding, attempt to repair garbled Vietnamese in existing rows
                    TryRepairGarbledData(conn);

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                // non-fatal: show to user to help debug
                try { MessageBox.Show("DB initialize warning: " + ex.Message, "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); } catch { }
            }
        }

        // Attempt to repair common mojibake / replaced-by-questionmark Vietnamese data by matching on
        // normalized (diacritics-removed) names against known sample entries and updating rows.
        private static void TryRepairGarbledData(SQLiteConnection conn)
        {
            try
            {
                // Prepare expected samples for Category and Food
                var expectedCategories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { RemoveDiacritics("?? u?ng"), "?? u?ng" },
                    { RemoveDiacritics("Món ?n"), "Món ?n" }
                };

                var expectedFoods = new List<(string Name, string Unit, string Notes)>
                {
                    ("Cà phê", "Ly", "Cà phê ?en/ s?a"),
                    ("Trà s?a", "Ly", "Trân châu"),
                    ("N??c ép cam", "Ly", "T??i"),
                    ("Ph? bò", "Tô", "Ph? truy?n th?ng"),
                    ("Bún ch?", "??a", "Hà N?i"),
                    ("Bánh mì", "Cái", "Th?t/ ch?")
                };

                var expectedFoodMap = new Dictionary<string, (string Unit, string Notes)>(StringComparer.OrdinalIgnoreCase);
                foreach (var f in expectedFoods)
                {
                    expectedFoodMap[RemoveDiacritics(f.Name)] = (f.Unit, f.Notes);
                }

                // Repair categories
                using (var q = conn.CreateCommand())
                {
                    q.CommandText = "SELECT ID, Name FROM Category";
                    using (var rdr = q.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var id = Convert.ToInt64(rdr[0]);
                            var name = (rdr[1] ?? string.Empty).ToString();
                            if (string.IsNullOrEmpty(name)) continue;

                            bool suspicious = name.IndexOf('?') >= 0 || name.IndexOf('?') >= 0;
                            var norm = RemoveDiacritics(name);
                            var cleanedNorm = Regex.Replace(norm, "[^a-z0-9]+", "");

                            if (suspicious || expectedCategories.ContainsKey(norm) || expectedCategories.ContainsKey(cleanedNorm))
                            {
                                string correct = null;
                                if (expectedCategories.TryGetValue(norm, out var c1)) correct = c1;
                                else if (expectedCategories.TryGetValue(cleanedNorm, out var c2)) correct = c2;

                                if (!string.IsNullOrEmpty(correct))
                                {
                                    using (var u = conn.CreateCommand())
                                    {
                                        u.CommandText = "UPDATE Category SET Name=@name WHERE ID=@id";
                                        u.Parameters.AddWithValue("@name", correct);
                                        u.Parameters.AddWithValue("@id", id);
                                        try { u.ExecuteNonQuery(); } catch { }
                                    }
                                }
                            }
                        }
                    }
                }

                // Repair foods
                using (var q = conn.CreateCommand())
                {
                    q.CommandText = "SELECT ID, Name FROM Food";
                    using (var rdr = q.ExecuteReader())
                    {
                        var updates = new List<(long Id, string Name, string Unit, string Notes)>();
                        while (rdr.Read())
                        {
                            var id = Convert.ToInt64(rdr[0]);
                            var name = (rdr[1] ?? string.Empty).ToString();
                            if (string.IsNullOrEmpty(name)) continue;

                            bool suspicious = name.IndexOf('?') >= 0 || name.IndexOf('?') >= 0 || LooksLikeGarbled(name);
                            var norm = RemoveDiacritics(name);
                            var cleanedNorm = Regex.Replace(norm, "[^a-z0-9]+", "");

                            if (suspicious)
                            {
                                // try matching cleaned norm to expected map
                                if (expectedFoodMap.TryGetValue(norm, out var expected))
                                {
                                    updates.Add((id, GetOriginalNameByNormalized(norm), expected.Unit, expected.Notes));
                                }
                                else if (expectedFoodMap.TryGetValue(cleanedNorm, out var expected2))
                                {
                                    updates.Add((id, GetOriginalNameByNormalized(cleanedNorm), expected2.Unit, expected2.Notes));
                                }
                                else
                                {
                                    // try fuzzy startswith match
                                    foreach (var key in expectedFoodMap.Keys)
                                    {
                                        if (key.StartsWith(cleanedNorm) || cleanedNorm.StartsWith(key))
                                        {
                                            var exp = expectedFoodMap[key];
                                            updates.Add((id, GetOriginalNameByNormalized(key), exp.Unit, exp.Notes));
                                            break;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // not suspicious but exact match possible
                                if (expectedFoodMap.TryGetValue(norm, out var expected))
                                {
                                    updates.Add((id, GetOriginalNameByNormalized(norm), expected.Unit, expected.Notes));
                                }
                            }
                        }

                        // apply updates
                        foreach (var urow in updates)
                        {
                            using (var up = conn.CreateCommand())
                            {
                                up.CommandText = "UPDATE Food SET Name=@name, Unit=@unit, Notes=@notes WHERE ID=@id";
                                up.Parameters.AddWithValue("@name", urow.Name);
                                up.Parameters.AddWithValue("@unit", urow.Unit);
                                up.Parameters.AddWithValue("@notes", urow.Notes);
                                up.Parameters.AddWithValue("@id", urow.Id);
                                try { up.ExecuteNonQuery(); } catch { }
                            }
                        }
                    }
                }
            }
            catch
            {
                // ignore repair failures
            }
        }

        private static bool LooksLikeGarbled(string s)
        {
            // heuristics: many isolated ASCII letters where Vietnamese words expected,
            // or sequences of '?' or ASCII punctuation inside words
            int q = 0;
            foreach (var ch in s) if (ch == '?') q++;
            if (q > 0) return true;
            // other heuristics: presence of many replacement runes
            if (s.IndexOf('?') >= 0) return true;
            return false;
        }

        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var formD = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        private static string GetOriginalNameByNormalized(string normalized)
        {
            // map the normalized key to the canonical Vietnamese name
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { RemoveDiacritics("Cà phê"), "Cà phê" },
                { RemoveDiacritics("Trà s?a"), "Trà s?a" },
                { RemoveDiacritics("N??c ép cam"), "N??c ép cam" },
                { RemoveDiacritics("Ph? bò"), "Ph? bò" },
                { RemoveDiacritics("Bún ch?"), "Bún ch?" },
                { RemoveDiacritics("Bánh mì"), "Bánh mì" }
            };
            if (map.TryGetValue(normalized, out var val)) return val;
            // also try cleaning normalized key
            var cleaned = Regex.Replace(normalized, "[^a-z0-9]+", "");
            if (map.TryGetValue(cleaned, out var val2)) return val2;
            return normalized; // fallback
        }

        public static void RestoreSampleData()
        {
            string connStr = "Data Source=RestaurantManagement.db;Version=3;";
            try
            {
                using (var conn = new SQLiteConnection(connStr))
                {
                    conn.Open();

                    // Ensure category names exist
                    var categories = new Dictionary<string, int>();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT ID, Name FROM Category";
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                var id = Convert.ToInt32(rdr[0]);
                                var name = (rdr[1] ?? string.Empty).ToString();
                                if (!categories.ContainsKey(name)) categories[name] = id;
                            }
                        }
                    }

                    // Insert default categories if missing
                    var neededCats = new[] { ("?? u?ng", 0), ("Món ?n", 1) };
                    foreach (var nc in neededCats)
                    {
                        if (!categories.ContainsKey(nc.Item1))
                        {
                            using (var ins = conn.CreateCommand())
                            {
                                ins.CommandText = "INSERT INTO Category (Name, Type) VALUES (@n, @t)";
                                ins.Parameters.AddWithValue("@n", nc.Item1);
                                ins.Parameters.AddWithValue("@t", nc.Item2);
                                ins.ExecuteNonQuery();
                            }
                        }
                    }

                    // Rebuild category id map
                    categories.Clear();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT ID, Name FROM Category";
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                var id = Convert.ToInt32(rdr[0]);
                                var name = (rdr[1] ?? string.Empty).ToString();
                                if (!categories.ContainsKey(name)) categories[name] = id;
                            }
                        }
                    }

                    int drinkCat = categories.ContainsKey("?? u?ng") ? categories["?? u?ng"] : -1;
                    int foodCat = categories.ContainsKey("Món ?n") ? categories["Món ?n"] : -1;

                    // Default food items (Name, Unit, CategoryID, Price, Notes)
                    var defaultFoods = new List<(string Name, string Unit, int Cat, decimal Price, string Notes)>
                    {
                        ("Cà phê", "Ly", drinkCat, 20000m, "Cà phê ?en/ s?a"),
                        ("Trà s?a", "Ly", drinkCat, 25000m, "Trân châu"),
                        ("N??c ép cam", "Ly", drinkCat, 30000m, "T??i"),
                        ("Ph? bò", "Tô", foodCat, 45000m, "Ph? truy?n th?ng"),
                        ("Bún ch?", "??a", foodCat, 50000m, "Hà N?i"),
                        ("Bánh mì", "Cái", foodCat, 20000m, "Th?t/ ch?")
                    };

                    foreach (var f in defaultFoods)
                    {
                        // check exists by exact name
                        using (var chk = conn.CreateCommand())
                        {
                            chk.CommandText = "SELECT COUNT(1) FROM Food WHERE Name = @name";
                            chk.Parameters.AddWithValue("@name", f.Name);
                            var obj = chk.ExecuteScalar();
                            int cnt = 0; int.TryParse(obj?.ToString() ?? "0", out cnt);
                            if (cnt == 0)
                            {
                                using (var ins = conn.CreateCommand())
                                {
                                    ins.CommandText = "INSERT INTO Food (Name, Unit, FoodCategoryID, Price, Notes) VALUES (@n,@u,@cid,@p,@note)";
                                    ins.Parameters.AddWithValue("@n", f.Name);
                                    ins.Parameters.AddWithValue("@u", f.Unit);
                                    ins.Parameters.AddWithValue("@cid", f.Cat >= 0 ? (object)f.Cat : DBNull.Value);
                                    ins.Parameters.AddWithValue("@p", f.Price);
                                    ins.Parameters.AddWithValue("@note", f.Notes);
                                    ins.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    conn.Close();
                }

                try { MessageBox.Show("Khôi ph?c d? li?u m?u thành công.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch { }
            }
            catch (Exception ex)
            {
                try { MessageBox.Show("Khôi ph?c d? li?u m?u th?t b?i: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error); } catch { }
            }
        }
    }
}
