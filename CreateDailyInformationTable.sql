IF OBJECT_ID(N'[dbo].[DailyInformation]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DailyInformation]
    (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Name] NVARCHAR(MAX) NOT NULL,
        [NameAr] NVARCHAR(MAX) NULL,
        [Image] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_DailyInformation] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END;
GO
