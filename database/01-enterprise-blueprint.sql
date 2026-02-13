-- SECTION 3 – SQL SERVER DATABASE BLUEPRINT
CREATE DATABASE DigitalEngineering;
GO
USE DigitalEngineering;
GO

CREATE PARTITION FUNCTION pf_ProjectByYear (date)
AS RANGE RIGHT FOR VALUES ('2024-01-01', '2025-01-01', '2026-01-01', '2027-01-01');
GO
CREATE PARTITION SCHEME ps_ProjectByYear
AS PARTITION pf_ProjectByYear ALL TO ([PRIMARY]);
GO

CREATE TABLE dbo.Tenants (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Name NVARCHAR(256) NOT NULL,
    RegionCode NVARCHAR(16) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Projects (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    Code NVARCHAR(32) NOT NULL,
    Name NVARCHAR(256) NOT NULL,
    Status INT NOT NULL,
    BudgetAmount DECIMAL(18,2) NOT NULL,
    Currency NCHAR(3) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    CreatedAtUtc DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
    UpdatedAtUtc DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
    PERIOD FOR SYSTEM_TIME (CreatedAtUtc, UpdatedAtUtc),
    CONSTRAINT FK_Projects_Tenants FOREIGN KEY (TenantId) REFERENCES dbo.Tenants(Id)
) ON ps_ProjectByYear(StartDate)
WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.ProjectsHistory));

CREATE UNIQUE INDEX IX_Projects_Tenant_Code ON dbo.Projects(TenantId, Code);
CREATE INDEX IX_Projects_Tenant_Status ON dbo.Projects(TenantId, Status) INCLUDE (BudgetAmount, EndDate);

CREATE VIEW dbo.vw_TenantProjectBudget WITH SCHEMABINDING AS
SELECT TenantId, COUNT_BIG(*) AS ProjectCount, SUM(BudgetAmount) AS TotalBudget
FROM dbo.Projects
GROUP BY TenantId;
GO
CREATE UNIQUE CLUSTERED INDEX CIX_vw_TenantProjectBudget ON dbo.vw_TenantProjectBudget(TenantId);
GO

CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'Strong_Master_Key_2026!';
CREATE CERTIFICATE PlatformCert WITH SUBJECT = 'Platform Encryption';
CREATE SYMMETRIC KEY PlatformSymmetricKey WITH ALGORITHM = AES_256 ENCRYPTION BY CERTIFICATE PlatformCert;

CREATE TABLE dbo.VendorInvoices (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    VendorName NVARCHAR(256) NOT NULL,
    InvoiceNumber NVARCHAR(64) NOT NULL,
    EncryptedBankAccount VARBINARY(256) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Currency NCHAR(3) NOT NULL
);

CREATE SCHEMA Security;
GO
CREATE FUNCTION Security.fn_TenantAccessPredicate(@TenantId UNIQUEIDENTIFIER)
RETURNS TABLE
WITH SCHEMABINDING
AS
RETURN SELECT 1 AS fn_access
WHERE @TenantId = CAST(SESSION_CONTEXT(N'TenantId') AS UNIQUEIDENTIFIER);
GO
CREATE SECURITY POLICY Security.TenantIsolationPolicy
ADD FILTER PREDICATE Security.fn_TenantAccessPredicate(TenantId) ON dbo.Projects,
ADD FILTER PREDICATE Security.fn_TenantAccessPredicate(TenantId) ON dbo.VendorInvoices
WITH (STATE = ON);
GO

CREATE PROCEDURE dbo.sp_CreateProject
    @Id UNIQUEIDENTIFIER,
    @TenantId UNIQUEIDENTIFIER,
    @Code NVARCHAR(32),
    @Name NVARCHAR(256),
    @Status INT,
    @BudgetAmount DECIMAL(18,2),
    @Currency NCHAR(3),
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Projects (Id, TenantId, Code, Name, Status, BudgetAmount, Currency, StartDate, EndDate)
    VALUES (@Id, @TenantId, @Code, @Name, @Status, @BudgetAmount, @Currency, @StartDate, @EndDate);
END;
GO

INSERT INTO dbo.Tenants (Id, Name, RegionCode)
VALUES
('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Global EPC Group', 'MEA'),
('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'Transit Infra Corp', 'APAC');

INSERT INTO dbo.Projects (Id, TenantId, Code, Name, Status, BudgetAmount, Currency, StartDate, EndDate)
VALUES
('11111111-1111-1111-1111-111111111111', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'AIR-MEGA-01', 'Global Airport Expansion', 2, 125000000.00, 'USD', '2025-01-01', '2028-12-31'),
('22222222-2222-2222-2222-222222222222', 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'METRO-RED-07', 'Metro Red Line', 1, 84000000.00, 'USD', '2026-03-01', '2030-03-01');
GO
