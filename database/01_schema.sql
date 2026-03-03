SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE dbo.Students (
    StudentId            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName             NVARCHAR(150) NOT NULL,
    Email                NVARCHAR(256) NOT NULL,
    PasswordHash         NVARCHAR(512) NOT NULL,
    ProfilePhoto         NVARCHAR(500) NULL,
    Bio                  NVARCHAR(2000) NULL,
    DateOfBirth          DATE NULL,
    School               NVARCHAR(200) NULL,
    GradeYear            NVARCHAR(50) NULL,
    PhoneNumber          NVARCHAR(30) NULL,
    CreatedAt            DATETIME2(0) NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO

CREATE UNIQUE INDEX UX_Students_Email ON dbo.Students(Email);
GO

CREATE TABLE dbo.Talents (
    TalentId             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId            INT NOT NULL,
    TalentName           NVARCHAR(150) NOT NULL,
    Category             NVARCHAR(30) NOT NULL,
    Description          NVARCHAR(2000) NULL,
    ProficiencyLevel     TINYINT NULL,
    YearsOfExperience    DECIMAL(4,1) NULL,
    VideoUrl             NVARCHAR(500) NULL,
    CreatedAt            DATETIME2(0) NOT NULL CONSTRAINT DF_Talents_CreatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT FK_Talents_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,

    CONSTRAINT CK_Talents_Category
        CHECK (Category IN ('Music','Dance','Art','Sports','Acting','Writing','Tech','Other')),

    CONSTRAINT CK_Talents_ProficiencyLevel
        CHECK (ProficiencyLevel IS NULL OR (ProficiencyLevel BETWEEN 1 AND 10)),

    CONSTRAINT CK_Talents_YearsOfExperience
        CHECK (YearsOfExperience IS NULL OR YearsOfExperience >= 0)
);
GO

CREATE INDEX IX_Talents_StudentId ON dbo.Talents(StudentId);
CREATE INDEX IX_Talents_Category ON dbo.Talents(Category);
GO

CREATE TABLE dbo.Achievements (
    AchievementId        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId            INT NOT NULL,
    Title                NVARCHAR(200) NOT NULL,
    Description          NVARCHAR(2000) NULL,
    AchievementDate      DATE NOT NULL,
    IssuingOrganization  NVARCHAR(200) NULL,
    CertificateUrl       NVARCHAR(500) NULL,
    AchievementType      NVARCHAR(30) NOT NULL,

    CONSTRAINT FK_Achievements_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,

    CONSTRAINT CK_Achievements_Type
        CHECK (AchievementType IN ('Award','Certificate','Competition','Academic','Extracurricular'))
);
GO

CREATE INDEX IX_Achievements_StudentId ON dbo.Achievements(StudentId);
CREATE INDEX IX_Achievements_AchievementDate ON dbo.Achievements(AchievementDate DESC);
GO

CREATE TABLE dbo.Portfolio (
    PortfolioId          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId            INT NOT NULL,
    MediaType            NVARCHAR(20) NOT NULL,
    MediaUrl             NVARCHAR(500) NOT NULL,
    Caption              NVARCHAR(500) NULL,
    DisplayOrder         INT NOT NULL CONSTRAINT DF_Portfolio_DisplayOrder DEFAULT (0),
    UploadedAt           DATETIME2(0) NOT NULL CONSTRAINT DF_Portfolio_UploadedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT FK_Portfolio_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,

    CONSTRAINT CK_Portfolio_MediaType
        CHECK (MediaType IN ('Image','Video','Document'))
);
GO

CREATE INDEX IX_Portfolio_StudentId ON dbo.Portfolio(StudentId);
CREATE INDEX IX_Portfolio_Student_DisplayOrder ON dbo.Portfolio(StudentId, DisplayOrder);
GO

CREATE TABLE dbo.AuditionProfiles (
    ProfileId            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId            INT NOT NULL,
    IsPublic             BIT NOT NULL CONSTRAINT DF_AuditionProfiles_IsPublic DEFAULT (1),
    Tagline              NVARCHAR(250) NULL,
    AvailableFor         NVARCHAR(500) NULL,
    SocialLinks          NVARCHAR(MAX) NULL,
    LastUpdated          DATETIME2(0) NOT NULL CONSTRAINT DF_AuditionProfiles_LastUpdated DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT FK_AuditionProfiles_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,

    CONSTRAINT UQ_AuditionProfiles_StudentId
        UNIQUE (StudentId)
);
GO
