/* =====================================================================
   GymManagementSystemG02 - complete database script
   Generated from the EF Core migrations (idempotent).

   How to use: open this file in SQL Server Management Studio (or Azure
   Data Studio) and execute it once. It creates the database if it is
   missing, then creates every table, index and constraint the app needs.
   Running it again is safe: nothing is recreated.

   The database name below must match the "Database=" value in
   GymManagementSystemG02/appsettings.json (default: GymDb02).
   ===================================================================== */
IF DB_ID(N'GymDb02') IS NULL
BEGIN
    CREATE DATABASE [GymDb02];
END;
GO

USE [GymDb02];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE TABLE [Members] (
        [Id] int NOT NULL IDENTITY,
        [JoinDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [Address_BuildingNumber] int NOT NULL,
        [Address_City] nvarchar(max) NOT NULL,
        [Address_Country] nvarchar(max) NOT NULL,
        [Address_Street] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [Name] varchar(50) NOT NULL,
        [Email] varchar(100) NOT NULL,
        [Phone] varchar(11) NOT NULL,
        [DateOfBirth] datetime2 NOT NULL,
        [Gender] int NOT NULL,
        CONSTRAINT [PK_Members] PRIMARY KEY ([Id]),
        CONSTRAINT [ck_EmailConstraint] CHECK (Email Like '%@%.%'),
        CONSTRAINT [ck_PhoneConstraint] CHECK (Len(Phone) = 11 And (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%'))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE TABLE [Plans] (
        [Id] int NOT NULL IDENTITY,
        [Name] varchar(50) NOT NULL,
        [Description] varchar(200) NOT NULL,
        [DurationDays] int NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Plans] PRIMARY KEY ([Id]),
        CONSTRAINT [ck_DurationDaysConstraint] CHECK (DurationDays Between 1 And 365)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE TABLE [Trainers] (
        [Id] int NOT NULL IDENTITY,
        [HireDate] datetime2 NOT NULL DEFAULT (GETDATE()),
        [Specialties] int NOT NULL,
        [Address_BuildingNumber] int NOT NULL,
        [Address_City] nvarchar(max) NOT NULL,
        [Address_Country] nvarchar(max) NOT NULL,
        [Address_Street] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [Name] varchar(50) NOT NULL,
        [Email] varchar(100) NOT NULL,
        [Phone] varchar(11) NOT NULL,
        [DateOfBirth] datetime2 NOT NULL,
        [Gender] int NOT NULL,
        CONSTRAINT [PK_Trainers] PRIMARY KEY ([Id]),
        CONSTRAINT [ck_EmailConstraint1] CHECK (Email Like '%@%.%'),
        CONSTRAINT [ck_PhoneConstraint1] CHECK (Len(Phone) = 11 And (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%'))
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE TABLE [Memberships] (
        [Id] int NOT NULL IDENTITY,
        [PlanId] int NOT NULL,
        [MemberId] int NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GetDate()),
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Memberships] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Memberships_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Memberships_Plans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [Plans] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE TABLE [Sessions] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Capacity] int NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [TrainerId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Sessions] PRIMARY KEY ([Id]),
        CONSTRAINT [ck_CapacityConstraint] CHECK (Capacity Between 1 And 25),
        CONSTRAINT [ck_StartEndDateConstraint] CHECK (EndDate > StartDate),
        CONSTRAINT [FK_Sessions_Trainers_TrainerId] FOREIGN KEY ([TrainerId]) REFERENCES [Trainers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Members_Email] ON [Members] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Members_Phone] ON [Members] ([Phone]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Memberships_MemberId] ON [Memberships] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Memberships_PlanId] ON [Memberships] ([PlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Sessions_TrainerId] ON [Sessions] ([TrainerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Trainers_Email] ON [Trainers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Trainers_Phone] ON [Trainers] ([Phone]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208112409_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208112409_InitialCreate', N'9.0.0');
END;

COMMIT;
GO


/* =====================================================================
   Session 06 - Attachment Service
   Members keep only the photo file name; the bytes live in Files/members.
   ===================================================================== */
IF COL_LENGTH(N'[dbo].[Members]', N'Photo') IS NULL
BEGIN
    ALTER TABLE [Members] ADD [Photo] varchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212134822_AddMemberPhoto'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212134822_AddMemberPhoto', N'9.0.0');
END;
GO
