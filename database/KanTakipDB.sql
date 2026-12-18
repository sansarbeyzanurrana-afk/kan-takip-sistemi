-- Kan Takip Sistemi - örnek veritabanı şeması
-- Not: Sütunlar uygulama kodundaki sorgulara göre hazırlanmıştır;
-- mevcut veritabanınızla farklılık varsa kendi tablolarınızı esas alın.

CREATE DATABASE KanTakipDB;
GO
USE KanTakipDB;
GO

CREATE TABLE donor (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Ad        NVARCHAR(50)  NOT NULL,
    Soyad     NVARCHAR(50)  NOT NULL,
    KanGrubu  NVARCHAR(5)   NOT NULL,
    Telefon   NVARCHAR(20)  NULL,
    Sehir     NVARCHAR(50)  NULL
);

CREATE TABLE Hastalar (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Ad           NVARCHAR(50)  NOT NULL,
    Soyad        NVARCHAR(50)  NOT NULL,
    TC           CHAR(11)      NULL,
    Telefon      NVARCHAR(20)  NULL,
    DogumTarihi  DATE          NULL,
    KanGrubu     NVARCHAR(5)   NOT NULL,
    Adres        NVARCHAR(250) NULL
);

CREATE TABLE Kisiler (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Ad        NVARCHAR(50) NOT NULL,
    Soyad     NVARCHAR(50) NOT NULL,
    KanGrubu  NVARCHAR(5)  NULL
);
GO
