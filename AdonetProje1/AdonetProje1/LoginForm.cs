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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "Resources", "restaurant_bg.png");
            if (System.IO.File.Exists(imagePath))
            {
                this.BackgroundImage = Image.FromFile(imagePath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            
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

            string query = "SELECT AdSoyad FROM Kullanicilar WHERE KullaniciAdi = @Username AND Sifre = @Password";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", txtKullaniciAdi.Text);
            cmd.Parameters.AddWithValue("@Password", txtSifre.Text);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string adSoyad = Convert.ToString(reader["AdSoyad"]);
                
                reader.Close();
                conn.Close();

                MessageBox.Show("Giriş Başarılı! Hoş geldiniz, " + adSoyad);

                
                MainForm mainForm = new MainForm(adSoyad);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                reader.Close();
                conn.Close();
                MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!");
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            
            RegisterForm regForm = new RegisterForm();
            regForm.Show();
            this.Hide();
        }
    }
}
