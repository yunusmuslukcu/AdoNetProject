namespace AdonetProje1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblActiveUser = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnUrunler = new System.Windows.Forms.Button();
            this.btnSiparisler = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            
            // Panels
            this.panelMusteriler = new System.Windows.Forms.Panel();
            this.panelUrunler = new System.Windows.Forms.Panel();
            this.panelSiparisler = new System.Windows.Forms.Panel();
            this.panelRaporlar = new System.Windows.Forms.Panel();
            this.btnMusteriListele = new System.Windows.Forms.Button();
            this.btnUrunListele = new System.Windows.Forms.Button();
            this.btnSiparisListele = new System.Windows.Forms.Button();

            // Musteriler Controls
            this.lblMusteriHeader = new System.Windows.Forms.Label();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.lblMusteriAd = new System.Windows.Forms.Label();
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            this.lblMusteriSoyad = new System.Windows.Forms.Label();
            this.txtMusteriSoyad = new System.Windows.Forms.TextBox();
            this.lblMusteriTelefon = new System.Windows.Forms.Label();
            this.txtMusteriTelefon = new System.Windows.Forms.TextBox();
            this.lblMusteriEposta = new System.Windows.Forms.Label();
            this.txtMusteriEposta = new System.Windows.Forms.TextBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.btnMusteriSil = new System.Windows.Forms.Button();
            this.btnMusteriGuncelle = new System.Windows.Forms.Button();
            this.txtMusteriAra = new System.Windows.Forms.TextBox();
            this.btnMusteriAra = new System.Windows.Forms.Button();
            this.lblMusteriAra = new System.Windows.Forms.Label();

            // Urunler Controls
            this.lblUrunHeader = new System.Windows.Forms.Label();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblUrunKategori = new System.Windows.Forms.Label();
            this.txtUrunKategori = new System.Windows.Forms.TextBox();
            this.lblUrunFiyat = new System.Windows.Forms.Label();
            this.txtUrunFiyat = new System.Windows.Forms.TextBox();
            this.lblUrunStok = new System.Windows.Forms.Label();
            this.txtUrunStok = new System.Windows.Forms.TextBox();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.btnUrunSil = new System.Windows.Forms.Button();
            this.btnUrunGuncelle = new System.Windows.Forms.Button();
            this.txtUrunAra = new System.Windows.Forms.TextBox();
            this.btnUrunAra = new System.Windows.Forms.Button();
            this.lblUrunAra = new System.Windows.Forms.Label();

            // Siparisler Controls
            this.lblSiparisHeader = new System.Windows.Forms.Label();
            this.dgvSiparisler = new System.Windows.Forms.DataGridView();
            this.lblSiparisMusteri = new System.Windows.Forms.Label();
            this.cbMusteriSecimi = new System.Windows.Forms.ComboBox();
            this.lblSiparisUrun = new System.Windows.Forms.Label();
            this.cbUrunSecimi = new System.Windows.Forms.ComboBox();
            this.lblSiparisAdet = new System.Windows.Forms.Label();
            this.txtSiparisAdet = new System.Windows.Forms.TextBox();
            this.lblSiparisToplamTutar = new System.Windows.Forms.Label();
            this.txtSiparisToplamTutar = new System.Windows.Forms.TextBox();
            this.btnSiparisEkle = new System.Windows.Forms.Button();
            this.btnSiparisSil = new System.Windows.Forms.Button();
            this.btnSiparisGuncelle = new System.Windows.Forms.Button();
            this.txtSiparisAra = new System.Windows.Forms.TextBox();
            this.btnSiparisAra = new System.Windows.Forms.Button();
            this.lblSiparisAra = new System.Windows.Forms.Label();

            // Raporlar Controls
            this.lblRaporHeader = new System.Windows.Forms.Label();
            this.dgvRaporSonuclari = new System.Windows.Forms.DataGridView();
            this.panelRaporButonlari = new System.Windows.Forms.Panel();
            this.btnRapor1 = new System.Windows.Forms.Button();
            this.btnRapor2 = new System.Windows.Forms.Button();
            this.btnRapor3 = new System.Windows.Forms.Button();
            this.btnRapor4 = new System.Windows.Forms.Button();
            this.btnRapor5 = new System.Windows.Forms.Button();
            this.btnRapor6 = new System.Windows.Forms.Button();
            this.btnRapor7 = new System.Windows.Forms.Button();
            this.btnRapor8 = new System.Windows.Forms.Button();
            
            // Between & Like Params Panel
            this.panelRaporParams = new System.Windows.Forms.Panel();
            this.lblRaporMinFiyat = new System.Windows.Forms.Label();
            this.txtRaporMinFiyat = new System.Windows.Forms.TextBox();
            this.lblRaporMaxFiyat = new System.Windows.Forms.Label();
            this.txtRaporMaxFiyat = new System.Windows.Forms.TextBox();
            this.lblRaporKelime = new System.Windows.Forms.Label();
            this.txtRaporKelime = new System.Windows.Forms.TextBox();

            this.panelSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            
            this.panelMusteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            
            this.panelUrunler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            
            this.panelSiparisler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            
            this.panelRaporlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporSonuclari)).BeginInit();
            this.panelRaporButonlari.SuspendLayout();
            this.panelRaporParams.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelSidebar.Controls.Add(this.lblActiveUser);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.btnMusteriler);
            this.panelSidebar.Controls.Add(this.btnUrunler);
            this.panelSidebar.Controls.Add(this.btnSiparisler);
            this.panelSidebar.Controls.Add(this.btnRaporlar);
            this.panelSidebar.Controls.Add(this.btnCikisYap);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 661);
            this.panelSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLogo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblLogo.Location = new System.Drawing.Point(10, 15);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(200, 30);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "RESTORAN LEZZET";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblActiveUser
            // 
            this.lblActiveUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblActiveUser.ForeColor = System.Drawing.Color.LightGray;
            this.lblActiveUser.Location = new System.Drawing.Point(10, 45);
            this.lblActiveUser.Name = "lblActiveUser";
            this.lblActiveUser.Size = new System.Drawing.Size(200, 20);
            this.lblActiveUser.TabIndex = 1;
            this.lblActiveUser.Text = "Kullanıcı: Admin";
            this.lblActiveUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriler.FlatAppearance.BorderSize = 0;
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriler.ForeColor = System.Drawing.Color.White;
            this.btnMusteriler.Location = new System.Drawing.Point(0, 90);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(220, 50);
            this.btnMusteriler.TabIndex = 2;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.UseVisualStyleBackColor = true;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            this.btnMusteriler.MouseEnter += new System.EventHandler(this.SidebarButton_MouseEnter);
            this.btnMusteriler.MouseLeave += new System.EventHandler(this.SidebarButton_MouseLeave);
            // 
            // btnUrunler
            // 
            this.btnUrunler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUrunler.FlatAppearance.BorderSize = 0;
            this.btnUrunler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunler.ForeColor = System.Drawing.Color.White;
            this.btnUrunler.Location = new System.Drawing.Point(0, 145);
            this.btnUrunler.Name = "btnUrunler";
            this.btnUrunler.Size = new System.Drawing.Size(220, 50);
            this.btnUrunler.TabIndex = 3;
            this.btnUrunler.Text = "Ürünler";
            this.btnUrunler.UseVisualStyleBackColor = true;
            this.btnUrunler.Click += new System.EventHandler(this.btnUrunler_Click);
            this.btnUrunler.MouseEnter += new System.EventHandler(this.SidebarButton_MouseEnter);
            this.btnUrunler.MouseLeave += new System.EventHandler(this.SidebarButton_MouseLeave);
            // 
            // btnSiparisler
            // 
            this.btnSiparisler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSiparisler.FlatAppearance.BorderSize = 0;
            this.btnSiparisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisler.ForeColor = System.Drawing.Color.White;
            this.btnSiparisler.Location = new System.Drawing.Point(0, 200);
            this.btnSiparisler.Name = "btnSiparisler";
            this.btnSiparisler.Size = new System.Drawing.Size(220, 50);
            this.btnSiparisler.TabIndex = 4;
            this.btnSiparisler.Text = "Siparişler";
            this.btnSiparisler.UseVisualStyleBackColor = true;
            this.btnSiparisler.Click += new System.EventHandler(this.btnSiparisler_Click);
            this.btnSiparisler.MouseEnter += new System.EventHandler(this.SidebarButton_MouseEnter);
            this.btnSiparisler.MouseLeave += new System.EventHandler(this.SidebarButton_MouseLeave);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(0, 255);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(220, 50);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            this.btnRaporlar.MouseEnter += new System.EventHandler(this.SidebarButton_MouseEnter);
            this.btnRaporlar.MouseLeave += new System.EventHandler(this.SidebarButton_MouseLeave);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.BackColor = System.Drawing.Color.Crimson;
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikisYap.ForeColor = System.Drawing.Color.White;
            this.btnCikisYap.Location = new System.Drawing.Point(0, 611);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(220, 50);
            this.btnCikisYap.TabIndex = 6;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.Transparent;
            this.panelContent.Controls.Add(this.panelMusteriler);
            this.panelContent.Controls.Add(this.panelUrunler);
            this.panelContent.Controls.Add(this.panelSiparisler);
            this.panelContent.Controls.Add(this.panelRaporlar);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(220, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(864, 661);
            this.panelContent.TabIndex = 1;
            // 
            // panelMusteriler
            // 
            this.panelMusteriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelMusteriler.Controls.Add(this.btnMusteriListele);
            this.panelMusteriler.Controls.Add(this.lblMusteriAra);
            this.panelMusteriler.Controls.Add(this.btnMusteriAra);
            this.panelMusteriler.Controls.Add(this.txtMusteriAra);
            this.panelMusteriler.Controls.Add(this.btnMusteriGuncelle);
            this.panelMusteriler.Controls.Add(this.btnMusteriSil);
            this.panelMusteriler.Controls.Add(this.btnMusteriEkle);
            this.panelMusteriler.Controls.Add(this.txtMusteriEposta);
            this.panelMusteriler.Controls.Add(this.lblMusteriEposta);
            this.panelMusteriler.Controls.Add(this.txtMusteriTelefon);
            this.panelMusteriler.Controls.Add(this.lblMusteriTelefon);
            this.panelMusteriler.Controls.Add(this.txtMusteriSoyad);
            this.panelMusteriler.Controls.Add(this.lblMusteriSoyad);
            this.panelMusteriler.Controls.Add(this.txtMusteriAd);
            this.panelMusteriler.Controls.Add(this.lblMusteriAd);
            this.panelMusteriler.Controls.Add(this.dgvMusteriler);
            this.panelMusteriler.Controls.Add(this.lblMusteriHeader);
            this.panelMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMusteriler.Location = new System.Drawing.Point(0, 0);
            this.panelMusteriler.Name = "panelMusteriler";
            this.panelMusteriler.Size = new System.Drawing.Size(864, 661);
            this.panelMusteriler.TabIndex = 0;
            // 
            // lblMusteriHeader
            // 
            this.lblMusteriHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblMusteriHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriHeader.ForeColor = System.Drawing.Color.White;
            this.lblMusteriHeader.Location = new System.Drawing.Point(20, 20);
            this.lblMusteriHeader.Name = "lblMusteriHeader";
            this.lblMusteriHeader.Size = new System.Drawing.Size(820, 40);
            this.lblMusteriHeader.TabIndex = 0;
            this.lblMusteriHeader.Text = "   MÜŞTERİ YÖNETİMİ";
            this.lblMusteriHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvMusteriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMusteriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMusteriler.Location = new System.Drawing.Point(20, 310);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.Size = new System.Drawing.Size(820, 330);
            this.dgvMusteriler.TabIndex = 14;
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);
            // 
            // lblMusteriAd
            // 
            this.lblMusteriAd.AutoSize = true;
            this.lblMusteriAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblMusteriAd.Location = new System.Drawing.Point(25, 80);
            this.lblMusteriAd.Name = "lblMusteriAd";
            this.lblMusteriAd.Size = new System.Drawing.Size(29, 17);
            this.lblMusteriAd.TabIndex = 1;
            this.lblMusteriAd.Text = "Ad:";
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriAd.Location = new System.Drawing.Point(25, 100);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.Size = new System.Drawing.Size(180, 24);
            this.txtMusteriAd.TabIndex = 2;
            // 
            // lblMusteriSoyad
            // 
            this.lblMusteriSoyad.AutoSize = true;
            this.lblMusteriSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriSoyad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblMusteriSoyad.Location = new System.Drawing.Point(25, 140);
            this.lblMusteriSoyad.Name = "lblMusteriSoyad";
            this.lblMusteriSoyad.Size = new System.Drawing.Size(50, 17);
            this.lblMusteriSoyad.TabIndex = 3;
            this.lblMusteriSoyad.Text = "Soyad:";
            // 
            // txtMusteriSoyad
            // 
            this.txtMusteriSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriSoyad.Location = new System.Drawing.Point(25, 160);
            this.txtMusteriSoyad.Name = "txtMusteriSoyad";
            this.txtMusteriSoyad.Size = new System.Drawing.Size(180, 24);
            this.txtMusteriSoyad.TabIndex = 4;
            // 
            // lblMusteriTelefon
            // 
            this.lblMusteriTelefon.AutoSize = true;
            this.lblMusteriTelefon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriTelefon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblMusteriTelefon.Location = new System.Drawing.Point(230, 80);
            this.lblMusteriTelefon.Name = "lblMusteriTelefon";
            this.lblMusteriTelefon.Size = new System.Drawing.Size(59, 17);
            this.lblMusteriTelefon.TabIndex = 5;
            this.lblMusteriTelefon.Text = "Telefon:";
            // 
            // txtMusteriTelefon
            // 
            this.txtMusteriTelefon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriTelefon.Location = new System.Drawing.Point(230, 100);
            this.txtMusteriTelefon.Name = "txtMusteriTelefon";
            this.txtMusteriTelefon.Size = new System.Drawing.Size(180, 24);
            this.txtMusteriTelefon.TabIndex = 6;
            // 
            // lblMusteriEposta
            // 
            this.lblMusteriEposta.AutoSize = true;
            this.lblMusteriEposta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriEposta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblMusteriEposta.Location = new System.Drawing.Point(230, 140);
            this.lblMusteriEposta.Name = "lblMusteriEposta";
            this.lblMusteriEposta.Size = new System.Drawing.Size(57, 17);
            this.lblMusteriEposta.TabIndex = 7;
            this.lblMusteriEposta.Text = "E-posta:";
            // 
            // txtMusteriEposta
            // 
            this.txtMusteriEposta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriEposta.Location = new System.Drawing.Point(230, 160);
            this.txtMusteriEposta.Name = "txtMusteriEposta";
            this.txtMusteriEposta.Size = new System.Drawing.Size(180, 24);
            this.txtMusteriEposta.TabIndex = 8;
            // 
            // btnMusteriEkle
            // 
            this.btnMusteriEkle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMusteriEkle.FlatAppearance.BorderSize = 0;
            this.btnMusteriEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriEkle.ForeColor = System.Drawing.Color.White;
            this.btnMusteriEkle.Location = new System.Drawing.Point(25, 210);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(110, 35);
            this.btnMusteriEkle.TabIndex = 9;
            this.btnMusteriEkle.Text = "Ekle";
            this.btnMusteriEkle.UseVisualStyleBackColor = false;
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);
            // 
            // btnMusteriSil
            // 
            this.btnMusteriSil.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMusteriSil.FlatAppearance.BorderSize = 0;
            this.btnMusteriSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriSil.ForeColor = System.Drawing.Color.White;
            this.btnMusteriSil.Location = new System.Drawing.Point(150, 210);
            this.btnMusteriSil.Name = "btnMusteriSil";
            this.btnMusteriSil.Size = new System.Drawing.Size(110, 35);
            this.btnMusteriSil.TabIndex = 10;
            this.btnMusteriSil.Text = "Sil";
            this.btnMusteriSil.UseVisualStyleBackColor = false;
            this.btnMusteriSil.Click += new System.EventHandler(this.btnMusteriSil_Click);
            // 
            // btnMusteriGuncelle
            // 
            this.btnMusteriGuncelle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMusteriGuncelle.FlatAppearance.BorderSize = 0;
            this.btnMusteriGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnMusteriGuncelle.Location = new System.Drawing.Point(275, 210);
            this.btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            this.btnMusteriGuncelle.Size = new System.Drawing.Size(110, 35);
            this.btnMusteriGuncelle.TabIndex = 11;
            this.btnMusteriGuncelle.Text = "Güncelle";
            this.btnMusteriGuncelle.UseVisualStyleBackColor = false;
            this.btnMusteriGuncelle.Click += new System.EventHandler(this.btnMusteriGuncelle_Click);
            // 
            // btnMusteriListele
            // 
            this.btnMusteriListele.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMusteriListele.FlatAppearance.BorderSize = 0;
            this.btnMusteriListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriListele.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriListele.ForeColor = System.Drawing.Color.White;
            this.btnMusteriListele.Location = new System.Drawing.Point(400, 210);
            this.btnMusteriListele.Name = "btnMusteriListele";
            this.btnMusteriListele.Size = new System.Drawing.Size(110, 35);
            this.btnMusteriListele.TabIndex = 16;
            this.btnMusteriListele.Text = "Listele";
            this.btnMusteriListele.UseVisualStyleBackColor = false;
            this.btnMusteriListele.Click += new System.EventHandler(this.btnMusteriListele_Click);
            // 
            // lblMusteriAra
            // 
            this.lblMusteriAra.AutoSize = true;
            this.lblMusteriAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblMusteriAra.Location = new System.Drawing.Point(460, 80);
            this.lblMusteriAra.Name = "lblMusteriAra";
            this.lblMusteriAra.Size = new System.Drawing.Size(89, 17);
            this.lblMusteriAra.TabIndex = 12;
            this.lblMusteriAra.Text = "Müşteri Ara:";
            // 
            // txtMusteriAra
            // 
            this.txtMusteriAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriAra.Location = new System.Drawing.Point(460, 100);
            this.txtMusteriAra.Name = "txtMusteriAra";
            this.txtMusteriAra.Size = new System.Drawing.Size(250, 24);
            this.txtMusteriAra.TabIndex = 13;
            // 
            // btnMusteriAra
            // 
            this.btnMusteriAra.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMusteriAra.FlatAppearance.BorderSize = 0;
            this.btnMusteriAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriAra.ForeColor = System.Drawing.Color.White;
            this.btnMusteriAra.Location = new System.Drawing.Point(720, 95);
            this.btnMusteriAra.Name = "btnMusteriAra";
            this.btnMusteriAra.Size = new System.Drawing.Size(100, 32);
            this.btnMusteriAra.TabIndex = 15;
            this.btnMusteriAra.Text = "Ara";
            this.btnMusteriAra.UseVisualStyleBackColor = false;
            this.btnMusteriAra.Click += new System.EventHandler(this.btnMusteriAra_Click);
            // 
            // panelUrunler
            // 
            this.panelUrunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelUrunler.Controls.Add(this.btnUrunListele);
            this.panelUrunler.Controls.Add(this.lblUrunAra);
            this.panelUrunler.Controls.Add(this.btnUrunAra);
            this.panelUrunler.Controls.Add(this.txtUrunAra);
            this.panelUrunler.Controls.Add(this.btnUrunGuncelle);
            this.panelUrunler.Controls.Add(this.btnUrunSil);
            this.panelUrunler.Controls.Add(this.btnUrunEkle);
            this.panelUrunler.Controls.Add(this.txtUrunStok);
            this.panelUrunler.Controls.Add(this.lblUrunStok);
            this.panelUrunler.Controls.Add(this.txtUrunFiyat);
            this.panelUrunler.Controls.Add(this.lblUrunFiyat);
            this.panelUrunler.Controls.Add(this.txtUrunKategori);
            this.panelUrunler.Controls.Add(this.lblUrunKategori);
            this.panelUrunler.Controls.Add(this.txtUrunAdi);
            this.panelUrunler.Controls.Add(this.lblUrunAdi);
            this.panelUrunler.Controls.Add(this.dgvUrunler);
            this.panelUrunler.Controls.Add(this.lblUrunHeader);
            this.panelUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUrunler.Location = new System.Drawing.Point(0, 0);
            this.panelUrunler.Name = "panelUrunler";
            this.panelUrunler.Size = new System.Drawing.Size(864, 661);
            this.panelUrunler.TabIndex = 1;
            this.panelUrunler.Visible = false;
            // 
            // lblUrunHeader
            // 
            this.lblUrunHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblUrunHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunHeader.ForeColor = System.Drawing.Color.White;
            this.lblUrunHeader.Location = new System.Drawing.Point(20, 20);
            this.lblUrunHeader.Name = "lblUrunHeader";
            this.lblUrunHeader.Size = new System.Drawing.Size(820, 40);
            this.lblUrunHeader.TabIndex = 0;
            this.lblUrunHeader.Text = "   ÜRÜN YÖNETİMİ";
            this.lblUrunHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Location = new System.Drawing.Point(20, 310);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(820, 330);
            this.dgvUrunler.TabIndex = 14;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblUrunAdi.Location = new System.Drawing.Point(25, 80);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(68, 17);
            this.lblUrunAdi.TabIndex = 1;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunAdi.Location = new System.Drawing.Point(25, 100);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(180, 24);
            this.txtUrunAdi.TabIndex = 2;
            // 
            // lblUrunKategori
            // 
            this.lblUrunKategori.AutoSize = true;
            this.lblUrunKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblUrunKategori.Location = new System.Drawing.Point(25, 140);
            this.lblUrunKategori.Name = "lblUrunKategori";
            this.lblUrunKategori.Size = new System.Drawing.Size(65, 17);
            this.lblUrunKategori.TabIndex = 3;
            this.lblUrunKategori.Text = "Kategori:";
            // 
            // txtUrunKategori
            // 
            this.txtUrunKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunKategori.Location = new System.Drawing.Point(25, 160);
            this.txtUrunKategori.Name = "txtUrunKategori";
            this.txtUrunKategori.Size = new System.Drawing.Size(180, 24);
            this.txtUrunKategori.TabIndex = 4;
            // 
            // lblUrunFiyat
            // 
            this.lblUrunFiyat.AutoSize = true;
            this.lblUrunFiyat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblUrunFiyat.Location = new System.Drawing.Point(230, 80);
            this.lblUrunFiyat.Name = "lblUrunFiyat";
            this.lblUrunFiyat.Size = new System.Drawing.Size(43, 17);
            this.lblUrunFiyat.TabIndex = 5;
            this.lblUrunFiyat.Text = "Fiyat:";
            // 
            // txtUrunFiyat
            // 
            this.txtUrunFiyat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunFiyat.Location = new System.Drawing.Point(230, 100);
            this.txtUrunFiyat.Name = "txtUrunFiyat";
            this.txtUrunFiyat.Size = new System.Drawing.Size(180, 24);
            this.txtUrunFiyat.TabIndex = 6;
            // 
            // lblUrunStok
            // 
            this.lblUrunStok.AutoSize = true;
            this.lblUrunStok.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblUrunStok.Location = new System.Drawing.Point(230, 140);
            this.lblUrunStok.Name = "lblUrunStok";
            this.lblUrunStok.Size = new System.Drawing.Size(39, 17);
            this.lblUrunStok.TabIndex = 7;
            this.lblUrunStok.Text = "Stok:";
            // 
            // txtUrunStok
            // 
            this.txtUrunStok.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunStok.Location = new System.Drawing.Point(230, 160);
            this.txtUrunStok.Name = "txtUrunStok";
            this.txtUrunStok.Size = new System.Drawing.Size(180, 24);
            this.txtUrunStok.TabIndex = 8;
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUrunEkle.FlatAppearance.BorderSize = 0;
            this.btnUrunEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunEkle.ForeColor = System.Drawing.Color.White;
            this.btnUrunEkle.Location = new System.Drawing.Point(25, 210);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(110, 35);
            this.btnUrunEkle.TabIndex = 9;
            this.btnUrunEkle.Text = "Ekle";
            this.btnUrunEkle.UseVisualStyleBackColor = false;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // btnUrunSil
            // 
            this.btnUrunSil.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUrunSil.FlatAppearance.BorderSize = 0;
            this.btnUrunSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunSil.ForeColor = System.Drawing.Color.White;
            this.btnUrunSil.Location = new System.Drawing.Point(150, 210);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new System.Drawing.Size(110, 35);
            this.btnUrunSil.TabIndex = 10;
            this.btnUrunSil.Text = "Sil";
            this.btnUrunSil.UseVisualStyleBackColor = false;
            this.btnUrunSil.Click += new System.EventHandler(this.btnUrunSil_Click);
            // 
            // btnUrunGuncelle
            // 
            this.btnUrunGuncelle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUrunGuncelle.FlatAppearance.BorderSize = 0;
            this.btnUrunGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnUrunGuncelle.Location = new System.Drawing.Point(275, 210);
            this.btnUrunGuncelle.Name = "btnUrunGuncelle";
            this.btnUrunGuncelle.Size = new System.Drawing.Size(110, 35);
            this.btnUrunGuncelle.TabIndex = 11;
            this.btnUrunGuncelle.Text = "Güncelle";
            this.btnUrunGuncelle.UseVisualStyleBackColor = false;
            this.btnUrunGuncelle.Click += new System.EventHandler(this.btnUrunGuncelle_Click);
            // 
            // btnUrunListele
            // 
            this.btnUrunListele.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUrunListele.FlatAppearance.BorderSize = 0;
            this.btnUrunListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunListele.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunListele.ForeColor = System.Drawing.Color.White;
            this.btnUrunListele.Location = new System.Drawing.Point(400, 210);
            this.btnUrunListele.Name = "btnUrunListele";
            this.btnUrunListele.Size = new System.Drawing.Size(110, 35);
            this.btnUrunListele.TabIndex = 16;
            this.btnUrunListele.Text = "Listele";
            this.btnUrunListele.UseVisualStyleBackColor = false;
            this.btnUrunListele.Click += new System.EventHandler(this.btnUrunListele_Click);
            // 
            // lblUrunAra
            // 
            this.lblUrunAra.AutoSize = true;
            this.lblUrunAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblUrunAra.Location = new System.Drawing.Point(460, 80);
            this.lblUrunAra.Name = "lblUrunAra";
            this.lblUrunAra.Size = new System.Drawing.Size(67, 17);
            this.lblUrunAra.TabIndex = 12;
            this.lblUrunAra.Text = "Ürün Ara:";
            // 
            // txtUrunAra
            // 
            this.txtUrunAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunAra.Location = new System.Drawing.Point(460, 100);
            this.txtUrunAra.Name = "txtUrunAra";
            this.txtUrunAra.Size = new System.Drawing.Size(250, 24);
            this.txtUrunAra.TabIndex = 13;
            // 
            // btnUrunAra
            // 
            this.btnUrunAra.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUrunAra.FlatAppearance.BorderSize = 0;
            this.btnUrunAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunAra.ForeColor = System.Drawing.Color.White;
            this.btnUrunAra.Location = new System.Drawing.Point(720, 95);
            this.btnUrunAra.Name = "btnUrunAra";
            this.btnUrunAra.Size = new System.Drawing.Size(100, 32);
            this.btnUrunAra.TabIndex = 15;
            this.btnUrunAra.Text = "Ara";
            this.btnUrunAra.UseVisualStyleBackColor = false;
            this.btnUrunAra.Click += new System.EventHandler(this.btnUrunAra_Click);
            // 
            // panelSiparisler
            // 
            this.panelSiparisler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelSiparisler.Controls.Add(this.btnSiparisListele);
            this.panelSiparisler.Controls.Add(this.lblSiparisAra);
            this.panelSiparisler.Controls.Add(this.btnSiparisAra);
            this.panelSiparisler.Controls.Add(this.txtSiparisAra);
            this.panelSiparisler.Controls.Add(this.btnSiparisGuncelle);
            this.panelSiparisler.Controls.Add(this.btnSiparisSil);
            this.panelSiparisler.Controls.Add(this.btnSiparisEkle);
            this.panelSiparisler.Controls.Add(this.txtSiparisToplamTutar);
            this.panelSiparisler.Controls.Add(this.lblSiparisToplamTutar);
            this.panelSiparisler.Controls.Add(this.txtSiparisAdet);
            this.panelSiparisler.Controls.Add(this.lblSiparisAdet);
            this.panelSiparisler.Controls.Add(this.cbUrunSecimi);
            this.panelSiparisler.Controls.Add(this.lblSiparisUrun);
            this.panelSiparisler.Controls.Add(this.cbMusteriSecimi);
            this.panelSiparisler.Controls.Add(this.lblSiparisMusteri);
            this.panelSiparisler.Controls.Add(this.dgvSiparisler);
            this.panelSiparisler.Controls.Add(this.lblSiparisHeader);
            this.panelSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSiparisler.Location = new System.Drawing.Point(0, 0);
            this.panelSiparisler.Name = "panelSiparisler";
            this.panelSiparisler.Size = new System.Drawing.Size(864, 661);
            this.panelSiparisler.TabIndex = 2;
            this.panelSiparisler.Visible = false;
            // 
            // lblSiparisHeader
            // 
            this.lblSiparisHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSiparisHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisHeader.ForeColor = System.Drawing.Color.White;
            this.lblSiparisHeader.Location = new System.Drawing.Point(20, 20);
            this.lblSiparisHeader.Name = "lblSiparisHeader";
            this.lblSiparisHeader.Size = new System.Drawing.Size(820, 40);
            this.lblSiparisHeader.TabIndex = 0;
            this.lblSiparisHeader.Text = "   SİPARİŞ YÖNETİMİ";
            this.lblSiparisHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvSiparisler
            // 
            this.dgvSiparisler.AllowUserToAddRows = false;
            this.dgvSiparisler.AllowUserToDeleteRows = false;
            this.dgvSiparisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSiparisler.BackgroundColor = System.Drawing.Color.White;
            this.dgvSiparisler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSiparisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparisler.Location = new System.Drawing.Point(20, 310);
            this.dgvSiparisler.Name = "dgvSiparisler";
            this.dgvSiparisler.ReadOnly = true;
            this.dgvSiparisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparisler.Size = new System.Drawing.Size(820, 330);
            this.dgvSiparisler.TabIndex = 15;
            this.dgvSiparisler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSiparisler_CellClick);
            // 
            // lblSiparisMusteri
            // 
            this.lblSiparisMusteri.AutoSize = true;
            this.lblSiparisMusteri.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisMusteri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblSiparisMusteri.Location = new System.Drawing.Point(25, 80);
            this.lblSiparisMusteri.Name = "lblSiparisMusteri";
            this.lblSiparisMusteri.Size = new System.Drawing.Size(59, 17);
            this.lblSiparisMusteri.TabIndex = 1;
            this.lblSiparisMusteri.Text = "Müşteri:";
            // 
            // cbMusteriSecimi
            // 
            this.cbMusteriSecimi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMusteriSecimi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbMusteriSecimi.FormattingEnabled = true;
            this.cbMusteriSecimi.Location = new System.Drawing.Point(25, 100);
            this.cbMusteriSecimi.Name = "cbMusteriSecimi";
            this.cbMusteriSecimi.Size = new System.Drawing.Size(180, 25);
            this.cbMusteriSecimi.TabIndex = 2;
            // 
            // lblSiparisUrun
            // 
            this.lblSiparisUrun.AutoSize = true;
            this.lblSiparisUrun.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisUrun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblSiparisUrun.Location = new System.Drawing.Point(25, 140);
            this.lblSiparisUrun.Name = "lblSiparisUrun";
            this.lblSiparisUrun.Size = new System.Drawing.Size(42, 17);
            this.lblSiparisUrun.TabIndex = 3;
            this.lblSiparisUrun.Text = "Ürün:";
            // 
            // cbUrunSecimi
            // 
            this.cbUrunSecimi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUrunSecimi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbUrunSecimi.FormattingEnabled = true;
            this.cbUrunSecimi.Location = new System.Drawing.Point(25, 160);
            this.cbUrunSecimi.Name = "cbUrunSecimi";
            this.cbUrunSecimi.Size = new System.Drawing.Size(180, 25);
            this.cbUrunSecimi.TabIndex = 4;
            this.cbUrunSecimi.SelectedIndexChanged += new System.EventHandler(this.cbUrunSecimi_SelectedIndexChanged);
            // 
            // lblSiparisAdet
            // 
            this.lblSiparisAdet.AutoSize = true;
            this.lblSiparisAdet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisAdet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblSiparisAdet.Location = new System.Drawing.Point(230, 80);
            this.lblSiparisAdet.Name = "lblSiparisAdet";
            this.lblSiparisAdet.Size = new System.Drawing.Size(41, 17);
            this.lblSiparisAdet.TabIndex = 5;
            this.lblSiparisAdet.Text = "Adet:";
            // 
            // txtSiparisAdet
            // 
            this.txtSiparisAdet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisAdet.Location = new System.Drawing.Point(230, 100);
            this.txtSiparisAdet.Name = "txtSiparisAdet";
            this.txtSiparisAdet.Size = new System.Drawing.Size(180, 24);
            this.txtSiparisAdet.TabIndex = 6;
            this.txtSiparisAdet.TextChanged += new System.EventHandler(this.txtSiparisAdet_TextChanged);
            // 
            // lblSiparisToplamTutar
            // 
            this.lblSiparisToplamTutar.AutoSize = true;
            this.lblSiparisToplamTutar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisToplamTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblSiparisToplamTutar.Location = new System.Drawing.Point(230, 140);
            this.lblSiparisToplamTutar.Name = "lblSiparisToplamTutar";
            this.lblSiparisToplamTutar.Size = new System.Drawing.Size(93, 17);
            this.lblSiparisToplamTutar.TabIndex = 7;
            this.lblSiparisToplamTutar.Text = "Toplam Tutar:";
            // 
            // txtSiparisToplamTutar
            // 
            this.txtSiparisToplamTutar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisToplamTutar.Location = new System.Drawing.Point(230, 160);
            this.txtSiparisToplamTutar.Name = "txtSiparisToplamTutar";
            this.txtSiparisToplamTutar.ReadOnly = true;
            this.txtSiparisToplamTutar.Size = new System.Drawing.Size(180, 24);
            this.txtSiparisToplamTutar.TabIndex = 8;
            // 
            // btnSiparisEkle
            // 
            this.btnSiparisEkle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSiparisEkle.FlatAppearance.BorderSize = 0;
            this.btnSiparisEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisEkle.ForeColor = System.Drawing.Color.White;
            this.btnSiparisEkle.Location = new System.Drawing.Point(25, 210);
            this.btnSiparisEkle.Name = "btnSiparisEkle";
            this.btnSiparisEkle.Size = new System.Drawing.Size(110, 35);
            this.btnSiparisEkle.TabIndex = 9;
            this.btnSiparisEkle.Text = "Ekle";
            this.btnSiparisEkle.UseVisualStyleBackColor = false;
            this.btnSiparisEkle.Click += new System.EventHandler(this.btnSiparisEkle_Click);
            // 
            // btnSiparisSil
            // 
            this.btnSiparisSil.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSiparisSil.FlatAppearance.BorderSize = 0;
            this.btnSiparisSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisSil.ForeColor = System.Drawing.Color.White;
            this.btnSiparisSil.Location = new System.Drawing.Point(150, 210);
            this.btnSiparisSil.Name = "btnSiparisSil";
            this.btnSiparisSil.Size = new System.Drawing.Size(110, 35);
            this.btnSiparisSil.TabIndex = 10;
            this.btnSiparisSil.Text = "Sil";
            this.btnSiparisSil.UseVisualStyleBackColor = false;
            this.btnSiparisSil.Click += new System.EventHandler(this.btnSiparisSil_Click);
            // 
            // btnSiparisGuncelle
            // 
            this.btnSiparisGuncelle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSiparisGuncelle.FlatAppearance.BorderSize = 0;
            this.btnSiparisGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnSiparisGuncelle.Location = new System.Drawing.Point(275, 210);
            this.btnSiparisGuncelle.Name = "btnSiparisGuncelle";
            this.btnSiparisGuncelle.Size = new System.Drawing.Size(110, 35);
            this.btnSiparisGuncelle.TabIndex = 11;
            this.btnSiparisGuncelle.Text = "Güncelle";
            this.btnSiparisGuncelle.UseVisualStyleBackColor = false;
            this.btnSiparisGuncelle.Click += new System.EventHandler(this.btnSiparisGuncelle_Click);
            // 
            // btnSiparisListele
            // 
            this.btnSiparisListele.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSiparisListele.FlatAppearance.BorderSize = 0;
            this.btnSiparisListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisListele.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisListele.ForeColor = System.Drawing.Color.White;
            this.btnSiparisListele.Location = new System.Drawing.Point(400, 210);
            this.btnSiparisListele.Name = "btnSiparisListele";
            this.btnSiparisListele.Size = new System.Drawing.Size(110, 35);
            this.btnSiparisListele.TabIndex = 17;
            this.btnSiparisListele.Text = "Listele";
            this.btnSiparisListele.UseVisualStyleBackColor = false;
            this.btnSiparisListele.Click += new System.EventHandler(this.btnSiparisListele_Click);
            // 
            // lblSiparisAra
            // 
            this.lblSiparisAra.AutoSize = true;
            this.lblSiparisAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparisAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblSiparisAra.Location = new System.Drawing.Point(460, 80);
            this.lblSiparisAra.Name = "lblSiparisAra";
            this.lblSiparisAra.Size = new System.Drawing.Size(78, 17);
            this.lblSiparisAra.TabIndex = 12;
            this.lblSiparisAra.Text = "Müşteri Adı:";
            // 
            // txtSiparisAra
            // 
            this.txtSiparisAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisAra.Location = new System.Drawing.Point(460, 100);
            this.txtSiparisAra.Name = "txtSiparisAra";
            this.txtSiparisAra.Size = new System.Drawing.Size(250, 24);
            this.txtSiparisAra.TabIndex = 13;
            // 
            // btnSiparisAra
            // 
            this.btnSiparisAra.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSiparisAra.FlatAppearance.BorderSize = 0;
            this.btnSiparisAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisAra.ForeColor = System.Drawing.Color.White;
            this.btnSiparisAra.Location = new System.Drawing.Point(720, 95);
            this.btnSiparisAra.Name = "btnSiparisAra";
            this.btnSiparisAra.Size = new System.Drawing.Size(100, 32);
            this.btnSiparisAra.TabIndex = 16;
            this.btnSiparisAra.Text = "Sipariş Ara";
            this.btnSiparisAra.UseVisualStyleBackColor = false;
            this.btnSiparisAra.Click += new System.EventHandler(this.btnSiparisAra_Click);
            // 
            // panelRaporlar
            // 
            this.panelRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelRaporlar.Controls.Add(this.panelRaporParams);
            this.panelRaporlar.Controls.Add(this.panelRaporButonlari);
            this.panelRaporlar.Controls.Add(this.dgvRaporSonuclari);
            this.panelRaporlar.Controls.Add(this.lblRaporHeader);
            this.panelRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRaporlar.Location = new System.Drawing.Point(0, 0);
            this.panelRaporlar.Name = "panelRaporlar";
            this.panelRaporlar.Size = new System.Drawing.Size(864, 661);
            this.panelRaporlar.TabIndex = 3;
            this.panelRaporlar.Visible = false;
            // 
            // lblRaporHeader
            // 
            this.lblRaporHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRaporHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporHeader.ForeColor = System.Drawing.Color.White;
            this.lblRaporHeader.Location = new System.Drawing.Point(20, 20);
            this.lblRaporHeader.Name = "lblRaporHeader";
            this.lblRaporHeader.Size = new System.Drawing.Size(820, 40);
            this.lblRaporHeader.TabIndex = 0;
            this.lblRaporHeader.Text = "   RESTORAN RAPORLARI VE TEMEL SORGULAR";
            this.lblRaporHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvRaporSonuclari
            // 
            this.dgvRaporSonuclari.AllowUserToAddRows = false;
            this.dgvRaporSonuclari.AllowUserToDeleteRows = false;
            this.dgvRaporSonuclari.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRaporSonuclari.BackgroundColor = System.Drawing.Color.White;
            this.dgvRaporSonuclari.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRaporSonuclari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRaporSonuclari.Location = new System.Drawing.Point(20, 395);
            this.dgvRaporSonuclari.Name = "dgvRaporSonuclari";
            this.dgvRaporSonuclari.ReadOnly = true;
            this.dgvRaporSonuclari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRaporSonuclari.Size = new System.Drawing.Size(820, 245);
            this.dgvRaporSonuclari.TabIndex = 3;
            // 
            // panelRaporButonlari
            // 
            this.panelRaporButonlari.Controls.Add(this.btnRapor8);
            this.panelRaporButonlari.Controls.Add(this.btnRapor7);
            this.panelRaporButonlari.Controls.Add(this.btnRapor6);
            this.panelRaporButonlari.Controls.Add(this.btnRapor5);
            this.panelRaporButonlari.Controls.Add(this.btnRapor4);
            this.panelRaporButonlari.Controls.Add(this.btnRapor3);
            this.panelRaporButonlari.Controls.Add(this.btnRapor2);
            this.panelRaporButonlari.Controls.Add(this.btnRapor1);
            this.panelRaporButonlari.Location = new System.Drawing.Point(20, 165);
            this.panelRaporButonlari.Name = "panelRaporButonlari";
            this.panelRaporButonlari.Size = new System.Drawing.Size(820, 215);
            this.panelRaporButonlari.TabIndex = 2;
            // 
            // btnRapor1
            // 
            this.btnRapor1.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor1.FlatAppearance.BorderSize = 0;
            this.btnRapor1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor1.ForeColor = System.Drawing.Color.White;
            this.btnRapor1.Location = new System.Drawing.Point(10, 10);
            this.btnRapor1.Name = "btnRapor1";
            this.btnRapor1.Size = new System.Drawing.Size(185, 45);
            this.btnRapor1.TabIndex = 0;
            this.btnRapor1.Text = "Toplam Ürün Sayısı";
            this.btnRapor1.UseVisualStyleBackColor = false;
            this.btnRapor1.Click += new System.EventHandler(this.btnRapor1_Click);
            // 
            // btnRapor2
            // 
            this.btnRapor2.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor2.FlatAppearance.BorderSize = 0;
            this.btnRapor2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor2.ForeColor = System.Drawing.Color.White;
            this.btnRapor2.Location = new System.Drawing.Point(210, 10);
            this.btnRapor2.Name = "btnRapor2";
            this.btnRapor2.Size = new System.Drawing.Size(185, 45);
            this.btnRapor2.TabIndex = 1;
            this.btnRapor2.Text = "Toplam Sipariş Sayısı";
            this.btnRapor2.UseVisualStyleBackColor = false;
            this.btnRapor2.Click += new System.EventHandler(this.btnRapor2_Click);
            // 
            // btnRapor3
            // 
            this.btnRapor3.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor3.FlatAppearance.BorderSize = 0;
            this.btnRapor3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor3.ForeColor = System.Drawing.Color.White;
            this.btnRapor3.Location = new System.Drawing.Point(410, 10);
            this.btnRapor3.Name = "btnRapor3";
            this.btnRapor3.Size = new System.Drawing.Size(185, 45);
            this.btnRapor3.TabIndex = 2;
            this.btnRapor3.Text = "Toplam Kullanıcı Sayısı";
            this.btnRapor3.UseVisualStyleBackColor = false;
            this.btnRapor3.Click += new System.EventHandler(this.btnRapor3_Click);
            // 
            // btnRapor4
            // 
            this.btnRapor4.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor4.FlatAppearance.BorderSize = 0;
            this.btnRapor4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor4.ForeColor = System.Drawing.Color.White;
            this.btnRapor4.Location = new System.Drawing.Point(610, 10);
            this.btnRapor4.Name = "btnRapor4";
            this.btnRapor4.Size = new System.Drawing.Size(185, 45);
            this.btnRapor4.TabIndex = 3;
            this.btnRapor4.Text = "Toplam Müşteri Sayısı";
            this.btnRapor4.UseVisualStyleBackColor = false;
            this.btnRapor4.Click += new System.EventHandler(this.btnRapor4_Click);
            // 
            // btnRapor5
            // 
            this.btnRapor5.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor5.FlatAppearance.BorderSize = 0;
            this.btnRapor5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor5.ForeColor = System.Drawing.Color.White;
            this.btnRapor5.Location = new System.Drawing.Point(10, 70);
            this.btnRapor5.Name = "btnRapor5";
            this.btnRapor5.Size = new System.Drawing.Size(185, 45);
            this.btnRapor5.TabIndex = 4;
            this.btnRapor5.Text = "Müşteriler ASC (A-Z)";
            this.btnRapor5.UseVisualStyleBackColor = false;
            this.btnRapor5.Click += new System.EventHandler(this.btnRapor5_Click);
            // 
            // btnRapor6
            // 
            this.btnRapor6.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor6.FlatAppearance.BorderSize = 0;
            this.btnRapor6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor6.ForeColor = System.Drawing.Color.White;
            this.btnRapor6.Location = new System.Drawing.Point(210, 70);
            this.btnRapor6.Name = "btnRapor6";
            this.btnRapor6.Size = new System.Drawing.Size(185, 45);
            this.btnRapor6.TabIndex = 5;
            this.btnRapor6.Text = "Ürünler ASC (Fiyat)";
            this.btnRapor6.UseVisualStyleBackColor = false;
            this.btnRapor6.Click += new System.EventHandler(this.btnRapor6_Click);
            // 
            // btnRapor7
            // 
            this.btnRapor7.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor7.FlatAppearance.BorderSize = 0;
            this.btnRapor7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor7.ForeColor = System.Drawing.Color.White;
            this.btnRapor7.Location = new System.Drawing.Point(410, 70);
            this.btnRapor7.Name = "btnRapor7";
            this.btnRapor7.Size = new System.Drawing.Size(185, 45);
            this.btnRapor7.TabIndex = 6;
            this.btnRapor7.Text = "Between & Like Filtresi";
            this.btnRapor7.UseVisualStyleBackColor = false;
            this.btnRapor7.Click += new System.EventHandler(this.btnRapor7_Click);
            // 
            // btnRapor8
            // 
            this.btnRapor8.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRapor8.FlatAppearance.BorderSize = 0;
            this.btnRapor8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor8.ForeColor = System.Drawing.Color.White;
            this.btnRapor8.Location = new System.Drawing.Point(610, 70);
            this.btnRapor8.Name = "btnRapor8";
            this.btnRapor8.Size = new System.Drawing.Size(185, 45);
            this.btnRapor8.TabIndex = 7;
            this.btnRapor8.Text = "Müşteri Dağılımı (Group By)";
            this.btnRapor8.UseVisualStyleBackColor = false;
            this.btnRapor8.Click += new System.EventHandler(this.btnRapor8_Click);
            // 
            // panelRaporParams
            // 
            this.panelRaporParams.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelRaporParams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRaporParams.Controls.Add(this.txtRaporKelime);
            this.panelRaporParams.Controls.Add(this.lblRaporKelime);
            this.panelRaporParams.Controls.Add(this.txtRaporMaxFiyat);
            this.panelRaporParams.Controls.Add(this.lblRaporMaxFiyat);
            this.panelRaporParams.Controls.Add(this.txtRaporMinFiyat);
            this.panelRaporParams.Controls.Add(this.lblRaporMinFiyat);
            this.panelRaporParams.Location = new System.Drawing.Point(20, 80);
            this.panelRaporParams.Name = "panelRaporParams";
            this.panelRaporParams.Size = new System.Drawing.Size(820, 70);
            this.panelRaporParams.TabIndex = 1;
            // 
            // lblRaporMinFiyat
            // 
            this.lblRaporMinFiyat.AutoSize = true;
            this.lblRaporMinFiyat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporMinFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblRaporMinFiyat.Location = new System.Drawing.Point(10, 12);
            this.lblRaporMinFiyat.Name = "lblRaporMinFiyat";
            this.lblRaporMinFiyat.Size = new System.Drawing.Size(65, 15);
            this.lblRaporMinFiyat.TabIndex = 0;
            this.lblRaporMinFiyat.Text = "Min Fiyat:";
            // 
            // txtRaporMinFiyat
            // 
            this.txtRaporMinFiyat.Location = new System.Drawing.Point(10, 32);
            this.txtRaporMinFiyat.Name = "txtRaporMinFiyat";
            this.txtRaporMinFiyat.Size = new System.Drawing.Size(120, 20);
            this.txtRaporMinFiyat.TabIndex = 1;
            this.txtRaporMinFiyat.Text = "0";
            // 
            // lblRaporMaxFiyat
            // 
            this.lblRaporMaxFiyat.AutoSize = true;
            this.lblRaporMaxFiyat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporMaxFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblRaporMaxFiyat.Location = new System.Drawing.Point(160, 12);
            this.lblRaporMaxFiyat.Name = "lblRaporMaxFiyat";
            this.lblRaporMaxFiyat.Size = new System.Drawing.Size(67, 15);
            this.lblRaporMaxFiyat.TabIndex = 2;
            this.lblRaporMaxFiyat.Text = "Max Fiyat:";
            // 
            // txtRaporMaxFiyat
            // 
            this.txtRaporMaxFiyat.Location = new System.Drawing.Point(160, 32);
            this.txtRaporMaxFiyat.Name = "txtRaporMaxFiyat";
            this.txtRaporMaxFiyat.Size = new System.Drawing.Size(120, 20);
            this.txtRaporMaxFiyat.TabIndex = 3;
            this.txtRaporMaxFiyat.Text = "1000";
            // 
            // lblRaporKelime
            // 
            this.lblRaporKelime.AutoSize = true;
            this.lblRaporKelime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporKelime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblRaporKelime.Location = new System.Drawing.Point(310, 12);
            this.lblRaporKelime.Name = "lblRaporKelime";
            this.lblRaporKelime.Size = new System.Drawing.Size(126, 15);
            this.lblRaporKelime.TabIndex = 4;
            this.lblRaporKelime.Text = "Ürün Adı Like (İçeren):";
            // 
            // txtRaporKelime
            // 
            this.txtRaporKelime.Location = new System.Drawing.Point(310, 32);
            this.txtRaporKelime.Name = "txtRaporKelime";
            this.txtRaporKelime.Size = new System.Drawing.Size(200, 20);
            this.txtRaporKelime.TabIndex = 5;
            this.txtRaporKelime.Text = "Kebap";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 661);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restoran Lezzet Otomasyonu - Yönetim Paneli";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            
            this.panelMusteriler.ResumeLayout(false);
            this.panelMusteriler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            
            this.panelUrunler.ResumeLayout(false);
            this.panelUrunler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            
            this.panelSiparisler.ResumeLayout(false);
            this.panelSiparisler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            
            this.panelRaporlar.ResumeLayout(false);
            this.panelRaporlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporSonuclari)).EndInit();
            this.panelRaporButonlari.ResumeLayout(false);
            this.panelRaporParams.ResumeLayout(false);
            this.panelRaporParams.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblActiveUser;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnUrunler;
        private System.Windows.Forms.Button btnSiparisler;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Panel panelContent;
        
        // Panels
        private System.Windows.Forms.Panel panelMusteriler;
        private System.Windows.Forms.Panel panelUrunler;
        private System.Windows.Forms.Panel panelSiparisler;
        private System.Windows.Forms.Panel panelRaporlar;

        // Musteriler Controls
        private System.Windows.Forms.Label lblMusteriHeader;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.Label lblMusteriAd;
        private System.Windows.Forms.TextBox txtMusteriAd;
        private System.Windows.Forms.Label lblMusteriSoyad;
        private System.Windows.Forms.TextBox txtMusteriSoyad;
        private System.Windows.Forms.Label lblMusteriTelefon;
        private System.Windows.Forms.TextBox txtMusteriTelefon;
        private System.Windows.Forms.Label lblMusteriEposta;
        private System.Windows.Forms.TextBox txtMusteriEposta;
        private System.Windows.Forms.Button btnMusteriEkle;
        private System.Windows.Forms.Button btnMusteriSil;
        private System.Windows.Forms.Button btnMusteriGuncelle;
        private System.Windows.Forms.TextBox txtMusteriAra;
        private System.Windows.Forms.Button btnMusteriAra;
        private System.Windows.Forms.Label lblMusteriAra;

        // Urunler Controls
        private System.Windows.Forms.Label lblUrunHeader;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblUrunKategori;
        private System.Windows.Forms.TextBox txtUrunKategori;
        private System.Windows.Forms.Label lblUrunFiyat;
        private System.Windows.Forms.TextBox txtUrunFiyat;
        private System.Windows.Forms.Label lblUrunStok;
        private System.Windows.Forms.TextBox txtUrunStok;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.Button btnUrunSil;
        private System.Windows.Forms.Button btnUrunGuncelle;
        private System.Windows.Forms.TextBox txtUrunAra;
        private System.Windows.Forms.Button btnUrunAra;
        private System.Windows.Forms.Label lblUrunAra;

        // Siparisler Controls
        private System.Windows.Forms.Label lblSiparisHeader;
        private System.Windows.Forms.DataGridView dgvSiparisler;
        private System.Windows.Forms.Label lblSiparisMusteri;
        private System.Windows.Forms.ComboBox cbMusteriSecimi;
        private System.Windows.Forms.Label lblSiparisUrun;
        private System.Windows.Forms.ComboBox cbUrunSecimi;
        private System.Windows.Forms.Label lblSiparisAdet;
        private System.Windows.Forms.TextBox txtSiparisAdet;
        private System.Windows.Forms.Label lblSiparisToplamTutar;
        private System.Windows.Forms.TextBox txtSiparisToplamTutar;
        private System.Windows.Forms.Button btnSiparisEkle;
        private System.Windows.Forms.Button btnSiparisSil;
        private System.Windows.Forms.Button btnSiparisGuncelle;
        private System.Windows.Forms.TextBox txtSiparisAra;
        private System.Windows.Forms.Button btnSiparisAra;
        private System.Windows.Forms.Label lblSiparisAra;

        // Raporlar Controls
        private System.Windows.Forms.Label lblRaporHeader;
        private System.Windows.Forms.DataGridView dgvRaporSonuclari;
        private System.Windows.Forms.Panel panelRaporButonlari;
        private System.Windows.Forms.Button btnRapor1;
        private System.Windows.Forms.Button btnRapor2;
        private System.Windows.Forms.Button btnRapor3;
        private System.Windows.Forms.Button btnRapor4;
        private System.Windows.Forms.Button btnRapor5;
        private System.Windows.Forms.Button btnRapor6;
        private System.Windows.Forms.Button btnRapor7;
        private System.Windows.Forms.Button btnRapor8;
        
        // Between & Like Params Panel
        private System.Windows.Forms.Panel panelRaporParams;
        private System.Windows.Forms.Label lblRaporMinFiyat;
        private System.Windows.Forms.TextBox txtRaporMinFiyat;
        private System.Windows.Forms.Label lblRaporMaxFiyat;
        private System.Windows.Forms.TextBox txtRaporMaxFiyat;
        private System.Windows.Forms.Label lblRaporKelime;
        private System.Windows.Forms.TextBox txtRaporKelime;
        private System.Windows.Forms.Button btnMusteriListele;
        private System.Windows.Forms.Button btnUrunListele;
        private System.Windows.Forms.Button btnSiparisListele;
    }
}
