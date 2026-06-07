-- Restoran Otomasyonu Veritabanı Kurulum Scripti
-- Sunucu Adı: .\SQLEXPRESS
-- Veritabanı Adı: RestoranDb

-- 1. Veritabanını Oluşturma
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'RestoranDb')
BEGIN
    ALTER DATABASE RestoranDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RestoranDb;
END
GO

CREATE DATABASE RestoranDb;
GO

USE RestoranDb;
GO

-- 2. Kullanıcılar Tablosu (Giriş / Kayıt Ol için)
CREATE TABLE Kullanicilar (
    KullaniciId INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(50) NOT NULL,
    AdSoyad NVARCHAR(100) NOT NULL
);
GO

-- 3. Müşteriler Tablosu
CREATE TABLE Musteriler (
    MusteriId INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Telefon NVARCHAR(20),
    Eposta NVARCHAR(100)
);
GO

-- 4. Ürünler Tablosu
CREATE TABLE Urunler (
    UrunId INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50),
    Fiyat DECIMAL(18,2) NOT NULL,
    Stok INT NOT NULL
);
GO

-- 5. Siparişler Tablosu (İlişkili)
CREATE TABLE Siparisler (
    SiparisId INT IDENTITY(1,1) PRIMARY KEY,
    MusteriId INT NOT NULL,
    UrunId INT NOT NULL,
    Adet INT NOT NULL,
    ToplamTutar DECIMAL(18,2) NOT NULL,
    SiparisTarihi DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Siparis_Musteri FOREIGN KEY (MusteriId) REFERENCES Musteriler(MusteriId) ON DELETE CASCADE,
    CONSTRAINT FK_Siparis_Urun FOREIGN KEY (UrunId) REFERENCES Urunler(UrunId) ON DELETE CASCADE
);
GO

-- Örnek Başlangıç Verileri (Test Etmeyi Kolaylaştırmak İçin)
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad) VALUES 
('admin', '1234', 'Ahmet Yılmaz'),
('kasa1', '1111', 'Zeynep Kaya');

INSERT INTO Musteriler (Ad, Soyad, Telefon, Eposta) VALUES 
('Mehmet', 'Öztürk', '0532 111 22 33', 'mehmet@email.com'),
('Ayşe', 'Demir', '0544 222 33 44', 'ayse@email.com'),
('Mustafa', 'Şahin', '0505 333 44 55', 'mustafa@email.com'),
('Fatma', 'Çelik', '0555 444 55 66', 'fatma@email.com'),
('Emre', 'Arslan', '0533 555 66 77', 'emre@email.com');

INSERT INTO Urunler (UrunAdi, Kategori, Fiyat, Stok) VALUES 
('Adana Kebap', 'Ana Yemek', 280.00, 100),
('Urfa Kebap', 'Ana Yemek', 270.00, 80),
('Mercimek Çorbası', 'Çorba', 70.00, 150),
('Künefe', 'Tatlı', 120.00, 60),
('Sütlaç', 'Tatlı', 90.00, 40),
('Ayran', 'İçecek', 30.00, 300),
('Kola', 'İçecek', 45.00, 250);

INSERT INTO Siparisler (MusteriId, UrunId, Adet, ToplamTutar, SiparisTarihi) VALUES 
(1, 1, 2, 560.00, '2026-05-20 12:30:00'),
(1, 6, 2, 60.00, '2026-05-20 12:32:00'),
(2, 3, 1, 70.00, '2026-05-21 13:15:00'),
(2, 4, 1, 120.00, '2026-05-21 13:40:00'),
(3, 2, 3, 810.00, '2026-05-22 09:00:00'),
(4, 5, 2, 180.00, '2026-05-22 09:10:00'),
(5, 7, 4, 180.00, '2026-05-22 09:20:00');
GO
