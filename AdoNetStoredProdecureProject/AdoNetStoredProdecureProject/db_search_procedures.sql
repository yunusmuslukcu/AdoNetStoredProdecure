USE HastaneDB;
GO

-- 1. Hastane Arama Prosedürü
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_HastaneAra')
    DROP PROCEDURE sp_HastaneAra;
GO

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

-- 2. Poliklinik Arama Prosedürü
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_PoliklinikAra')
    DROP PROCEDURE sp_PoliklinikAra;
GO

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

-- 3. Doktor Arama Prosedürü
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_DoktorAra')
    DROP PROCEDURE sp_DoktorAra;
GO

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
