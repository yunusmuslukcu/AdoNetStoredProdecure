-- ==========================================
-- HASTANE YÖNETİM SİSTEMİ VERİTABANI BETİĞİ
-- ==========================================

-- Veritabanı varsa sil ve yeniden oluştur
USE master;
GO

IF DB_ID('HastaneDB') IS NOT NULL
BEGIN
    ALTER DATABASE HastaneDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HastaneDB;
END
GO

CREATE DATABASE HastaneDB;
GO

USE HastaneDB;
GO

-- ==========================================
-- TABLOLARIN OLUŞTURULMASI
-- ==========================================

-- 1. Kullanıcılar Tablosu (Giriş & Kayıt için)
CREATE TABLE Kullanicilar (
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(50) NOT NULL
);
GO

-- 2. Hastaneler Tablosu
CREATE TABLE Hastaneler (
    HastaneID INT IDENTITY(1,1) PRIMARY KEY,
    HastaneAdi NVARCHAR(100) NOT NULL,
    HastaneIlce NVARCHAR(50) NOT NULL,
    HastaneNumarasi NVARCHAR(20) NOT NULL,
    HastaneAdresi NVARCHAR(250) NOT NULL
);
GO

-- 3. Poliklinikler Tablosu (Hastaneye bağlı)
CREATE TABLE Poliklinikler (
    PoliklinikID INT IDENTITY(1,1) PRIMARY KEY,
    PoliklinikAdi NVARCHAR(100) NOT NULL,
    PoliklinikIcerdigiBolumler NVARCHAR(250) NOT NULL,
    HastaneID INT NOT NULL,
    CONSTRAINT FK_Poliklinikler_Hastaneler FOREIGN KEY (HastaneID) 
        REFERENCES Hastaneler(HastaneID) 
        ON DELETE CASCADE
);
GO

-- 4. Doktorlar Tablosu (Poliklinik ve dolayısıyla Hastaneye bağlı)
CREATE TABLE Doktorlar (
    DoktorID INT IDENTITY(1,1) PRIMARY KEY,
    DoktorAdi NVARCHAR(100) NOT NULL,
    DoktorYasi INT NOT NULL,
    DoktorCinsiyeti NVARCHAR(10) NOT NULL, -- Erkek / Kadın
    DoktorUzmanlikAlani NVARCHAR(100) NOT NULL,
    PoliklinikID INT NOT NULL,
    CONSTRAINT FK_Doktorlar_Poliklinikler FOREIGN KEY (PoliklinikID) 
        REFERENCES Poliklinikler(PoliklinikID) 
        ON DELETE CASCADE
);
GO


-- ==========================================
-- STORED PROCEDURE'LERİN OLUŞTURULMASI
-- ==========================================

-- --- KULLANICI İŞLEMLERİ ---

-- Kullanıcı Kayıt
CREATE PROCEDURE sp_KullaniciKayit
    @KullaniciAdi NVARCHAR(50),
    @Sifre NVARCHAR(50)
AS
BEGIN
    INSERT INTO Kullanicilar (KullaniciAdi, Sifre)
    VALUES (@KullaniciAdi, @Sifre);
END;
GO

-- Kullanıcı Giriş
CREATE PROCEDURE sp_KullaniciGiris
    @KullaniciAdi NVARCHAR(50),
    @Sifre NVARCHAR(50)
AS
BEGIN
    SELECT COUNT(1) FROM Kullanicilar 
    WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre;
END;
GO


-- --- HASTANE İŞLEMLERİ ---

-- Hastane Ekle
CREATE PROCEDURE sp_HastaneEkle
    @HastaneAdi NVARCHAR(100),
    @HastaneIlce NVARCHAR(50),
    @HastaneNumarasi NVARCHAR(20),
    @HastaneAdresi NVARCHAR(250)
AS
BEGIN
    INSERT INTO Hastaneler (HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi)
    VALUES (@HastaneAdi, @HastaneIlce, @HastaneNumarasi, @HastaneAdresi);
END;
GO

-- Hastane Listele
CREATE PROCEDURE sp_HastaneListele
AS
BEGIN
    SELECT HastaneID, HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi 
    FROM Hastaneler;
END;
GO

-- Hastane Güncelle
CREATE PROCEDURE sp_HastaneGuncelle
    @HastaneID INT,
    @HastaneAdi NVARCHAR(100),
    @HastaneIlce NVARCHAR(50),
    @HastaneNumarasi NVARCHAR(20),
    @HastaneAdresi NVARCHAR(250)
AS
BEGIN
    UPDATE Hastaneler
    SET HastaneAdi = @HastaneAdi,
        HastaneIlce = @HastaneIlce,
        HastaneNumarasi = @HastaneNumarasi,
        HastaneAdresi = @HastaneAdresi
    WHERE HastaneID = @HastaneID;
END;
GO

-- Hastane Sil
CREATE PROCEDURE sp_HastaneSil
    @HastaneID INT
AS
BEGIN
    DELETE FROM Hastaneler WHERE HastaneID = @HastaneID;
END;
GO


-- --- POLİKLİNİK İŞLEMLERİ ---

-- Poliklinik Ekle
CREATE PROCEDURE sp_PoliklinikEkle
    @PoliklinikAdi NVARCHAR(100),
    @PoliklinikIcerdigiBolumler NVARCHAR(250),
    @HastaneID INT
AS
BEGIN
    INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID)
    VALUES (@PoliklinikAdi, @PoliklinikIcerdigiBolumler, @HastaneID);
END;
GO

-- Poliklinik Listele
CREATE PROCEDURE sp_PoliklinikListele
AS
BEGIN
    SELECT p.PoliklinikID, p.PoliklinikAdi, p.PoliklinikIcerdigiBolumler, p.HastaneID, h.HastaneAdi
    FROM Poliklinikler p
    INNER JOIN Hastaneler h ON p.HastaneID = h.HastaneID;
END;
GO

-- Poliklinik Güncelle
CREATE PROCEDURE sp_PoliklinikGuncelle
    @PoliklinikID INT,
    @PoliklinikAdi NVARCHAR(100),
    @PoliklinikIcerdigiBolumler NVARCHAR(250),
    @HastaneID INT
AS
BEGIN
    UPDATE Poliklinikler
    SET PoliklinikAdi = @PoliklinikAdi,
        PoliklinikIcerdigiBolumler = @PoliklinikIcerdigiBolumler,
        HastaneID = @HastaneID
    WHERE PoliklinikID = @PoliklinikID;
END;
GO

-- Poliklinik Sil
CREATE PROCEDURE sp_PoliklinikSil
    @PoliklinikID INT
AS
BEGIN
    DELETE FROM Poliklinikler WHERE PoliklinikID = @PoliklinikID;
END;
GO


-- --- DOKTOR İŞLEMLERİ ---

-- Doktor Ekle
CREATE PROCEDURE sp_DoktorEkle
    @DoktorAdi NVARCHAR(100),
    @DoktorYasi INT,
    @DoktorCinsiyeti NVARCHAR(10),
    @DoktorUzmanlikAlani NVARCHAR(100),
    @PoliklinikID INT
AS
BEGIN
    INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID)
    VALUES (@DoktorAdi, @DoktorYasi, @DoktorCinsiyeti, @DoktorUzmanlikAlani, @PoliklinikID);
END;
GO

-- Doktor Listele
CREATE PROCEDURE sp_DoktorListele
AS
BEGIN
    SELECT d.DoktorID, d.DoktorAdi, d.DoktorYasi, d.DoktorCinsiyeti, d.DoktorUzmanlikAlani, 
           d.PoliklinikID, p.PoliklinikAdi, p.HastaneID, h.HastaneAdi
    FROM Doktorlar d
    INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
    INNER JOIN Hastaneler h ON p.HastaneID = h.HastaneID;
END;
GO

-- Doktor Güncelle
CREATE PROCEDURE sp_DoktorGuncelle
    @DoktorID INT,
    @DoktorAdi NVARCHAR(100),
    @DoktorYasi INT,
    @DoktorCinsiyeti NVARCHAR(10),
    @DoktorUzmanlikAlani NVARCHAR(100),
    @PoliklinikID INT
AS
BEGIN
    UPDATE Doktorlar
    SET DoktorAdi = @DoktorAdi,
        DoktorYasi = @DoktorYasi,
        DoktorCinsiyeti = @DoktorCinsiyeti,
        DoktorUzmanlikAlani = @DoktorUzmanlikAlani,
        PoliklinikID = @PoliklinikID
    WHERE DoktorID = @DoktorID;
END;
GO

-- Doktor Sil
CREATE PROCEDURE sp_DoktorSil
    @DoktorID INT
AS
BEGIN
    DELETE FROM Doktorlar WHERE DoktorID = @DoktorID;
END;
GO


-- ==========================================
-- ÖRNEK VERİLERİN EKLENMESİ
-- ==========================================

-- Örnek Kullanıcı
INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1234');
INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('hoca', 'şifre');

-- Örnek Hastaneler
INSERT INTO Hastaneler (HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi) 
VALUES ('Şişli Etfal Hastanesi', 'Şişli', '0212 373 50 00', 'Şişli Merkez Mahallesi, Halaskargazi Cd., 34360 Şişli/İstanbul');

INSERT INTO Hastaneler (HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi) 
VALUES ('Ankara Bilkent Şehir Hastanesi', 'Çankaya', '0312 552 60 00', 'Bilkent Blv. No:1, 06800 Çankaya/Ankara');

-- Örnek Poliklinikler
INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Dahiliye Polikliniği', 'Genel Dahiliye, Endokrinoloji, Gastroenteroloji', 1);

INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Kardiyoloji Polikliniği', 'Eko Odası, Efor Testi, Koroner Yoğun Bakım', 1);

INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Çocuk Sağlığı ve Hastalıkları', 'Pediatri, Çocuk Acil, Yenidoğan', 2);

-- Örnek Doktorlar
INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Ahmet Yılmaz', 45, 'Erkek', 'İç Hastalıkları Uzmanı', 1);

INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Ayşe Kaya', 38, 'Kadın', 'Kardiyolog (Doçent)', 2);

INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Mehmet Demir', 42, 'Erkek', 'Çocuk Sağlığı ve Gelişimi Uzmanı', 3);
GO
