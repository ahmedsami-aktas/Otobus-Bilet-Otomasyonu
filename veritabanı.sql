DROP DATABASE IF EXISTS OtobusBiletDB;
CREATE DATABASE OtobusBiletDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE OtobusBiletDB;

CREATE TABLE Seferler (
    SeferID INT AUTO_INCREMENT PRIMARY KEY,
    KalkisVaris VARCHAR(100) NOT NULL,
    Saat VARCHAR(10) NOT NULL,
    Fiyat DECIMAL(10, 2) DEFAULT 0.00
) ENGINE=InnoDB;

-- 3. Yolcular Tablosu (Ana Tablo - 2)
CREATE TABLE Yolcular (
    YolcuID INT AUTO_INCREMENT PRIMARY KEY,
    AdSoyad VARCHAR(100) NOT NULL,
    TCNo VARCHAR(11) NOT NULL,
    Cinsiyet VARCHAR(10) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE Biletler (
    BiletID INT AUTO_INCREMENT PRIMARY KEY,
    SeferID INT NOT NULL,
    YolcuID INT NOT NULL,
    KoltukNo INT NOT NULL,
    
    CONSTRAINT fk_sefer FOREIGN KEY (SeferID) REFERENCES Seferler(SeferID) ON DELETE CASCADE,
    CONSTRAINT fk_yolcu FOREIGN KEY (YolcuID) REFERENCES Yolcular(YolcuID) ON DELETE CASCADE
) ENGINE=InnoDB;

INSERT INTO Seferler (KalkisVaris, Saat, Fiyat) VALUES 
('İstanbul -> Ankara', '09:00', 500.00),
('Ankara -> İzmir', '13:00', 600.00),
('Antalya -> İstanbul', '22:00', 750.00);
