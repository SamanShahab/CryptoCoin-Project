-- Migration Script for sammi_bankapp
-- Run this in your database

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY(1,1),
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Gender] nvarchar(max) NOT NULL,
    [Contact] nvarchar(max) NOT NULL,
    [PostalCode] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NULL,
    [AccountNumber] nvarchar(max) NULL,
    [Balance] real NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

CREATE TABLE [Transaction] (
    [TId] int NOT NULL IDENTITY(1,1),
    [BankName] nvarchar(max) NOT NULL,
    [AccountNumber] nvarchar(max) NOT NULL,
    [Reason] nvarchar(max) NOT NULL,
    [Amount] int NOT NULL,
    [Code] int NOT NULL,
    [Date] datetime2 NOT NULL,
    CONSTRAINT [PK_Transaction] PRIMARY KEY ([TId])
);

CREATE TABLE [__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250305104211_Userandtransactiontable', N'8.0.0');
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250305104307_transactiontable', N'8.0.0');
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250308091242_panding changes', N'8.0.0');
