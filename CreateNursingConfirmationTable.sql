IF OBJECT_ID(N'[dbo].[NursingConfirmation]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[NursingConfirmation]
    (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [UserId] INT NULL,
        [NursingServiceId] INT NULL,
        [Text] NVARCHAR(500) NULL,
        [FullName] NVARCHAR(150) NULL,
        [GenderId] INT NULL,
        [NumberOfDays] INT NULL,
        [FromDay] DATE NULL,
        [ToDay] DATE NULL,
        [FromHour] TIME(3) NULL,
        [ToHour] TIME(3) NULL,
        [ServiceLevel] NVARCHAR(300) NULL,
        [FeesPerDay] DECIMAL(18,2) NULL,
        [TotalFees] DECIMAL(18,2) NULL,
        [ExtraMedicationAndEquipmentFees] NVARCHAR(MAX) NULL,
        [PayNowUrl] NVARCHAR(1000) NULL,
        [IsPaid] BIT NOT NULL CONSTRAINT [DF_NursingConfirmation_IsPaid] DEFAULT (0),
        [IsShow] BIT NOT NULL CONSTRAINT [DF_NursingConfirmation_IsShow] DEFAULT (1),
        [CreatedDate] DATETIME NULL,
        [Inactive] BIT NOT NULL CONSTRAINT [DF_NursingConfirmation_Inactive] DEFAULT (0),
        [IsDeleted] BIT NOT NULL CONSTRAINT [DF_NursingConfirmation_IsDeleted] DEFAULT (0),
        CONSTRAINT [PK_NursingConfirmation] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    IF OBJECT_ID(N'[dbo].[User]', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE [dbo].[NursingConfirmation] WITH CHECK
            ADD CONSTRAINT [FK_NursingConfirmation_User]
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[User]([Id]);
    END;

    IF OBJECT_ID(N'[dbo].[NursingService]', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE [dbo].[NursingConfirmation] WITH CHECK
            ADD CONSTRAINT [FK_NursingConfirmation_NursingService]
            FOREIGN KEY ([NursingServiceId]) REFERENCES [dbo].[NursingService]([Id]);
    END;

    IF OBJECT_ID(N'[dbo].[Gender]', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE [dbo].[NursingConfirmation] WITH CHECK
            ADD CONSTRAINT [FK_NursingConfirmation_Gender]
            FOREIGN KEY ([GenderId]) REFERENCES [dbo].[Gender]([Id]);
    END;

    CREATE INDEX [IX_NursingConfirmation_UserId] ON [dbo].[NursingConfirmation]([UserId]);
    CREATE INDEX [IX_NursingConfirmation_NursingServiceId] ON [dbo].[NursingConfirmation]([NursingServiceId]);
    CREATE INDEX [IX_NursingConfirmation_GenderId] ON [dbo].[NursingConfirmation]([GenderId]);
END;
GO
