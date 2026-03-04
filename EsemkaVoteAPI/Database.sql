-- =============================================
-- EsemkaVote Database Setup
-- Jalankan di SSMS sebelum menjalankan API
-- =============================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'EsemkaVote')
BEGIN
    ALTER DATABASE EsemkaVote SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EsemkaVote;
END
GO

CREATE DATABASE EsemkaVote;
GO
USE EsemkaVote;
GO

-- Tabel Employees
CREATE TABLE Employees (
    EmployeeId  INT PRIMARY KEY IDENTITY(1,1),
    Name        NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(100) NOT NULL UNIQUE,
    Password    NVARCHAR(255) NOT NULL,  -- bcrypt hash
    Division    NVARCHAR(100)
);

-- Tabel VotingEvents
CREATE TABLE VotingEvents (
    VotingEventId   INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId      INT NOT NULL,
    Title           NVARCHAR(200) NOT NULL,
    Description     NVARCHAR(500),
    StartDate       DATETIME NOT NULL,
    EndDate         DATETIME NOT NULL,
    TotalVoters     INT DEFAULT 0,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

-- Tabel VotingCandidates
CREATE TABLE VotingCandidates (
    VotingCandidateId   INT PRIMARY KEY IDENTITY(1,1),
    VotingEventId       INT NOT NULL,
    Name                NVARCHAR(100) NOT NULL,
    Division            NVARCHAR(100),
    Photo               NVARCHAR(255),
    FOREIGN KEY (VotingEventId) REFERENCES VotingEvents(VotingEventId)
);

-- Tabel Votes
CREATE TABLE Votes (
    VoteId              INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId          INT NOT NULL,
    VotingCandidateId   INT NOT NULL,
    VotedAt             DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    FOREIGN KEY (VotingCandidateId) REFERENCES VotingCandidates(VotingCandidateId),
    UNIQUE (EmployeeId, VotingCandidateId)  -- 1 employee hanya bisa vote 1x per kandidat
);
GO

-- =============================================
-- Seed Data
-- Password: "password123" (bcrypt hash)
-- =============================================
INSERT INTO Employees (Name, Email, Password, Division) VALUES
('Admin Esemka',    'admin@esemka.com', '$2a$11$9sSIFGkJIsiKF3bq.P7qvO6M3jFYGJKqBBRXGiPlF0fiMPZoagHAG', 'IT'),
('Guru Pembimbing', 'guru@esemka.com',  '$2a$11$9sSIFGkJIsiKF3bq.P7qvO6M3jFYGJKqBBRXGiPlF0fiMPZoagHAG', 'Akademik'),
('Siswa Satu',      'siswa@esemka.com', '$2a$11$9sSIFGkJIsiKF3bq.P7qvO6M3jFYGJKqBBRXGiPlF0fiMPZoagHAG', 'TKJ');

INSERT INTO VotingEvents (EmployeeId, Title, Description, StartDate, EndDate, TotalVoters) VALUES
(1, 'Pemilihan Ketua OSIS 2026', 'Voting untuk memilih ketua OSIS periode 2026-2027', '2026-03-01', '2026-03-31', 0),
(1, 'Pemilihan Ketua Kelas X-TKJ', 'Voting pemilihan ketua kelas X TKJ', '2026-03-01', '2026-03-20', 0);

INSERT INTO VotingCandidates (VotingEventId, Name, Division, Photo) VALUES
(1, 'Alexander',  'Teknik Komputer',  'Alexander.jpg'),
(1, 'Benjamin',   'Teknik Mesin',     'Benjamin.jpg'),
(1, 'Emily',      'Akuntansi',        'Emily.jpg'),
(1, 'Ethan',      'Multimedia',       'Ethan.jpg'),
(1, 'Michael',    'Teknik Listrik',   'Michael.jpg'),
(1, 'Sophia',     'Administrasi',     'Sophia.jpg'),
(2, 'William',    'TKJ',              'William.jpg');
GO

SELECT 'Employees' AS Tabel, COUNT(*) AS Jumlah FROM Employees
UNION ALL SELECT 'VotingEvents',    COUNT(*) FROM VotingEvents
UNION ALL SELECT 'VotingCandidates', COUNT(*) FROM VotingCandidates
UNION ALL SELECT 'Votes',           COUNT(*) FROM Votes;
GO
