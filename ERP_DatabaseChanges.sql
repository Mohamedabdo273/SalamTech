/* =====================================================================
   ERP + Queue — full database schema

   Creates every table/column the ERP and Queue code maps in EF but that
   has no migration: Inventory & suppliers, HR & payroll, accounting,
   price list, patient queue, and the new HealthEntity columns.

   Safe to run more than once: every step checks before it creates.
   Run against the SalamTech database BEFORE using the ERP endpoints.
   ===================================================================== */

SET XACT_ABORT ON;
GO

/* =====================================================================
   0) HealthEntity — queue settings + clinic bio
   ===================================================================== */
IF COL_LENGTH(N'dbo.HealthEntity', N'AvgServiceTimeMinutes') IS NULL
    ALTER TABLE dbo.HealthEntity ADD AvgServiceTimeMinutes INT NULL;
IF COL_LENGTH(N'dbo.HealthEntity', N'QueueGracePeriodMinutes') IS NULL
    ALTER TABLE dbo.HealthEntity ADD QueueGracePeriodMinutes INT NULL;
IF COL_LENGTH(N'dbo.HealthEntity', N'BioEn') IS NULL
    ALTER TABLE dbo.HealthEntity ADD BioEn NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.HealthEntity', N'BioAr') IS NULL
    ALTER TABLE dbo.HealthEntity ADD BioAr NVARCHAR(MAX) NULL;
GO

/* =====================================================================
   1) Inventory & suppliers
   ===================================================================== */
IF OBJECT_ID(N'dbo.Supplier', N'U') IS NULL
CREATE TABLE dbo.Supplier
(
    Id                           INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Supplier PRIMARY KEY,
    DoctorId                     INT            NOT NULL CONSTRAINT FK_Supplier_Doctor REFERENCES dbo.Doctor (Id),
    Name                         NVARCHAR(MAX)  NULL,
    TaxRegistrationNumber        NVARCHAR(MAX)  NULL,
    CommercialRegistrationNumber NVARCHAR(MAX)  NULL,
    ContactPersonName            NVARCHAR(MAX)  NULL,
    Phone                        NVARCHAR(MAX)  NULL,
    Email                        NVARCHAR(MAX)  NULL,
    Address                      NVARCHAR(MAX)  NULL,
    IsActive                     BIT            NOT NULL CONSTRAINT DF_Supplier_IsActive DEFAULT (1),
    CreatedDate                  DATETIME2      NOT NULL CONSTRAINT DF_Supplier_CreatedDate DEFAULT (GETDATE())
);
GO

IF OBJECT_ID(N'dbo.InventoryItem', N'U') IS NULL
CREATE TABLE dbo.InventoryItem
(
    Id               INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_InventoryItem PRIMARY KEY,
    DoctorId         INT            NOT NULL CONSTRAINT FK_InventoryItem_Doctor REFERENCES dbo.Doctor (Id),
    Name             NVARCHAR(MAX)  NULL,
    NameAr           NVARCHAR(MAX)  NULL,
    Unit             NVARCHAR(50)   NULL,
    MinimumThreshold INT            NULL,
    IsActive         BIT            NOT NULL CONSTRAINT DF_InventoryItem_IsActive DEFAULT (1),
    CreatedDate      DATETIME2      NOT NULL CONSTRAINT DF_InventoryItem_CreatedDate DEFAULT (GETDATE())
);
GO

-- Catalog fields (also applied when InventoryItem already existed)
IF COL_LENGTH(N'dbo.InventoryItem', N'Sku') IS NULL
    ALTER TABLE dbo.InventoryItem ADD Sku NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.InventoryItem', N'Category') IS NULL
    ALTER TABLE dbo.InventoryItem ADD Category INT NOT NULL CONSTRAINT DF_InventoryItem_Category DEFAULT (2);   -- 1 Medicines, 2 Medical supplies, 3 Devices & equipment, 4 Lab & tests
IF COL_LENGTH(N'dbo.InventoryItem', N'UnitAr') IS NULL
    ALTER TABLE dbo.InventoryItem ADD UnitAr NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.InventoryItem', N'PurchasePrice') IS NULL
    ALTER TABLE dbo.InventoryItem ADD PurchasePrice DECIMAL(18, 2) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InventoryItem_Doctor_Sku' AND object_id = OBJECT_ID(N'dbo.InventoryItem'))
    CREATE INDEX IX_InventoryItem_Doctor_Sku ON dbo.InventoryItem (DoctorId, Sku);
GO

IF OBJECT_ID(N'dbo.StockBalance', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockBalance
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_StockBalance PRIMARY KEY,
        HealthEntityId  INT            NOT NULL CONSTRAINT FK_StockBalance_HealthEntity REFERENCES dbo.HealthEntity (Id),
        InventoryItemId INT            NOT NULL CONSTRAINT FK_StockBalance_InventoryItem REFERENCES dbo.InventoryItem (Id),
        Quantity        DECIMAL(18, 2) NOT NULL CONSTRAINT DF_StockBalance_Quantity DEFAULT (0),
        LastUpdated     DATETIME2      NOT NULL CONSTRAINT DF_StockBalance_LastUpdated DEFAULT (GETDATE())
    );
    CREATE UNIQUE INDEX UQ_StockBalance_Entity_Item ON dbo.StockBalance (HealthEntityId, InventoryItemId);
END
GO

IF OBJECT_ID(N'dbo.PurchaseOrder', N'U') IS NULL
CREATE TABLE dbo.PurchaseOrder
(
    Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PurchaseOrder PRIMARY KEY,
    SupplierId      INT            NOT NULL CONSTRAINT FK_PurchaseOrder_Supplier REFERENCES dbo.Supplier (Id),
    HealthEntityId  INT            NOT NULL CONSTRAINT FK_PurchaseOrder_HealthEntity REFERENCES dbo.HealthEntity (Id),
    OrderDate       DATETIME2      NOT NULL,
    Status          INT            NOT NULL,
    CreatedByUserId INT            NULL CONSTRAINT FK_PurchaseOrder_User REFERENCES dbo.[User] (Id),
    Notes           NVARCHAR(MAX)  NULL,
    CreatedDate     DATETIME2      NOT NULL CONSTRAINT DF_PurchaseOrder_CreatedDate DEFAULT (GETDATE())
);
GO

IF OBJECT_ID(N'dbo.PurchaseOrderItem', N'U') IS NULL
CREATE TABLE dbo.PurchaseOrderItem
(
    Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PurchaseOrderItem PRIMARY KEY,
    PurchaseOrderId INT            NOT NULL CONSTRAINT FK_PurchaseOrderItem_PurchaseOrder REFERENCES dbo.PurchaseOrder (Id),
    InventoryItemId INT            NOT NULL CONSTRAINT FK_PurchaseOrderItem_InventoryItem REFERENCES dbo.InventoryItem (Id),
    Quantity        DECIMAL(18, 2) NOT NULL,
    UnitPrice       DECIMAL(18, 2) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.StockMovement', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovement
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_StockMovement PRIMARY KEY,
        HealthEntityId  INT            NOT NULL CONSTRAINT FK_StockMovement_HealthEntity REFERENCES dbo.HealthEntity (Id),
        InventoryItemId INT            NOT NULL CONSTRAINT FK_StockMovement_InventoryItem REFERENCES dbo.InventoryItem (Id),
        MovementType    INT            NOT NULL,   -- 1 In, 2 Out, 3 Adjustment
        Quantity        DECIMAL(18, 2) NOT NULL,
        ReferenceType   NVARCHAR(MAX)  NULL,
        ReferenceId     INT            NULL,
        MovementDate    DATETIME2      NOT NULL,
        Notes           NVARCHAR(MAX)  NULL
    );
    CREATE INDEX IX_StockMovement_Entity_Item ON dbo.StockMovement (HealthEntityId, InventoryItemId, MovementDate);
END
GO

-- Dispensing to patients (also applied when StockMovement already existed)
IF COL_LENGTH(N'dbo.StockMovement', N'PatientId') IS NULL
    ALTER TABLE dbo.StockMovement ADD PatientId INT NULL;
IF COL_LENGTH(N'dbo.StockMovement', N'PatientName') IS NULL
    ALTER TABLE dbo.StockMovement ADD PatientName NVARCHAR(200) NULL;   -- walk-in patients without an account
IF COL_LENGTH(N'dbo.StockMovement', N'CreatedByUserId') IS NULL
    ALTER TABLE dbo.StockMovement ADD CreatedByUserId INT NULL;
IF COL_LENGTH(N'dbo.StockMovement', N'PrescriptionNumber') IS NULL
    ALTER TABLE dbo.StockMovement ADD PrescriptionNumber NVARCHAR(100) NULL;    -- رقم الروشتة
IF COL_LENGTH(N'dbo.StockMovement', N'AdjustmentReason') IS NULL
    ALTER TABLE dbo.StockMovement ADD AdjustmentReason INT NULL;             -- 1 periodic count, 2 damaged, 3 expired, 4 entry correction
GO

IF OBJECT_ID(N'dbo.FK_StockMovement_Patient', N'F') IS NULL
    ALTER TABLE dbo.StockMovement ADD CONSTRAINT FK_StockMovement_Patient FOREIGN KEY (PatientId) REFERENCES dbo.Patient (Id);
IF OBJECT_ID(N'dbo.FK_StockMovement_User', N'F') IS NULL
    ALTER TABLE dbo.StockMovement ADD CONSTRAINT FK_StockMovement_User FOREIGN KEY (CreatedByUserId) REFERENCES dbo.[User] (Id);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StockMovement_Patient' AND object_id = OBJECT_ID(N'dbo.StockMovement'))
    CREATE INDEX IX_StockMovement_Patient ON dbo.StockMovement (PatientId);
GO

IF OBJECT_ID(N'dbo.SupplierInvoice', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupplierInvoice
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SupplierInvoice PRIMARY KEY,
        SupplierId      INT            NOT NULL CONSTRAINT FK_SupplierInvoice_Supplier REFERENCES dbo.Supplier (Id),
        PurchaseOrderId INT            NULL CONSTRAINT FK_SupplierInvoice_PurchaseOrder REFERENCES dbo.PurchaseOrder (Id),
        TotalAmount     DECIMAL(18, 2) NOT NULL,
        InvoiceDate     DATETIME2      NOT NULL,
        DueDate         DATETIME2      NULL,
        Status          INT            NOT NULL,   -- 1 Unpaid, 2 PartiallyPaid, 3 Paid
        CreatedDate     DATETIME2      NOT NULL CONSTRAINT DF_SupplierInvoice_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_SupplierInvoice_Supplier ON dbo.SupplierInvoice (SupplierId, Status);
END
GO

IF OBJECT_ID(N'dbo.SupplierPayment', N'U') IS NULL
CREATE TABLE dbo.SupplierPayment
(
    Id                INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SupplierPayment PRIMARY KEY,
    SupplierInvoiceId INT            NOT NULL CONSTRAINT FK_SupplierPayment_SupplierInvoice REFERENCES dbo.SupplierInvoice (Id),
    Amount            DECIMAL(18, 2) NOT NULL,
    PaymentDate       DATETIME2      NOT NULL,
    PaymentMethod     NVARCHAR(50)   NULL,   -- BankTransfer, Cash, Cheque
    Notes             NVARCHAR(MAX)  NULL
);
GO

-- Payment reference + who paid (also applied when SupplierPayment already existed)
IF COL_LENGTH(N'dbo.SupplierPayment', N'ReferenceNumber') IS NULL
    ALTER TABLE dbo.SupplierPayment ADD ReferenceNumber NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.SupplierPayment', N'CreatedByUserId') IS NULL
    ALTER TABLE dbo.SupplierPayment ADD CreatedByUserId INT NULL;
GO

/* =====================================================================
   2) HR & payroll
   ===================================================================== */
IF OBJECT_ID(N'dbo.Employee', N'U') IS NULL
CREATE TABLE dbo.Employee
(
    Id             INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Employee PRIMARY KEY,
    HealthEntityId INT            NOT NULL CONSTRAINT FK_Employee_HealthEntity REFERENCES dbo.HealthEntity (Id),
    UserId         INT            NULL CONSTRAINT FK_Employee_User REFERENCES dbo.[User] (Id),
    FullName       NVARCHAR(MAX)  NULL,
    FullNameAr     NVARCHAR(MAX)  NULL,
    JobTitle       NVARCHAR(MAX)  NULL,
    Phone          NVARCHAR(MAX)  NULL,
    BaseSalary     DECIMAL(18, 2) NOT NULL,
    HireDate       DATETIME2      NULL,
    IsActive       BIT            NOT NULL CONSTRAINT DF_Employee_IsActive DEFAULT (1),
    CreatedDate    DATETIME2      NOT NULL CONSTRAINT DF_Employee_CreatedDate DEFAULT (GETDATE())
);
GO

IF OBJECT_ID(N'dbo.Attendance', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Attendance
    (
        Id             INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Attendance PRIMARY KEY,
        EmployeeId     INT       NOT NULL CONSTRAINT FK_Attendance_Employee REFERENCES dbo.Employee (Id),
        AttendanceDate DATETIME2 NOT NULL,
        CheckInTime    DATETIME2 NULL,
        CheckOutTime   DATETIME2 NULL,
        CreatedDate    DATETIME2 NOT NULL CONSTRAINT DF_Attendance_CreatedDate DEFAULT (GETDATE())
    );
    CREATE UNIQUE INDEX UQ_Attendance_Employee_Date ON dbo.Attendance (EmployeeId, AttendanceDate);
END
GO

IF OBJECT_ID(N'dbo.LeaveRequest', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LeaveRequest
    (
        Id               INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_LeaveRequest PRIMARY KEY,
        EmployeeId       INT            NOT NULL CONSTRAINT FK_LeaveRequest_Employee REFERENCES dbo.Employee (Id),
        FromDate         DATETIME2      NOT NULL,
        ToDate           DATETIME2      NOT NULL,
        Reason           NVARCHAR(MAX)  NULL,
        Status           INT            NOT NULL,
        RequestedDate    DATETIME2      NOT NULL CONSTRAINT DF_LeaveRequest_RequestedDate DEFAULT (GETDATE()),
        ReviewedByUserId INT            NULL CONSTRAINT FK_LeaveRequest_User REFERENCES dbo.[User] (Id),
        ReviewNote       NVARCHAR(MAX)  NULL,
        ReviewedDate     DATETIME2      NULL
    );
    CREATE INDEX IX_LeaveRequest_Employee_Status ON dbo.LeaveRequest (EmployeeId, Status);
END
GO

IF OBJECT_ID(N'dbo.PayrollSlip', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PayrollSlip
    (
        Id                  INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PayrollSlip PRIMARY KEY,
        EmployeeId          INT            NOT NULL CONSTRAINT FK_PayrollSlip_Employee REFERENCES dbo.Employee (Id),
        Month               INT            NOT NULL,
        Year                INT            NOT NULL,
        BaseSalary          DECIMAL(18, 2) NOT NULL,
        WorkingDays         INT            NOT NULL,
        AbsentDays          INT            NOT NULL,
        AutoDeductionAmount DECIMAL(18, 2) NOT NULL,
        ExtraDeductions     DECIMAL(18, 2) NOT NULL,
        NetSalary           DECIMAL(18, 2) NOT NULL,
        Status              INT            NOT NULL,
        GeneratedDate       DATETIME2      NOT NULL CONSTRAINT DF_PayrollSlip_GeneratedDate DEFAULT (GETDATE()),
        PaidDate            DATETIME2      NULL
    );
    CREATE UNIQUE INDEX UQ_PayrollSlip_Employee_Month_Year ON dbo.PayrollSlip (EmployeeId, Year, Month);
END
GO

/* =====================================================================
   3) Accounting
   ===================================================================== */
IF OBJECT_ID(N'dbo.ExpenseTransaction', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpenseTransaction
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ExpenseTransaction PRIMARY KEY,
        HealthEntityId  INT            NOT NULL CONSTRAINT FK_ExpenseTransaction_HealthEntity REFERENCES dbo.HealthEntity (Id),
        Category        NVARCHAR(MAX)  NULL,
        Amount          DECIMAL(18, 2) NOT NULL,
        ExpenseDate     DATETIME2      NOT NULL,
        Description     NVARCHAR(MAX)  NULL,
        CreatedByUserId INT            NULL CONSTRAINT FK_ExpenseTransaction_User REFERENCES dbo.[User] (Id),
        CreatedDate     DATETIME2      NOT NULL CONSTRAINT DF_ExpenseTransaction_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_ExpenseTransaction_Entity_Date ON dbo.ExpenseTransaction (HealthEntityId, ExpenseDate);
END
GO

/* =====================================================================
   4) Price list (لائحة أسعار الكشوفات والتدخلات الجراحية)
      Category: 1 Consultation, 2 Minor procedures, 3 Radiology & ultrasound,
                4 Pain management & injections, 99 Other.
      HealthEntityId NULL = applies to all of the doctor's clinics.
   ===================================================================== */
IF OBJECT_ID(N'dbo.ClinicServicePrice', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClinicServicePrice
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ClinicServicePrice PRIMARY KEY,
        DoctorId        INT            NOT NULL CONSTRAINT FK_ClinicServicePrice_Doctor REFERENCES dbo.Doctor (Id),
        HealthEntityId  INT            NULL CONSTRAINT FK_ClinicServicePrice_HealthEntity REFERENCES dbo.HealthEntity (Id),
        Category        INT            NOT NULL,
        Name            NVARCHAR(300)  NULL,
        NameAr          NVARCHAR(300)  NULL,
        Description     NVARCHAR(1000) NULL,
        DescriptionAr   NVARCHAR(1000) NULL,
        DurationMinutes INT            NULL,
        Price           DECIMAL(18, 2) NOT NULL,
        SortOrder       INT            NOT NULL CONSTRAINT DF_ClinicServicePrice_SortOrder DEFAULT (0),
        IsActive        BIT            NOT NULL CONSTRAINT DF_ClinicServicePrice_IsActive DEFAULT (1),
        CreatedByUserId INT            NULL,
        CreatedDate     DATETIME2      NOT NULL CONSTRAINT DF_ClinicServicePrice_CreatedDate DEFAULT (GETDATE()),
        UpdatedDate     DATETIME2      NULL,

        CONSTRAINT CK_ClinicServicePrice_Name CHECK (Name IS NOT NULL OR NameAr IS NOT NULL),
        CONSTRAINT CK_ClinicServicePrice_Price CHECK (Price >= 0)
    );
    CREATE INDEX IX_ClinicServicePrice_Doctor_Entity ON dbo.ClinicServicePrice (DoctorId, HealthEntityId, IsActive);
END
GO

/* =====================================================================
   5) Patient queue
   ===================================================================== */
IF OBJECT_ID(N'dbo.PatientQueueTicket', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PatientQueueTicket
    (
        Id                   INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PatientQueueTicket PRIMARY KEY,
        HealthEntityId       INT            NOT NULL CONSTRAINT FK_PatientQueueTicket_HealthEntity REFERENCES dbo.HealthEntity (Id),
        HospitalDepartmentId INT            NULL,
        HealthEntityDoctorId INT            NULL CONSTRAINT FK_PatientQueueTicket_HealthEntityDoctor REFERENCES dbo.HealthEntityDoctor (Id),
        PatientId            INT            NOT NULL CONSTRAINT FK_PatientQueueTicket_Patient REFERENCES dbo.Patient (Id),
        PatientAppointmentId INT            NULL CONSTRAINT FK_PatientQueueTicket_PatientAppointment REFERENCES dbo.PatientAppointment (Id),
        QueueDate            DATETIME2      NOT NULL,
        SlotTime             DATETIME2      NOT NULL,
        QueuePosition        DECIMAL(18, 4) NOT NULL,
        Status               INT            NOT NULL,
        IsWalkIn             BIT            NOT NULL CONSTRAINT DF_PatientQueueTicket_IsWalkIn DEFAULT (0),
        CheckInTime          DATETIME2      NULL,
        ServiceStartTime     DATETIME2      NULL,
        ServiceEndTime       DATETIME2      NULL,
        CancelReason         NVARCHAR(MAX)  NULL,
        CreatedDate          DATETIME2      NOT NULL CONSTRAINT DF_PatientQueueTicket_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_PatientQueueTicket_Queue ON dbo.PatientQueueTicket (HealthEntityId, HealthEntityDoctorId, QueueDate, QueuePosition);
END
GO

-- The model maps HospitalDepartment (singular); add the FK only if that table exists
IF OBJECT_ID(N'dbo.HospitalDepartment', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.FK_PatientQueueTicket_HospitalDepartment', N'F') IS NULL
    ALTER TABLE dbo.PatientQueueTicket ADD CONSTRAINT FK_PatientQueueTicket_HospitalDepartment
        FOREIGN KEY (HospitalDepartmentId) REFERENCES dbo.HospitalDepartment (Id);
GO

/* =====================================================================
   Verify — every row should say OK
   ===================================================================== */
SELECT t.TableName,
       CASE WHEN OBJECT_ID(N'dbo.' + t.TableName, N'U') IS NULL THEN 'MISSING' ELSE 'OK' END AS Result
FROM (VALUES (N'Supplier'), (N'InventoryItem'), (N'StockBalance'), (N'PurchaseOrder'), (N'PurchaseOrderItem'),
             (N'StockMovement'), (N'SupplierInvoice'), (N'SupplierPayment'), (N'Employee'), (N'Attendance'),
             (N'LeaveRequest'), (N'PayrollSlip'), (N'ExpenseTransaction'), (N'ClinicServicePrice'),
             (N'PatientQueueTicket')) AS t (TableName)
UNION ALL
SELECT c.ColumnName,
       CASE WHEN COL_LENGTH(c.TableName, c.ColumnName) IS NULL THEN 'MISSING' ELSE 'OK' END
FROM (VALUES (N'dbo.HealthEntity', N'AvgServiceTimeMinutes'), (N'dbo.HealthEntity', N'QueueGracePeriodMinutes'),
             (N'dbo.HealthEntity', N'BioEn'), (N'dbo.HealthEntity', N'BioAr'),
             (N'dbo.StockMovement', N'PatientId'), (N'dbo.StockMovement', N'PatientName'),
             (N'dbo.StockMovement', N'CreatedByUserId'), (N'dbo.StockMovement', N'PrescriptionNumber'),
             (N'dbo.StockMovement', N'AdjustmentReason'),
             (N'dbo.InventoryItem', N'Sku'), (N'dbo.InventoryItem', N'Category'),
             (N'dbo.InventoryItem', N'UnitAr'), (N'dbo.InventoryItem', N'PurchasePrice'),
             (N'dbo.SupplierPayment', N'ReferenceNumber'), (N'dbo.SupplierPayment', N'CreatedByUserId')) AS c (TableName, ColumnName);
GO
