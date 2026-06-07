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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "Resources", "restaurant_bg.png");
            if (System.IO.File.Exists(imagePath))
            {
                this.BackgroundImage = Image.FromFile(imagePath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            
            if (txtAdSoyad.Text == "")
            {
                MessageBox.Show("Ad Soyad alanı boş bırakılamaz!");
                return;
            }
            if (txtKullaniciAdi.Text == "")
            {
                MessageBox.Show("Kullanıcı adı alanı boş bırakılamaz!");
                return;
            }
            if (txtSifre.Text == "")
            {
                MessageBox.Show("Şifre alanı boş bırakılamaz!");
                return;
            }

            
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();

           
            string checkQuery = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @Username";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@Username", txtKullaniciAdi.Text);
            
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            {
                conn.Close();
                MessageBox.Show("Bu kullanıcı adı zaten alınmış! Lütfen farklı bir kullanıcı adı seçin.");
                return;
            }

            // Yeni kullanıcıyı ekle
            string insertQuery = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad) VALUES (@Username, @Password, @FullName)";
            SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
            insertCmd.Parameters.AddWithValue("@Username", txtKullaniciAdi.Text);
            insertCmd.Parameters.AddWithValue("@Password", txtSifre.Text);
            insertCmd.Parameters.AddWithValue("@FullName", txtAdSoyad.Text);

            insertCmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Kayıt Başarılı! Giriş ekranına yönlendiriliyorsunuz.");

            // Giriş ekranına dön
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            // Giriş ekranına geri dön
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
