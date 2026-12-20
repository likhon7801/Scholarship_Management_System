-- Scholarship Hub database schema (generated from ScholarshipHubModel.edmx)
-- Run this in SQL Server Management Studio, then set the connection string in Web.config.
IF DB_ID(N'ScholarshipHub') IS NULL CREATE DATABASE ScholarshipHub;
GO
USE ScholarshipHub;
GO

IF OBJECT_ID(N'dbo.ApplicationsToOrganization', N'U') IS NULL
CREATE TABLE [dbo].[ApplicationsToOrganization] (
    [id] int IDENTITY(1,1) NOT NULL,
    [StudentId] int NOT NULL,
    [organizationsOfferID] int NOT NULL,
    [Motivation] varchar(max) NOT NULL,
    [StudentBio] varchar(max) NOT NULL,
    [AplicationStatus] int NULL,
    [ApplicationInformation] varbinary(max) NULL,
    CONSTRAINT [PK_ApplicationsToOrganization] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.ApplictionsToUniversity', N'U') IS NULL
CREATE TABLE [dbo].[ApplictionsToUniversity] (
    [id] int IDENTITY(1,1) NOT NULL,
    [StudentId] int NOT NULL,
    [UniversityOfferID] int NOT NULL,
    [Motivation] varchar(max) NOT NULL,
    [StudentBio] varchar(max) NOT NULL,
    [AplicationStatus] int NULL,
    [ApplicationInformation] varchar(max) NULL,
    CONSTRAINT [PK_ApplictionsToUniversity] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.Messeges', N'U') IS NULL
CREATE TABLE [dbo].[Messeges] (
    [id] int IDENTITY(1,1) NOT NULL,
    [FromUser] varchar(50) NOT NULL,
    [ToUser] varchar(50) NOT NULL,
    [Subject] varchar(50) NOT NULL,
    [Body] varchar(max) NOT NULL,
    [Time] timestamp NOT NULL,
    CONSTRAINT [PK_Messeges] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.Organisations', N'U') IS NULL
CREATE TABLE [dbo].[Organisations] (
    [id] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(50) NOT NULL,
    [Username] varchar(50) NOT NULL,
    [Password] varchar(50) NOT NULL,
    [AddressLine] varchar(50) NOT NULL,
    [City] varchar(50) NOT NULL,
    [Postal] varchar(50) NOT NULL,
    [Country] varchar(50) NOT NULL,
    [Email] varchar(50) NOT NULL,
    [Contact] varchar(50) NOT NULL,
    [ApprovalPath] varchar(max) NOT NULL,
    [Information] varchar(max) NOT NULL,
    [Description] varchar(max) NULL,
    CONSTRAINT [PK_Organisations] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.OrganizationOffers', N'U') IS NULL
CREATE TABLE [dbo].[OrganizationOffers] (
    [id] int IDENTITY(1,1) NOT NULL,
    [title] varchar(50) NOT NULL,
    [degree] varchar(50) NOT NULL,
    [startdate] varchar(50) NOT NULL,
    [deadline] varchar(50) NOT NULL,
    [percentage] varchar(50) NOT NULL,
    [universityName] varchar(50) NOT NULL,
    [totalseat] varchar(50) NOT NULL,
    [organization_id] int NOT NULL,
    CONSTRAINT [PK_OrganizationOffers] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
CREATE TABLE [dbo].[Students] (
    [id] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(50) NOT NULL,
    [Email] varchar(50) NOT NULL,
    [Username] varchar(50) NOT NULL,
    [Password] varchar(50) NOT NULL,
    [Gender] varchar(50) NOT NULL,
    [DateOfBirth] date NOT NULL,
    [ImagePath] varchar(500) NOT NULL,
    [CVPath] varchar(500) NOT NULL,
    [DesiredDegree] varchar(50) NOT NULL,
    CONSTRAINT [PK_Students] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.Universities', N'U') IS NULL
CREATE TABLE [dbo].[Universities] (
    [id] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(50) NOT NULL,
    [username] varchar(50) NOT NULL,
    [password] varchar(50) NOT NULL,
    [email] varchar(50) NOT NULL,
    [Contact] varchar(15) NOT NULL,
    [AddressLine] varchar(max) NOT NULL,
    [Contry] varchar(50) NOT NULL,
    [City] varchar(50) NOT NULL,
    [Zip] varchar(50) NOT NULL,
    [Motto] varchar(500) NOT NULL,
    [Mission] varchar(50) NOT NULL,
    [Vision] varchar(max) NOT NULL,
    [descripton] varchar(max) NOT NULL,
    [ApprovalPath] varchar(max) NOT NULL,
    CONSTRAINT [PK_Universities] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.UniversityOffers', N'U') IS NULL
CREATE TABLE [dbo].[UniversityOffers] (
    [id] int IDENTITY(1,1) NOT NULL,
    [Title] varchar(500) NOT NULL,
    [Description] varchar(50) NOT NULL,
    [OfferedDegree] varchar(50) NOT NULL,
    [Requirements] varchar(50) NOT NULL,
    [Deadline] date NOT NULL,
    [StartDate] date NOT NULL,
    [UniversityId] int NOT NULL,
    CONSTRAINT [PK_UniversityOffers] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE [dbo].[Users] (
    [id] int IDENTITY(1,1) NOT NULL,
    [Username] varchar(50) NOT NULL,
    [Password] varchar(50) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([id])
);
GO

IF OBJECT_ID(N'dbo.FK_ApplicationsToOrganization_OrganizationOffers', N'F') IS NULL
ALTER TABLE [dbo].[ApplicationsToOrganization] ADD CONSTRAINT [FK_ApplicationsToOrganization_OrganizationOffers] FOREIGN KEY ([organizationsOfferID]) REFERENCES [dbo].[OrganizationOffers] ([id]);
GO

IF OBJECT_ID(N'dbo.FK_ApplicationsToOrganization_Students', N'F') IS NULL
ALTER TABLE [dbo].[ApplicationsToOrganization] ADD CONSTRAINT [FK_ApplicationsToOrganization_Students] FOREIGN KEY ([StudentId]) REFERENCES [dbo].[Students] ([id]);
GO

IF OBJECT_ID(N'dbo.FK_ApplictionsToUniversity_Students', N'F') IS NULL
ALTER TABLE [dbo].[ApplictionsToUniversity] ADD CONSTRAINT [FK_ApplictionsToUniversity_Students] FOREIGN KEY ([UniversityOfferID]) REFERENCES [dbo].[UniversityOffers] ([id]);
GO

IF OBJECT_ID(N'dbo.FK_ApplictionsToUniversity_Students1', N'F') IS NULL
ALTER TABLE [dbo].[ApplictionsToUniversity] ADD CONSTRAINT [FK_ApplictionsToUniversity_Students1] FOREIGN KEY ([StudentId]) REFERENCES [dbo].[Students] ([id]);
GO

IF OBJECT_ID(N'dbo.FK_OrganizationOffers_Organisations', N'F') IS NULL
ALTER TABLE [dbo].[OrganizationOffers] ADD CONSTRAINT [FK_OrganizationOffers_Organisations] FOREIGN KEY ([organization_id]) REFERENCES [dbo].[Organisations] ([id]);
GO

IF OBJECT_ID(N'dbo.FK_UniversityOffers_University', N'F') IS NULL
ALTER TABLE [dbo].[UniversityOffers] ADD CONSTRAINT [FK_UniversityOffers_University] FOREIGN KEY ([UniversityId]) REFERENCES [dbo].[Universities] ([id]);
GO
