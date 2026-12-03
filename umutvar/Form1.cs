using System;
using System.Configuration;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace umutvar
{
    public partial class Form1 : Form
    {
        private const string TarihFormati = "dd.MM.yyyy HH:mm:ss";

        private readonly string _dbPath;
        private readonly string _connectionString;

        public Form1()
        {
            InitializeComponent();
            _dbPath = ResolveDatabasePath();
            _connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + _dbPath;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // satirlar biraz daha ferah dursun diye bos imagelist
            LView_MainTable.SmallImageList = new ImageList { ImageSize = new Size(1, 22) };

            LView_MainTable.Resize += (o, args) => FitColumns();
            FitColumns();

            Timer_Database.Interval = 1000;
            Timer_Database.Start();
            UpdateClock();

            try
            {
                EnsureDatabase();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError("Veritabanı hazırlanamadı:\n" + _dbPath, ex);
            }
        }


        // once App.config, yoksa eski C:\deprem.mdb, o da yoksa exe'nin yani
        private static string ResolveDatabasePath()
        {
            string configured = ConfigurationManager.AppSettings["DatabasePath"];
            if (!string.IsNullOrWhiteSpace(configured))
            {
                configured = Environment.ExpandEnvironmentVariables(configured.Trim());
                return Path.IsPathRooted(configured)
                    ? configured
                    : Path.Combine(Application.StartupPath, configured);
            }

            const string legacyPath = @"C:\deprem.mdb";
            if (File.Exists(legacyPath))
                return legacyPath;

            return Path.Combine(Application.StartupPath, "deprem.mdb");
        }

        private void EnsureDatabase()
        {
            if (File.Exists(_dbPath))
                return;

            string dir = Path.GetDirectoryName(_dbPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            Type catalogType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catalogType == null)
                throw new InvalidOperationException("ADOX bileşeni bulunamadı, veritabanı oluşturulamıyor.");

            dynamic catalog = Activator.CreateInstance(catalogType);
            try
            {
                dynamic created = catalog.Create(_connectionString);
                created.Close();
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(catalog);
            }

            using (var conn = OpenConnection())
            using (var cmd = new OleDbCommand(
                "CREATE TABLE deprem (" +
                "Kimlik COUNTER PRIMARY KEY, adsoyad TEXT(255), tc TEXT(255), kisi TEXT(255), " +
                "tel TEXT(255), adres TEXT(255), yardim TEXT(255), sayfa TEXT(255), tarih TEXT(255))", conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private OleDbConnection OpenConnection()
        {
            var conn = new OleDbConnection(_connectionString);
            conn.Open();
            return conn;
        }

        private static OleDbCommand CreateCommand(OleDbConnection conn, string sql, params object[] parameters)
        {
            var cmd = new OleDbCommand(sql, conn);
            // jet'te parametre isimleri onemsiz, siraya gore eslesiyor
            foreach (object value in parameters)
                cmd.Parameters.AddWithValue("?", value ?? DBNull.Value);
            return cmd;
        }

        private void LoadRecords(string adFilter = "", string tcFilter = "")
        {
            using (var conn = OpenConnection())
            using (var cmd = CreateCommand(conn,
                "SELECT * FROM deprem WHERE adsoyad LIKE ? AND tc LIKE ? ORDER BY Kimlik DESC",
                "%" + adFilter.Trim() + "%",
                "%" + tcFilter.Trim() + "%"))
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                LView_MainTable.BeginUpdate();
                try
                {
                    LView_MainTable.Items.Clear();
                    while (reader.Read())
                    {
                        var item = new ListViewItem(reader["adsoyad"].ToString());
                        item.SubItems.Add(reader["tc"].ToString());
                        item.SubItems.Add(reader["kisi"].ToString());
                        item.SubItems.Add(reader["tel"].ToString());
                        item.SubItems.Add(reader["adres"].ToString());
                        item.SubItems.Add(reader["yardim"].ToString());
                        item.SubItems.Add(reader["sayfa"].ToString());
                        item.SubItems.Add(reader["tarih"].ToString());
                        item.Tag = reader["Kimlik"];
                        if (LView_MainTable.Items.Count % 2 == 1)
                            item.BackColor = Color.FromArgb(243, 245, 248);
                        LView_MainTable.Items.Add(item);
                    }
                }
                finally
                {
                    LView_MainTable.EndUpdate();
                }
                Lbl_KayitSayisi.Text = LView_MainTable.Items.Count + " kayıt";
            }
        }


        private void Button_ShowDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                TBox_AraAd.Clear();
                TBox_AraTc.Clear();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError("Veritabanına ulaşılamadı!", ex);
            }
        }

        private void Btn_Kaydet_Click(object sender, EventArgs e)
        {
            string adSoyad = TBox_Ad.Text.Trim();
            string tc = TBox_Tc.Text.Trim();

            if (adSoyad.Length == 0)
            {
                Warn("Ad soyad boş bırakılamaz.");
                TBox_Ad.Focus();
                return;
            }
            if (!IsElevenDigits(tc))
            {
                Warn("T.C. kimlik numarası 11 haneli olmalıdır.");
                TBox_Tc.Focus();
                return;
            }
            if (!IsValidTc(tc) && !Confirm(
                    "Girilen T.C. kimlik numarası doğrulama kontrolünden geçmedi.\nYine de kaydedilsin mi?"))
            {
                TBox_Tc.Focus();
                return;
            }

            try
            {
                using (var conn = OpenConnection())
                {
                    // daha once yardim almis mi
                    int oncekiSayi;
                    string sonTarih;
                    using (var cmd = CreateCommand(conn,
                        "SELECT tarih FROM deprem WHERE tc = ? ORDER BY Kimlik DESC", tc))
                    using (var reader = cmd.ExecuteReader())
                    {
                        oncekiSayi = 0;
                        sonTarih = null;
                        while (reader.Read())
                        {
                            if (oncekiSayi == 0)
                                sonTarih = reader["tarih"].ToString();
                            oncekiSayi++;
                        }
                    }

                    if (oncekiSayi > 0 && !Confirm(
                            "DİKKAT: Bu T.C. kimlik numarasına daha önce " + oncekiSayi + " kez yardım verilmiş.\n" +
                            "Son yardım: " + sonTarih + "\n\nYine de yeni yardım kaydı eklensin mi?"))
                    {
                        return;
                    }

                    using (var cmd = CreateCommand(conn,
                        "INSERT INTO deprem (adsoyad, tc, kisi, tel, adres, yardim, tarih) VALUES (?, ?, ?, ?, ?, ?, ?)",
                        adSoyad,
                        tc,
                        TBox_Kisi.Text.Trim(),
                        TBox_Telefon.Text.Trim(),
                        TBox_Adres.Text.Trim(),
                        TBox_Malzeme.Text.Trim(),
                        DateTime.Now.ToString(TarihFormati)))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                Clean_AllBox();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError("Kayıt eklenemedi!", ex);
            }
        }

        private void Btn_Sil_Click(object sender, EventArgs e)
        {
            string tc = TBox_ID_Sil.Text.Trim();
            if (!IsElevenDigits(tc))
            {
                Warn("Silmek için 11 haneli T.C. kimlik numarası girin.");
                TBox_ID_Sil.Focus();
                return;
            }

            try
            {
                using (var conn = OpenConnection())
                {
                    int count;
                    using (var cmd = CreateCommand(conn, "SELECT COUNT(*) FROM deprem WHERE tc = ?", tc))
                        count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 0)
                    {
                        Warn("Bu T.C. kimlik numarasına ait kayıt bulunamadı.");
                        return;
                    }

                    if (!Confirm(tc + " numarasına ait " + count + " yardım kaydı kalıcı olarak silinecek.\nEmin misiniz?"))
                        return;

                    using (var cmd = CreateCommand(conn, "DELETE FROM deprem WHERE tc = ?", tc))
                        cmd.ExecuteNonQuery();
                }

                TBox_ID_Sil.Clear();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError("Kayıt silinemedi!", ex);
            }
        }

        private void LView_MainTable_DoubleClick(object sender, EventArgs e)
        {
            if (LView_MainTable.SelectedItems.Count == 0)
                return;
            TBox_ID_Sil.Text = LView_MainTable.SelectedItems[0].SubItems[1].Text;
            TBox_ID_Sil.Focus();
        }

        private void TBox_AraAd_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void TBox_AraTc_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void Search()
        {
            try
            {
                LoadRecords(TBox_AraAd.Text, TBox_AraTc.Text);
            }
            catch (Exception ex)
            {
                ShowError("Arama yapılamadı!", ex);
            }
        }

        private void Timer_Database_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }


        // pencere buyuyunce artan genislik YARDIM sutununa gitsin
        private void FitColumns()
        {
            int others = 0;
            foreach (ColumnHeader col in LView_MainTable.Columns)
                if (col != columnHeader6)
                    others += col.Width;
            int width = LView_MainTable.ClientSize.Width - others;
            columnHeader6.Width = Math.Max(width, 200);
        }

        private void UpdateClock()
        {
            TBox_Saat.Text = DateTime.Now.ToString(TarihFormati);
        }

        private void Clean_AllBox()
        {
            TBox_Ad.Clear();
            TBox_Kisi.Clear();
            TBox_Tc.Clear();
            TBox_Telefon.Clear();
            TBox_Adres.Clear();
            TBox_Malzeme.Clear();
            TBox_ID_Sil.Clear();
        }

        private static bool IsElevenDigits(string tc)
        {
            return tc.Length == 11 && tc.All(char.IsDigit);
        }

        private static bool IsValidTc(string tc)
        {
            if (!IsElevenDigits(tc) || tc[0] == '0')
                return false;

            int[] d = tc.Select(c => c - '0').ToArray();
            int odd = d[0] + d[2] + d[4] + d[6] + d[8];
            int even = d[1] + d[3] + d[5] + d[7];
            int d10 = ((odd * 7 - even) % 10 + 10) % 10;
            int d11 = d.Take(10).Sum() % 10;
            return d[9] == d10 && d[10] == d11;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                       MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show(message + "\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
