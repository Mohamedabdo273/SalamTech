-- Hospital branches (فروع المستشفى)
-- HealthEntityId = the hospital's HealthEntity. Soft delete via IsActive.
IF OBJECT_ID('dbo.HospitalBranch', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HospitalBranch
    (
        Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HospitalBranch PRIMARY KEY,
        HealthEntityId INT           NOT NULL,
        Name           NVARCHAR(200) NULL,
        NameAr         NVARCHAR(200) NULL,
        CityId         INT           NULL,
        AreaId         INT           NULL,
        Address        NVARCHAR(500) NULL,
        Latitude       NVARCHAR(50)  NULL,
        Longitude      NVARCHAR(50)  NULL,
        Phone          NVARCHAR(50)  NULL,
        IsMain         BIT           NOT NULL CONSTRAINT DF_HospitalBranch_IsMain DEFAULT (0),
        IsActive       BIT           NOT NULL CONSTRAINT DF_HospitalBranch_IsActive DEFAULT (1),
        CreatedDate    DATETIME      NULL,
        CONSTRAINT FK_HospitalBranch_HealthEntity FOREIGN KEY (HealthEntityId) REFERENCES dbo.HealthEntity(Id),
        CONSTRAINT FK_HospitalBranch_City FOREIGN KEY (CityId) REFERENCES dbo.City(Id),
        CONSTRAINT FK_HospitalBranch_Area FOREIGN KEY (AreaId) REFERENCES dbo.Area(Id)
    );

    CREATE INDEX IX_HospitalBranch_HealthEntityId ON dbo.HospitalBranch (HealthEntityId);
END
