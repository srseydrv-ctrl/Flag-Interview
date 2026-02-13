-- Phase 1 & 2 Schema
-- Run this in SQL Server Management Studio or via dotnet ef migrations add InitialCreate

CREATE TABLE Features (
    Key NVARCHAR(100) PRIMARY KEY,
    Description NVARCHAR(500) NOT NULL,
    DefaultEnabled BIT NOT NULL DEFAULT 0
);

CREATE TABLE Overrides (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FeatureKey NVARCHAR(100) NOT NULL,
    Type INT NOT NULL, -- 1=User, 2=Group, 3=Region
    Target NVARCHAR(200) NOT NULL,
    Enabled BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (FeatureKey) REFERENCES Features(Key) ON DELETE CASCADE
);

-- Performance Index
CREATE INDEX IX_Overrides_Lookup ON Overrides(FeatureKey, Type, Target);
