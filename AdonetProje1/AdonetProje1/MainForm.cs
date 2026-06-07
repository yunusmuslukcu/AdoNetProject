using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AdonetProje1
{
    public partial class MainForm : Form
    {
        private Button selectedBtn = null;
        private string currentUser = "";

        public MainForm(string adSoyad)
        {
            InitializeComponent();
            currentUser = adSoyad;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblActiveUser.Text = "Kullanıcı: " + currentUser;

            
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "Resources", "restaurant_bg.png");
            if (System.IO.File.Exists(imagePath))
            {
                panelContent.BackgroundImage = Image.FromFile(imagePath);
                panelContent.BackgroundImageLayout = ImageLayout.Stretch;
            }

            
            LoadMusteriler();
            LoadUrunler();
            LoadSiparisler();
            FillMusteriCombobox();
            FillUrunCombobox();

            
            SetActiveTab(btnMusteriler, panelMusteriler);
        }

        #region Sidebar Panel Yönetimi & Hover Efektleri

        private void SidebarButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != selectedBtn)
            {
                btn.BackColor = Color.DodgerBlue;
            }
        }

        private void SidebarButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != selectedBtn)
            {
                btn.BackColor = Color.Transparent;
            }
        }

        private void SetActiveTab(Button btn, Panel activePanel)
        {
           
            btnMusteriler.BackColor = Color.Transparent;
            btnUrunler.BackColor = Color.Transparent;
            btnSiparisler.BackColor = Color.Transparent;
            btnRaporlar.BackColor = Color.Transparent;

            
            selectedBtn = btn;
            selectedBtn.BackColor = Color.DodgerBlue;

            
            panelMusteriler.Visible = false;
            panelUrunler.Visible = false;
            panelSiparisler.Visible = false;
            panelRaporlar.Visible = false;

            
            activePanel.Visible = true;
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            SetActiveTab(btnMusteriler, panelMusteriler);
            LoadMusteriler();
        }

        private void btnUrunler_Click(object sender, EventArgs e)
        {
            SetActiveTab(btnUrunler, panelUrunler);
            LoadUrunler();
        }

        private void btnSiparisler_Click(object sender, EventArgs e)
        {
            SetActiveTab(btnSiparisler, panelSiparisler);
            LoadSiparisler();
            FillMusteriCombobox();
            FillUrunCombobox();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            SetActiveTab(btnRaporlar, panelRaporlar);
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        #endregion

        #region Müşteriler CRUD İşlemleri

        private void LoadMusteriler()
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriId AS [ID], Ad AS [Adı], Soyad AS [Soyadı], Telefon AS [Telefon No], Eposta AS [E-posta] FROM Musteriler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMusteriler.DataSource = dt;
            conn.Close();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            if (txtMusteriAd.Text == "" || txtMusteriSoyad.Text == "")
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz!");
                return;
            }

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "INSERT INTO Musteriler (Ad, Soyad, Telefon, Eposta) VALUES (@Ad, @Soyad, @Telefon, @Eposta)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ad", txtMusteriAd.Text);
            cmd.Parameters.AddWithValue("@Soyad", txtMusteriSoyad.Text);
            cmd.Parameters.AddWithValue("@Telefon", txtMusteriTelefon.Text);
            cmd.Parameters.AddWithValue("@Eposta", txtMusteriEposta.Text);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Müşteri başarıyla eklendi.");
            ClearMusteriFields();
            LoadMusteriler();
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz müşteriyi tablodan seçin!");
                return;
            }

            int musteriId = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["ID"].Value);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "DELETE FROM Musteriler WHERE MusteriId = @MusteriId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MusteriId", musteriId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Müşteri başarıyla silindi.");
            ClearMusteriFields();
            LoadMusteriler();
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz müşteriyi tablodan seçin!");
                return;
            }
            if (txtMusteriAd.Text == "" || txtMusteriSoyad.Text == "")
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz!");
                return;
            }

            int musteriId = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["ID"].Value);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "UPDATE Musteriler SET Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon, Eposta=@Eposta WHERE MusteriId=@MusteriId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ad", txtMusteriAd.Text);
            cmd.Parameters.AddWithValue("@Soyad", txtMusteriSoyad.Text);
            cmd.Parameters.AddWithValue("@Telefon", txtMusteriTelefon.Text);
            cmd.Parameters.AddWithValue("@Eposta", txtMusteriEposta.Text);
            cmd.Parameters.AddWithValue("@MusteriId", musteriId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Müşteri bilgileri güncellendi.");
            ClearMusteriFields();
            LoadMusteriler();
        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT MusteriId AS [ID], Ad AS [Adı], Soyad AS [Soyadı], Telefon AS [Telefon No], Eposta AS [E-posta] " +
                           "FROM Musteriler WHERE Ad LIKE @Kelime OR Soyad LIKE @Kelime";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Kelime", "%" + txtMusteriAra.Text + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMusteriler.DataSource = dt;
            conn.Close();
        }

        private void btnMusteriListele_Click(object sender, EventArgs e)
        {
            LoadMusteriler();
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMusteriler.CurrentRow != null)
            {
                txtMusteriAd.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells["Adı"].Value);
                txtMusteriSoyad.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells["Soyadı"].Value);
                txtMusteriTelefon.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells["Telefon No"].Value);
                txtMusteriEposta.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells["E-posta"].Value);
            }
        }

        private void ClearMusteriFields()
        {
            txtMusteriAd.Text = "";
            txtMusteriSoyad.Text = "";
            txtMusteriTelefon.Text = "";
            txtMusteriEposta.Text = "";
        }

        #endregion

        #region Ürünler CRUD İşlemleri

        private void LoadUrunler()
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT UrunId AS [ID], UrunAdi AS [Ürün Adı], Kategori AS [Kategori], Fiyat AS [Birim Fiyat], Stok AS [Stok Adedi] FROM Urunler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvUrunler.DataSource = dt;
            conn.Close();
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (txtUrunAdi.Text == "" || txtUrunFiyat.Text == "" || txtUrunStok.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "INSERT INTO Urunler (UrunAdi, Kategori, Fiyat, Stok) VALUES (@UrunAdi, @Kategori, @Fiyat, @Stok)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
            cmd.Parameters.AddWithValue("@Kategori", txtUrunKategori.Text);
            cmd.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(txtUrunFiyat.Text));
            cmd.Parameters.AddWithValue("@Stok", Convert.ToInt32(txtUrunStok.Text));
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Ürün başarıyla eklendi.");
            ClearUrunFields();
            LoadUrunler();
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü tablodan seçin!");
                return;
            }

            int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["ID"].Value);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "DELETE FROM Urunler WHERE UrunId = @UrunId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UrunId", urunId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Ürün başarıyla silindi.");
            ClearUrunFields();
            LoadUrunler();
        }

        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ürünü tablodan seçin!");
                return;
            }
            if (txtUrunAdi.Text == "" || txtUrunFiyat.Text == "" || txtUrunStok.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["ID"].Value);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "UPDATE Urunler SET UrunAdi=@UrunAdi, Kategori=@Kategori, Fiyat=@Fiyat, Stok=@Stok WHERE UrunId=@UrunId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
            cmd.Parameters.AddWithValue("@Kategori", txtUrunKategori.Text);
            cmd.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(txtUrunFiyat.Text));
            cmd.Parameters.AddWithValue("@Stok", Convert.ToInt32(txtUrunStok.Text));
            cmd.Parameters.AddWithValue("@UrunId", urunId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Ürün bilgileri güncellendi.");
            ClearUrunFields();
            LoadUrunler();
        }

        private void btnUrunAra_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT UrunId AS [ID], UrunAdi AS [Ürün Adı], Kategori AS [Kategori], Fiyat AS [Birim Fiyat], Stok AS [Stok Adedi] " +
                           "FROM Urunler WHERE UrunAdi LIKE @Kelime";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Kelime", "%" + txtUrunAra.Text + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvUrunler.DataSource = dt;
            conn.Close();
        }

        private void btnUrunListele_Click(object sender, EventArgs e)
        {
            LoadUrunler();
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUrunler.CurrentRow != null)
            {
                txtUrunAdi.Text = Convert.ToString(dgvUrunler.CurrentRow.Cells["Ürün Adı"].Value);
                txtUrunKategori.Text = Convert.ToString(dgvUrunler.CurrentRow.Cells["Kategori"].Value);
                txtUrunFiyat.Text = Convert.ToString(dgvUrunler.CurrentRow.Cells["Birim Fiyat"].Value);
                txtUrunStok.Text = Convert.ToString(dgvUrunler.CurrentRow.Cells["Stok Adedi"].Value);
            }
        }

        private void ClearUrunFields()
        {
            txtUrunAdi.Text = "";
            txtUrunKategori.Text = "";
            txtUrunFiyat.Text = "";
            txtUrunStok.Text = "";
        }

        #endregion

        #region Siparişler CRUD & Stok Yönetimi

        private void LoadSiparisler()
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT s.SiparisId AS [ID], m.Ad + ' ' + m.Soyad AS [Müşteri], u.UrunAdi AS [Ürün], s.Adet AS [Adet], s.ToplamTutar AS [Toplam Tutar], s.SiparisTarihi AS [Sipariş Tarihi], s.MusteriId, s.UrunId " +
                           "FROM Siparisler s " +
                           "INNER JOIN Musteriler m ON s.MusteriId = m.MusteriId " +
                           "INNER JOIN Urunler u ON s.UrunId = u.UrunId";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisler.DataSource = dt;

           
            if (dgvSiparisler.Columns.Contains("MusteriId"))
                dgvSiparisler.Columns["MusteriId"].Visible = false;
            if (dgvSiparisler.Columns.Contains("UrunId"))
                dgvSiparisler.Columns["UrunId"].Visible = false;

            conn.Close();
        }

        private void FillMusteriCombobox()
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriId, Ad + ' ' + Soyad AS AdSoyad FROM Musteriler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            cbMusteriSecimi.DataSource = dt;
            cbMusteriSecimi.DisplayMember = "AdSoyad";
            cbMusteriSecimi.ValueMember = "MusteriId";
        }

        private void FillUrunCombobox()
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT UrunId, UrunAdi FROM Urunler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();

            cbUrunSecimi.DataSource = dt;
            cbUrunSecimi.DisplayMember = "UrunAdi";
            cbUrunSecimi.ValueMember = "UrunId";
        }

        private void CalculateSiparisTotal()
        {
            if (cbUrunSecimi.SelectedValue == null || cbUrunSecimi.SelectedValue is DataRowView || txtSiparisAdet.Text == "")
            {
                txtSiparisToplamTutar.Text = "0";
                return;
            }

            
            bool isNumeric = true;
            string text = txtSiparisAdet.Text;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9')
                {
                    isNumeric = false;
                }
            }

            if (isNumeric && text.Length > 0)
            {
                int urunId = Convert.ToInt32(cbUrunSecimi.SelectedValue);
                int adet = Convert.ToInt32(text);

                SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Fiyat FROM Urunler WHERE UrunId = @UrunId", conn);
                cmd.Parameters.AddWithValue("@UrunId", urunId);
                object result = cmd.ExecuteScalar();
                conn.Close();

                if (result != null)
                {
                    decimal fiyat = Convert.ToDecimal(result);
                    txtSiparisToplamTutar.Text = Convert.ToString(fiyat * adet);
                }
            }
            else
            {
                txtSiparisToplamTutar.Text = "0";
            }
        }

        private void txtSiparisAdet_TextChanged(object sender, EventArgs e)
        {
            CalculateSiparisTotal();
        }

        private void cbUrunSecimi_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateSiparisTotal();
        }

        private void btnSiparisEkle_Click(object sender, EventArgs e)
        {
            if (cbMusteriSecimi.SelectedValue == null || cbUrunSecimi.SelectedValue == null || txtSiparisAdet.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            int musteriId = Convert.ToInt32(cbMusteriSecimi.SelectedValue);
            int urunId = Convert.ToInt32(cbUrunSecimi.SelectedValue);
            int adet = Convert.ToInt32(txtSiparisAdet.Text);
            decimal toplamTutar = Convert.ToDecimal(txtSiparisToplamTutar.Text);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();

          
            SqlCommand checkStokCmd = new SqlCommand("SELECT Stok FROM Urunler WHERE UrunId = @UrunId", conn);
            checkStokCmd.Parameters.AddWithValue("@UrunId", urunId);
            int mevcutStok = Convert.ToInt32(checkStokCmd.ExecuteScalar());

            if (mevcutStok < adet)
            {
                MessageBox.Show("Yetersiz stok! Mevcut Stok: " + mevcutStok);
                conn.Close();
                return;
            }

           
            string insertQuery = "INSERT INTO Siparisler (MusteriId, UrunId, Adet, ToplamTutar) VALUES (@MusteriId, @UrunId, @Adet, @ToplamTutar)";
            SqlCommand cmd = new SqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@MusteriId", musteriId);
            cmd.Parameters.AddWithValue("@UrunId", urunId);
            cmd.Parameters.AddWithValue("@Adet", adet);
            cmd.Parameters.AddWithValue("@ToplamTutar", toplamTutar);
            cmd.ExecuteNonQuery();

           
            SqlCommand updateStokCmd = new SqlCommand("UPDATE Urunler SET Stok = Stok - @Adet WHERE UrunId = @UrunId", conn);
            updateStokCmd.Parameters.AddWithValue("@Adet", adet);
            updateStokCmd.Parameters.AddWithValue("@UrunId", urunId);
            updateStokCmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Sipariş başarıyla oluşturuldu, stok güncellendi.");
            txtSiparisAdet.Text = "";
            txtSiparisToplamTutar.Text = "";
            LoadSiparisler();
        }

        private void btnSiparisSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz siparişi tablodan seçin!");
                return;
            }

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["ID"].Value);
            int urunId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["UrunId"].Value);
            int adet = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["Adet"].Value);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();

            
            SqlCommand returnStokCmd = new SqlCommand("UPDATE Urunler SET Stok = Stok + @Adet WHERE UrunId = @UrunId", conn);
            returnStokCmd.Parameters.AddWithValue("@Adet", adet);
            returnStokCmd.Parameters.AddWithValue("@UrunId", urunId);
            returnStokCmd.ExecuteNonQuery();

            
            SqlCommand deleteCmd = new SqlCommand("DELETE FROM Siparisler WHERE SiparisId = @SiparisId", conn);
            deleteCmd.Parameters.AddWithValue("@SiparisId", siparisId);
            deleteCmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Sipariş başarıyla silindi ve ürün adedi stoğa iade edildi.");
            txtSiparisAdet.Text = "";
            txtSiparisToplamTutar.Text = "";
            LoadSiparisler();
        }

        private void btnSiparisGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz siparişi tablodan seçin!");
                return;
            }

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["ID"].Value);
            int eskiUrunId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["UrunId"].Value);
            int eskiAdet = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["Adet"].Value);

            int yeniMusteriId = Convert.ToInt32(cbMusteriSecimi.SelectedValue);
            int yeniUrunId = Convert.ToInt32(cbUrunSecimi.SelectedValue);
            int yeniAdet = Convert.ToInt32(txtSiparisAdet.Text);
            decimal yeniToplam = Convert.ToDecimal(txtSiparisToplamTutar.Text);

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();

            
            SqlCommand returnStokCmd = new SqlCommand("UPDATE Urunler SET Stok = Stok + @Adet WHERE UrunId = @UrunId", conn);
            returnStokCmd.Parameters.AddWithValue("@Adet", eskiAdet);
            returnStokCmd.Parameters.AddWithValue("@UrunId", eskiUrunId);
            returnStokCmd.ExecuteNonQuery();

            
            SqlCommand checkStokCmd = new SqlCommand("SELECT Stok FROM Urunler WHERE UrunId = @UrunId", conn);
            checkStokCmd.Parameters.AddWithValue("@UrunId", yeniUrunId);
            int yeniStok = Convert.ToInt32(checkStokCmd.ExecuteScalar());

            if (yeniStok < yeniAdet)
            {
                MessageBox.Show("Yetersiz stok! Değişiklikler iptal edildi. Mevcut Stok: " + yeniStok);
               
                SqlCommand rollbackCmd = new SqlCommand("UPDATE Urunler SET Stok = Stok - @Adet WHERE UrunId = @UrunId", conn);
                rollbackCmd.Parameters.AddWithValue("@Adet", eskiAdet);
                rollbackCmd.Parameters.AddWithValue("@UrunId", eskiUrunId);
                rollbackCmd.ExecuteNonQuery();
                conn.Close();
                return;
            }

            SqlCommand deductStokCmd = new SqlCommand("UPDATE Urunler SET Stok = Stok - @Adet WHERE UrunId = @UrunId", conn);
            deductStokCmd.Parameters.AddWithValue("@Adet", yeniAdet);
            deductStokCmd.Parameters.AddWithValue("@UrunId", yeniUrunId);
            deductStokCmd.ExecuteNonQuery();

            
            string updateQuery = "UPDATE Siparisler SET MusteriId=@MusteriId, UrunId=@UrunId, Adet=@Adet, ToplamTutar=@ToplamTutar WHERE SiparisId=@SiparisId";
            SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
            updateCmd.Parameters.AddWithValue("@MusteriId", yeniMusteriId);
            updateCmd.Parameters.AddWithValue("@UrunId", yeniUrunId);
            updateCmd.Parameters.AddWithValue("@Adet", yeniAdet);
            updateCmd.Parameters.AddWithValue("@ToplamTutar", yeniToplam);
            updateCmd.Parameters.AddWithValue("@SiparisId", siparisId);
            updateCmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Sipariş güncellendi, yeni stok durumları işlendi.");
            txtSiparisAdet.Text = "";
            txtSiparisToplamTutar.Text = "";
            LoadSiparisler();
        }

        private void btnSiparisAra_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT s.SiparisId AS [ID], m.Ad + ' ' + m.Soyad AS [Müşteri], u.UrunAdi AS [Ürün], s.Adet AS [Adet], s.ToplamTutar AS [Toplam Tutar], s.SiparisTarihi AS [Sipariş Tarihi], s.MusteriId, s.UrunId " +
                           "FROM Siparisler s " +
                           "INNER JOIN Musteriler m ON s.MusteriId = m.MusteriId " +
                           "INNER JOIN Urunler u ON s.UrunId = u.UrunId " +
                           "WHERE m.Ad LIKE @Kelime OR m.Soyad LIKE @Kelime";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Kelime", "%" + txtSiparisAra.Text + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisler.DataSource = dt;

            if (dgvSiparisler.Columns.Contains("MusteriId"))
                dgvSiparisler.Columns["MusteriId"].Visible = false;
            if (dgvSiparisler.Columns.Contains("UrunId"))
                dgvSiparisler.Columns["UrunId"].Visible = false;

            conn.Close();
        }

        private void btnSiparisListele_Click(object sender, EventArgs e)
        {
            LoadSiparisler();
            FillMusteriCombobox();
            FillUrunCombobox();
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSiparisler.CurrentRow != null)
            {
                cbMusteriSecimi.SelectedValue = dgvSiparisler.CurrentRow.Cells["MusteriId"].Value;
                cbUrunSecimi.SelectedValue = dgvSiparisler.CurrentRow.Cells["UrunId"].Value;
                txtSiparisAdet.Text = Convert.ToString(dgvSiparisler.CurrentRow.Cells["Adet"].Value);
                txtSiparisToplamTutar.Text = Convert.ToString(dgvSiparisler.CurrentRow.Cells["Toplam Tutar"].Value);
            }
        }

        #endregion

        #region Raporlar (8 Adet Buton Sorgusu)

       
        private void btnRapor1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT COUNT(*) AS [Toplam Ürün Çeşidi Sayısı] FROM Urunler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 2. Toplam Sipariş Sayısı
        private void btnRapor2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT COUNT(*) AS [Toplam Sipariş Sayısı] FROM Siparisler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 3. Toplam Kullanıcı Sayısı
        private void btnRapor3_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT COUNT(*) AS [Toplam Kayıtlı Sistem Kullanıcısı] FROM Kullanicilar", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 4. Toplam Müşteri Sayısı
        private void btnRapor4_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT COUNT(*) AS [Toplam Kayıtlı Müşteri Sayısı] FROM Musteriler", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 5. Müşteriler ASC Sıralama (A-Z)
        private void btnRapor5_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriId AS [ID], Ad AS [Adı], Soyad AS [Soyadı], Telefon, Eposta FROM Musteriler ORDER BY Ad ASC", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 6. Ürünler ASC Sıralama (Küçükten Büyüğe Fiyat)
        private void btnRapor6_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT UrunId AS [ID], UrunAdi AS [Ürün Adı], Kategori, Fiyat AS [Birim Fiyat], Stok FROM Urunler ORDER BY Fiyat ASC", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 7. Ürün ve Siparişler Arasında Between & Like İşlevsel Arama
        private void btnRapor7_Click(object sender, EventArgs e)
        {
            decimal minFiyat = 0;
            if (txtRaporMinFiyat.Text != "")
            {
                minFiyat = Convert.ToDecimal(txtRaporMinFiyat.Text);
            }

            decimal maxFiyat = 10000;
            if (txtRaporMaxFiyat.Text != "")
            {
                maxFiyat = Convert.ToDecimal(txtRaporMaxFiyat.Text);
            }

            string kelime = "%" + txtRaporKelime.Text + "%";

            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT s.SiparisId AS [Sipariş ID], m.Ad + ' ' + m.Soyad AS [Müşteri], u.UrunAdi AS [Ürün], u.Fiyat AS [Birim Fiyat], s.Adet AS [Adet], s.ToplamTutar AS [Toplam Tutar], s.SiparisTarihi AS [Sipariş Tarihi] " +
                           "FROM Siparisler s " +
                           "INNER JOIN Musteriler m ON s.MusteriId = m.MusteriId " +
                           "INNER JOIN Urunler u ON s.UrunId = u.UrunId " +
                           "WHERE u.Fiyat BETWEEN @MinFiyat AND @MaxFiyat AND u.UrunAdi LIKE @Kelime";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MinFiyat", minFiyat);
            cmd.Parameters.AddWithValue("@MaxFiyat", maxFiyat);
            cmd.Parameters.AddWithValue("@Kelime", kelime);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        // 8. Ürün ve Müşteri Group By Örneği
        private void btnRapor8_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            string query = "SELECT m.Ad + ' ' + m.Soyad AS [Müşteri], u.UrunAdi AS [Ürün], SUM(s.Adet) AS [Toplam Sipariş Adedi] " +
                           "FROM Siparisler s " +
                           "INNER JOIN Musteriler m ON s.MusteriId = m.MusteriId " +
                           "INNER JOIN Urunler u ON s.UrunId = u.UrunId " +
                           "GROUP BY m.Ad, m.Soyad, u.UrunAdi";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRaporSonuclari.DataSource = dt;
            conn.Close();
        }

        #endregion
    }
}
