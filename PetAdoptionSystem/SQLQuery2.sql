USE PawHavenDB;
GO

CREATE TABLE dbo.AdoptionApplications
(
    ApplicationID INT IDENTITY(1,1) PRIMARY KEY,

    PetID INT NOT NULL,

    ApplicantFullName NVARCHAR(150) NOT NULL,

    Email NVARCHAR(254) NOT NULL,

    Phone NVARCHAR(30) NOT NULL,

    ApplicantAddress NVARCHAR(500) NOT NULL,

    ReasonToAdopt NVARCHAR(MAX) NOT NULL,

    ApplicationStatus NVARCHAR(20) NOT NULL
        DEFAULT 'Pending',

    ApplicationDate DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    CONSTRAINT FK_AdoptionApplications_Pets
        FOREIGN KEY (PetID)
        REFERENCES dbo.Pets(PetID)
);
GO

