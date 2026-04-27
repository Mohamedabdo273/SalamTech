-- Create MonitoringDeviceLevel Table
CREATE TABLE [dbo].[MonitoringDeviceLevel]
(
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(MAX) NOT NULL,
    [NameEn] NVARCHAR(MAX) NOT NULL,
    [Image] NVARCHAR(MAX),
    [Fees] DECIMAL(18,2) NOT NULL
);

-- Create MonitoringDevice Table
CREATE TABLE [dbo].[MonitoringDevice]
(
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(MAX) NOT NULL,
    [NameAr] NVARCHAR(MAX),
    [Image] NVARCHAR(MAX),
    [Price] DECIMAL(18,2) NOT NULL,
    [MonitoringDeviceLevelId] INT NOT NULL,
    CONSTRAINT [FK_MonitoringDevice_MonitoringDeviceLevel] 
        FOREIGN KEY ([MonitoringDeviceLevelId]) 
        REFERENCES [dbo].[MonitoringDeviceLevel]([Id]) ON DELETE CASCADE
);

-- Create MonitoringDeviceRequest Table
CREATE TABLE [dbo].[MonitoringDeviceRequest]
(
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Text] NVARCHAR(MAX),
    [FullName] NVARCHAR(MAX),
    [MobileNumber] NVARCHAR(20),
    [BuildingNumber] NVARCHAR(MAX),
    [StreetName] NVARCHAR(MAX),
    [FloorNumber] NVARCHAR(MAX),
    [ApartmentNumber] NVARCHAR(MAX),
    [City] NVARCHAR(MAX),
    [Area] NVARCHAR(MAX),
    [NumberOfDays] INT,
    [FromDate] NVARCHAR(MAX),
    [ToDate] NVARCHAR(MAX),
    [Hours] NVARCHAR(MAX),
    [FromTime] NVARCHAR(MAX),
    [ToTime] NVARCHAR(MAX),
    [UserId] INT NOT NULL,
    [MonitoringDeviceId] INT NOT NULL,
    CONSTRAINT [FK_MonitoringDeviceRequest_MonitoringDevice] 
        FOREIGN KEY ([MonitoringDeviceId]) 
        REFERENCES [dbo].[MonitoringDevice]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MonitoringDeviceRequest_User] 
        FOREIGN KEY ([UserId]) 
        REFERENCES [dbo].[User]([Id]) ON DELETE CASCADE
);

-- Create Index on MonitoringDeviceRequest.MonitoringDeviceId
CREATE INDEX [IX_MonitoringDeviceRequest_MonitoringDeviceId] 
    ON [dbo].[MonitoringDeviceRequest]([MonitoringDeviceId]);

-- Create Index on MonitoringDeviceRequest.UserId
CREATE INDEX [IX_MonitoringDeviceRequest_UserId] 
    ON [dbo].[MonitoringDeviceRequest]([UserId]);

-- Create Index on MonitoringDevice.MonitoringDeviceLevelId
CREATE INDEX [IX_MonitoringDevice_MonitoringDeviceLevelId] 
    ON [dbo].[MonitoringDevice]([MonitoringDeviceLevelId]);
