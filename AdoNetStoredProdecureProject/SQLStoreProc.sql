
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




-- 1. Kullanıcılar Tablosu 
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

-- 3. Poliklinikler Tablosu (Hastaneye Bağlı - Cascade Delete Aktif)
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

-- 4. Doktorlar Tablosu (Poliklinik ve Hastaneye Bağlı - Cascade Delete Aktif)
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


-- ====================================================================
-- BÖLÜM 3: SAKLI YORDAMLARIN (STORED PROCEDURES) TANIMLANMASI
-- ====================================================================

-- ----------------- KULLANICI İŞLEMLERİ -----------------

-- Kullanıcı Kayıt Prosedürü
CREATE PROCEDURE sp_KullaniciKayit
    @KullaniciAdi NVARCHAR(50),
    @Sifre NVARCHAR(50)
AS
BEGIN
    INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@KullaniciAdi, @Sifre);
END;
GO

-- Kullanıcı Giriş Prosedürü
CREATE PROCEDURE sp_KullaniciGiris
    @KullaniciAdi NVARCHAR(50),
    @Sifre NVARCHAR(50)
AS
BEGIN
    SELECT COUNT(1) FROM Kullanicilar 
    WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre;
END;
GO


-- ----------------- HASTANE İŞLEMLERİ -----------------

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
    SELECT HastaneID, HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi FROM Hastaneler;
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

-- Hastane Ara
CREATE PROCEDURE sp_HastaneAra
    @AramaTerimi NVARCHAR(100)
AS
BEGIN
    SELECT HastaneID, HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi 
    FROM Hastaneler
    WHERE HastaneAdi LIKE '%' + @AramaTerimi + '%' 
       OR HastaneIlce LIKE '%' + @AramaTerimi + '%';
END;
GO


-- ----------------- POLİKLİNİK İŞLEMLERİ -----------------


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

-- Poliklinik Ara
CREATE PROCEDURE sp_PoliklinikAra
    @AramaTerimi NVARCHAR(100)
AS
BEGIN
    SELECT p.PoliklinikID, p.PoliklinikAdi, p.PoliklinikIcerdigiBolumler, p.HastaneID, h.HastaneAdi
    FROM Poliklinikler p
    INNER JOIN Hastaneler h ON p.HastaneID = h.HastaneID
    WHERE p.PoliklinikAdi LIKE '%' + @AramaTerimi + '%' 
       OR p.PoliklinikIcerdigiBolumler LIKE '%' + @AramaTerimi + '%'
       OR h.HastaneAdi LIKE '%' + @AramaTerimi + '%';
END;
GO


-- ----------------- DOKTOR İŞLEMLERİ -----------------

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

-- Doktor Ara
CREATE PROCEDURE sp_DoktorAra
    @AramaTerimi NVARCHAR(100)
AS
BEGIN
    SELECT d.DoktorID, d.DoktorAdi, d.DoktorYasi, d.DoktorCinsiyeti, d.DoktorUzmanlikAlani, 
           d.PoliklinikID, p.PoliklinikAdi, p.HastaneID, h.HastaneAdi
    FROM Doktorlar d
    INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
    INNER JOIN Hastaneler h ON p.HastaneID = h.HastaneID
    WHERE d.DoktorAdi LIKE '%' + @AramaTerimi + '%' 
       OR d.DoktorUzmanlikAlani LIKE '%' + @AramaTerimi + '%' 
       OR p.PoliklinikAdi LIKE '%' + @AramaTerimi + '%'
       OR h.HastaneAdi LIKE '%' + @AramaTerimi + '%';
END;
GO





INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1234');
INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('hoca', 'sifre');

INSERT INTO Hastaneler (HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi) 
VALUES ('Şişli Etfal Hastanesi', 'Şişli', '0212 373 50 00', 'Şişli Merkez Mahallesi, Halaskargazi Cd., 34360 Şişli/İstanbul');

INSERT INTO Hastaneler (HastaneAdi, HastaneIlce, HastaneNumarasi, HastaneAdresi) 
VALUES ('Ankara Bilkent Şehir Hastanesi', 'Çankaya', '0312 552 60 00', 'Bilkent Blv. No:1, 06800 Çankaya/Ankara');


INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Dahiliye Polikliniği', 'Genel Dahiliye, Endokrinoloji, Gastroenteroloji', 1);

INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Kardiyoloji Polikliniği', 'Eko Odası, Efor Testi, Koroner Yoğun Bakım', 1);

INSERT INTO Poliklinikler (PoliklinikAdi, PoliklinikIcerdigiBolumler, HastaneID) 
VALUES ('Çocuk Sağlığı ve Hastalıkları', 'Pediatri, Çocuk Acil, Yenidoğan', 2);


INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Ahmet Yılmaz', 45, 'Erkek', 'İç Hastalıkları Uzmanı', 1);

INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Ayşe Kaya', 38, 'Kadın', 'Kardiyolog (Doçent)', 2);

INSERT INTO Doktorlar (DoktorAdi, DoktorYasi, DoktorCinsiyeti, DoktorUzmanlikAlani, PoliklinikID) 
VALUES ('Dr. Mehmet Demir', 42, 'Erkek', 'Çocuk Sağlığı ve Gelişimi Uzmanı', 3);
GO






-- Rapor 1: Toplam Hastane Sayısı
SELECT COUNT(*) AS [Toplam Hastane Sayısı] FROM Hastaneler;

-- Rapor 2: Toplam Doktor Sayısı
SELECT COUNT(*) AS [Toplam Doktor Sayısı] FROM Doktorlar;

-- Rapor 3: Toplam Poliklinik Sayısı
SELECT COUNT(*) AS [Toplam Poliklinik Sayısı] FROM Poliklinikler;

-- Rapor 4: Toplam Kayıtlı Kullanıcı Sayısı
SELECT COUNT(*) AS [Toplam Kullanıcı Sayısı] FROM Kullanicilar;

-- Rapor 5: Hastaneleri Z-A Alfabetik Sıralama
SELECT HastaneID AS [ID], HastaneAdi AS [Hastane Adı], HastaneIlce AS [İlçe], HastaneNumarasi AS [Telefon], HastaneAdresi AS [Adres] 
FROM Hastaneler 
ORDER BY HastaneAdi DESC;

-- Rapor 6: Doktorları Z-A Alfabetik Sıralama
SELECT DoktorID AS [ID], DoktorAdi AS [Doktor Adı], DoktorYasi AS [Yaş], DoktorCinsiyeti AS [Cinsiyet], DoktorUzmanlikAlani AS [Uzmanlık Alanı] 
FROM Doktorlar 
ORDER BY DoktorAdi DESC;

-- Rapor 7: Poliklinikleri Z-A Alfabetik Sıralama
SELECT PoliklinikID AS [ID], PoliklinikAdi AS [Poliklinik Adı], PoliklinikIcerdigiBolumler AS [İçerdiği Bölümler] 
FROM Poliklinikler 
ORDER BY PoliklinikAdi DESC;

-- Rapor 8: Group By ve Left Join (Hastanelerin Doktor Sayılarına Dağılımı)
SELECT h.HastaneAdi AS [Hastane Adı], COUNT(d.DoktorID) AS [Toplam Doktor Sayısı]
FROM Hastaneler h
LEFT JOIN Poliklinikler p ON h.HastaneID = p.HastaneID
LEFT JOIN Doktorlar d ON p.PoliklinikID = d.PoliklinikID
GROUP BY h.HastaneAdi;

-- Rapor 9: Between ve Inner Join (30-45 Yaş Arası Doktorlar)
SELECT d.DoktorAdi AS [Doktor Adı], d.DoktorYasi AS [Yaş], d.DoktorUzmanlikAlani AS [Uzmanlık], p.PoliklinikAdi AS [Poliklinik Adı]
FROM Doktorlar d
INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
WHERE d.DoktorYasi BETWEEN 30 AND 45;

-- Rapor 10: Avg (Doktorların Yaş Ortalaması)
SELECT AVG(CAST(DoktorYasi AS FLOAT)) AS [Doktor Yaş Ortalaması] FROM Doktorlar;

