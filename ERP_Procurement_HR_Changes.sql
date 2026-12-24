/* =====================================================================
   ERP — purchasing cycle, goods receipts, cash receipts, hiring register
   and social insurance.

   Run AFTER ERP_DatabaseChanges.sql. Safe to run more than once: every
   step checks before it creates.

   Adds:
     - InventoryItem: ReorderLevel (حد الشراء), ReorderQuantity
     - PurchaseRequest / PurchaseRequestItem      (طلب الشراء / RFQ)
     - SupplierQuotation / SupplierQuotationItem  (عروض الأسعار)
     - PurchaseOrder: PurchaseRequestId, SupplierQuotationId
     - PurchaseOrderItem: ReceivedQuantity (partial receipts)
     - GoodsReceipt / GoodsReceiptItem            (إذن استلام)
     - StockMovement / SupplierInvoice: GoodsReceiptId
     - CashReceipt                                 (إذن استلام نقدية)
     - ExpenseTransaction: ReceiptNumber, PaymentMethod
     - Employee: hiring-register and social-insurance fields
     - PayrollSlip: InsuranceEmployeeShare, InsuranceEmployerShare
   ===================================================================== */

SET XACT_ABORT ON;
GO

/* =====================================================================
   1) Catalog — purchase (reorder) level
   ===================================================================== */
IF COL_LENGTH(N'dbo.InventoryItem', N'ReorderLevel') IS NULL
    ALTER TABLE dbo.InventoryItem ADD ReorderLevel INT NULL;
IF COL_LENGTH(N'dbo.InventoryItem', N'ReorderQuantity') IS NULL
    ALTER TABLE dbo.InventoryItem ADD ReorderQuantity DECIMAL(18, 2) NULL;
GO

/* =====================================================================
   2) Purchase requests (طلبات الشراء) and supplier quotations
   ===================================================================== */
IF OBJECT_ID(N'dbo.PurchaseRequest', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseRequest
    (
        Id                INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PurchaseRequest PRIMARY KEY,
        HealthEntityId    INT            NOT NULL CONSTRAINT FK_PurchaseRequest_HealthEntity REFERENCES dbo.HealthEntity (Id),
        RequestDate       DATETIME2      NOT NULL,
        RequiredDate      DATETIME2      NULL,
        Status            INT            NOT NULL,   -- 1 Pending, 2 Approved, 3 Rejected, 4 Ordered, 5 Cancelled
        RequestedByUserId INT            NULL CONSTRAINT FK_PurchaseRequest_RequestedBy REFERENCES dbo.[User] (Id),
        ReviewedByUserId  INT            NULL CONSTRAINT FK_PurchaseRequest_ReviewedBy REFERENCES dbo.[User] (Id),
        ReviewedDate      DATETIME2      NULL,
        ReviewNote        NVARCHAR(MAX)  NULL,
        QuotationDueDate  DATETIME2      NULL,
        Notes             NVARCHAR(MAX)  NULL,
        CreatedDate       DATETIME2      NOT NULL CONSTRAINT DF_PurchaseRequest_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_PurchaseRequest_Entity_Status ON dbo.PurchaseRequest (HealthEntityId, Status);
END
GO

IF OBJECT_ID(N'dbo.PurchaseRequestItem', N'U') IS NULL
CREATE TABLE dbo.PurchaseRequestItem
(
    Id                INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PurchaseRequestItem PRIMARY KEY,
    PurchaseRequestId INT            NOT NULL CONSTRAINT FK_PurchaseRequestItem_PurchaseRequest REFERENCES dbo.PurchaseRequest (Id),
    InventoryItemId   INT            NOT NULL CONSTRAINT FK_PurchaseRequestItem_InventoryItem REFERENCES dbo.InventoryItem (Id),
    Quantity          DECIMAL(18, 2) NOT NULL,
    Notes             NVARCHAR(MAX)  NULL
);
GO

IF OBJECT_ID(N'dbo.SupplierQuotation', N'U') IS NULL
CREATE TABLE dbo.SupplierQuotation
(
    Id                INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SupplierQuotation PRIMARY KEY,
    PurchaseRequestId INT            NOT NULL CONSTRAINT FK_SupplierQuotation_PurchaseRequest REFERENCES dbo.PurchaseRequest (Id),
    SupplierId        INT            NOT NULL CONSTRAINT FK_SupplierQuotation_Supplier REFERENCES dbo.Supplier (Id),
    QuotationDate     DATETIME2      NOT NULL,
    ValidUntil        DATETIME2      NULL,
    SupplierReference NVARCHAR(100)  NULL,
    DeliveryDays      INT            NULL,
    Status            INT            NOT NULL,   -- 1 Submitted, 2 Accepted, 3 Rejected
    Notes             NVARCHAR(MAX)  NULL,
    CreatedByUserId   INT            NULL CONSTRAINT FK_SupplierQuotation_User REFERENCES dbo.[User] (Id),
    CreatedDate       DATETIME2      NOT NULL CONSTRAINT DF_SupplierQuotation_CreatedDate DEFAULT (GETDATE())
);
GO

IF OBJECT_ID(N'dbo.SupplierQuotationItem', N'U') IS NULL
CREATE TABLE dbo.SupplierQuotationItem
(
    Id                  INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SupplierQuotationItem PRIMARY KEY,
    SupplierQuotationId INT            NOT NULL CONSTRAINT FK_SupplierQuotationItem_SupplierQuotation REFERENCES dbo.SupplierQuotation (Id),
    InventoryItemId     INT            NOT NULL CONSTRAINT FK_SupplierQuotationItem_InventoryItem REFERENCES dbo.InventoryItem (Id),
    Quantity            DECIMAL(18, 2) NOT NULL,
    UnitPrice           DECIMAL(18, 2) NOT NULL
);
GO

/* =====================================================================
   3) Purchase orders — link to request/quotation, partial receipts
   ===================================================================== */
IF COL_LENGTH(N'dbo.PurchaseOrder', N'PurchaseRequestId') IS NULL
    ALTER TABLE dbo.PurchaseOrder ADD PurchaseRequestId INT NULL
        CONSTRAINT FK_PurchaseOrder_PurchaseRequest REFERENCES dbo.PurchaseRequest (Id);
IF COL_LENGTH(N'dbo.PurchaseOrder', N'SupplierQuotationId') IS NULL
    ALTER TABLE dbo.PurchaseOrder ADD SupplierQuotationId INT NULL
        CONSTRAINT FK_PurchaseOrder_SupplierQuotation REFERENCES dbo.SupplierQuotation (Id);
GO

IF COL_LENGTH(N'dbo.PurchaseOrderItem', N'ReceivedQuantity') IS NULL
BEGIN
    ALTER TABLE dbo.PurchaseOrderItem ADD ReceivedQuantity DECIMAL(18, 2) NOT NULL
        CONSTRAINT DF_PurchaseOrderItem_ReceivedQuantity DEFAULT (0);
END
GO

-- Orders already received before this change were received in full
UPDATE l SET ReceivedQuantity = l.Quantity
FROM dbo.PurchaseOrderItem l
JOIN dbo.PurchaseOrder o ON o.Id = l.PurchaseOrderId
WHERE o.Status = 2 AND l.ReceivedQuantity = 0;
GO

/* =====================================================================
   4) Goods receipts (إذن استلام)
   ===================================================================== */
IF OBJECT_ID(N'dbo.GoodsReceipt', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GoodsReceipt
    (
        Id                     INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_GoodsReceipt PRIMARY KEY,
        PurchaseOrderId        INT            NOT NULL CONSTRAINT FK_GoodsReceipt_PurchaseOrder REFERENCES dbo.PurchaseOrder (Id),
        HealthEntityId         INT            NOT NULL CONSTRAINT FK_GoodsReceipt_HealthEntity REFERENCES dbo.HealthEntity (Id),
        ReceiptDate            DATETIME2      NOT NULL,
        SupplierDeliveryNumber NVARCHAR(100)  NULL,
        ReceivedByUserId       INT            NULL CONSTRAINT FK_GoodsReceipt_User REFERENCES dbo.[User] (Id),
        Notes                  NVARCHAR(MAX)  NULL,
        CreatedDate            DATETIME2      NOT NULL CONSTRAINT DF_GoodsReceipt_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_GoodsReceipt_PurchaseOrder ON dbo.GoodsReceipt (PurchaseOrderId);
END
GO

IF OBJECT_ID(N'dbo.GoodsReceiptItem', N'U') IS NULL
CREATE TABLE dbo.GoodsReceiptItem
(
    Id                  INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_GoodsReceiptItem PRIMARY KEY,
    GoodsReceiptId      INT            NOT NULL CONSTRAINT FK_GoodsReceiptItem_GoodsReceipt REFERENCES dbo.GoodsReceipt (Id),
    PurchaseOrderItemId INT            NOT NULL CONSTRAINT FK_GoodsReceiptItem_PurchaseOrderItem REFERENCES dbo.PurchaseOrderItem (Id),
    InventoryItemId     INT            NOT NULL CONSTRAINT FK_GoodsReceiptItem_InventoryItem REFERENCES dbo.InventoryItem (Id),
    Quantity            DECIMAL(18, 2) NOT NULL,
    UnitPrice           DECIMAL(18, 2) NOT NULL,
    BatchNumber         NVARCHAR(100)  NULL,
    ExpiryDate          DATETIME2      NULL
);
GO

IF COL_LENGTH(N'dbo.StockMovement', N'GoodsReceiptId') IS NULL
    ALTER TABLE dbo.StockMovement ADD GoodsReceiptId INT NULL
        CONSTRAINT FK_StockMovement_GoodsReceipt REFERENCES dbo.GoodsReceipt (Id);
IF COL_LENGTH(N'dbo.SupplierInvoice', N'GoodsReceiptId') IS NULL
    ALTER TABLE dbo.SupplierInvoice ADD GoodsReceiptId INT NULL
        CONSTRAINT FK_SupplierInvoice_GoodsReceipt REFERENCES dbo.GoodsReceipt (Id);
GO

/* =====================================================================
   5) Cash receipts (إذن استلام نقدية) and expense voucher numbers
   ===================================================================== */
IF OBJECT_ID(N'dbo.CashReceipt', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashReceipt
    (
        Id              INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_CashReceipt PRIMARY KEY,
        HealthEntityId  INT            NOT NULL CONSTRAINT FK_CashReceipt_HealthEntity REFERENCES dbo.HealthEntity (Id),
        ReceiptNumber   NVARCHAR(100)  NULL,
        ReceiptDate     DATETIME2      NOT NULL,
        Category        NVARCHAR(MAX)  NULL,      -- البند
        Amount          DECIMAL(18, 2) NOT NULL,
        ReceivedFrom    NVARCHAR(MAX)  NULL,
        PaymentMethod   NVARCHAR(50)   NULL,      -- BankTransfer, Cash, Cheque
        Description     NVARCHAR(MAX)  NULL,
        CreatedByUserId INT            NULL CONSTRAINT FK_CashReceipt_User REFERENCES dbo.[User] (Id),
        CreatedDate     DATETIME2      NOT NULL CONSTRAINT DF_CashReceipt_CreatedDate DEFAULT (GETDATE())
    );
    CREATE INDEX IX_CashReceipt_Entity_Date ON dbo.CashReceipt (HealthEntityId, ReceiptDate);
END
GO

IF COL_LENGTH(N'dbo.ExpenseTransaction', N'ReceiptNumber') IS NULL
    ALTER TABLE dbo.ExpenseTransaction ADD ReceiptNumber NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.ExpenseTransaction', N'PaymentMethod') IS NULL
    ALTER TABLE dbo.ExpenseTransaction ADD PaymentMethod NVARCHAR(50) NULL;
GO

/* =====================================================================
   6) Hiring register (دفتر التعيين) and social insurance
   ===================================================================== */
IF COL_LENGTH(N'dbo.Employee', N'EmployeeCode') IS NULL
    ALTER TABLE dbo.Employee ADD EmployeeCode NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.Employee', N'NationalId') IS NULL
    ALTER TABLE dbo.Employee ADD NationalId NVARCHAR(20) NULL;
IF COL_LENGTH(N'dbo.Employee', N'BirthDate') IS NULL
    ALTER TABLE dbo.Employee ADD BirthDate DATETIME2 NULL;
IF COL_LENGTH(N'dbo.Employee', N'Gender') IS NULL
    ALTER TABLE dbo.Employee ADD Gender INT NULL;                 -- 1 Male, 2 Female
IF COL_LENGTH(N'dbo.Employee', N'Address') IS NULL
    ALTER TABLE dbo.Employee ADD Address NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.Employee', N'Qualification') IS NULL
    ALTER TABLE dbo.Employee ADD Qualification NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.Employee', N'ContractType') IS NULL
    ALTER TABLE dbo.Employee ADD ContractType INT NULL;           -- 1 Permanent, 2 Fixed term, 3 Part time, 4 Probation
IF COL_LENGTH(N'dbo.Employee', N'ContractEndDate') IS NULL
    ALTER TABLE dbo.Employee ADD ContractEndDate DATETIME2 NULL;
IF COL_LENGTH(N'dbo.Employee', N'TerminationDate') IS NULL
    ALTER TABLE dbo.Employee ADD TerminationDate DATETIME2 NULL;
IF COL_LENGTH(N'dbo.Employee', N'TerminationReason') IS NULL
    ALTER TABLE dbo.Employee ADD TerminationReason NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'dbo.Employee', N'IsInsured') IS NULL
    ALTER TABLE dbo.Employee ADD IsInsured BIT NOT NULL CONSTRAINT DF_Employee_IsInsured DEFAULT (0);
IF COL_LENGTH(N'dbo.Employee', N'InsuranceNumber') IS NULL
    ALTER TABLE dbo.Employee ADD InsuranceNumber NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.Employee', N'InsuranceSalary') IS NULL
    ALTER TABLE dbo.Employee ADD InsuranceSalary DECIMAL(18, 2) NULL;
IF COL_LENGTH(N'dbo.Employee', N'InsuranceStartDate') IS NULL
    ALTER TABLE dbo.Employee ADD InsuranceStartDate DATETIME2 NULL;
GO

IF COL_LENGTH(N'dbo.PayrollSlip', N'InsuranceEmployeeShare') IS NULL
    ALTER TABLE dbo.PayrollSlip ADD InsuranceEmployeeShare DECIMAL(18, 2) NOT NULL
        CONSTRAINT DF_PayrollSlip_InsuranceEmployeeShare DEFAULT (0);
IF COL_LENGTH(N'dbo.PayrollSlip', N'InsuranceEmployerShare') IS NULL
    ALTER TABLE dbo.PayrollSlip ADD InsuranceEmployerShare DECIMAL(18, 2) NOT NULL
        CONSTRAINT DF_PayrollSlip_InsuranceEmployerShare DEFAULT (0);
GO

/* =====================================================================
   Verify — every row should say OK
   ===================================================================== */
SELECT t.TableName,
       CASE WHEN OBJECT_ID(N'dbo.' + t.TableName, N'U') IS NULL THEN 'MISSING' ELSE 'OK' END AS Result
FROM (VALUES (N'PurchaseRequest'), (N'PurchaseRequestItem'), (N'SupplierQuotation'), (N'SupplierQuotationItem'),
             (N'GoodsReceipt'), (N'GoodsReceiptItem'), (N'CashReceipt')) AS t (TableName)
UNION ALL
SELECT c.TableName + N'.' + c.ColumnName,
       CASE WHEN COL_LENGTH(c.TableName, c.ColumnName) IS NULL THEN 'MISSING' ELSE 'OK' END
FROM (VALUES (N'dbo.InventoryItem', N'ReorderLevel'), (N'dbo.InventoryItem', N'ReorderQuantity'),
             (N'dbo.PurchaseOrder', N'PurchaseRequestId'), (N'dbo.PurchaseOrder', N'SupplierQuotationId'),
             (N'dbo.PurchaseOrderItem', N'ReceivedQuantity'),
             (N'dbo.StockMovement', N'GoodsReceiptId'), (N'dbo.SupplierInvoice', N'GoodsReceiptId'),
             (N'dbo.ExpenseTransaction', N'ReceiptNumber'), (N'dbo.ExpenseTransaction', N'PaymentMethod'),
             (N'dbo.Employee', N'EmployeeCode'), (N'dbo.Employee', N'NationalId'), (N'dbo.Employee', N'BirthDate'),
             (N'dbo.Employee', N'Gender'), (N'dbo.Employee', N'Address'), (N'dbo.Employee', N'Qualification'),
             (N'dbo.Employee', N'ContractType'), (N'dbo.Employee', N'ContractEndDate'),
             (N'dbo.Employee', N'TerminationDate'), (N'dbo.Employee', N'TerminationReason'),
             (N'dbo.Employee', N'IsInsured'), (N'dbo.Employee', N'InsuranceNumber'),
             (N'dbo.Employee', N'InsuranceSalary'), (N'dbo.Employee', N'InsuranceStartDate'),
             (N'dbo.PayrollSlip', N'InsuranceEmployeeShare'), (N'dbo.PayrollSlip', N'InsuranceEmployerShare')) AS c (TableName, ColumnName);
GO
