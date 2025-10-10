



CREATE TABLE GameType (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Genre (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Game (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    ReleaseDate DATE,
    Publisher NVARCHAR(200),
    GameTypeId INT NOT NULL,
    CONSTRAINT FK_Game_GameType FOREIGN KEY (GameTypeId) REFERENCES GameType(Id)
);

CREATE TABLE GameGenre (
    GameId INT NOT NULL,
    GenreId INT NOT NULL,
    PRIMARY KEY (GameId, GenreId),
    CONSTRAINT FK_GameGenre_Game FOREIGN KEY (GameId) REFERENCES Game(Id) ON DELETE CASCADE,
    CONSTRAINT FK_GameGenre_Genre FOREIGN KEY (GenreId) REFERENCES Genre(Id) ON DELETE CASCADE
);


CREATE TABLE [User] (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    Email         NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(255) NOT NULL,
    FirstName     NVARCHAR(50),
    LastName      NVARCHAR(50),
    Role          NVARCHAR(20)  NOT NULL DEFAULT 'User',  
    PhoneNumber   NVARCHAR(20),
    CreatedDate   DATETIME2      DEFAULT GETDATE()
);

CREATE TABLE UserGameReview (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    GameId INT NOT NULL,
    Rating INT CHECK (Rating >= 1 AND Rating <= 10),
    Review NVARCHAR(2000),
    IsApproved BIT DEFAULT 0,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT FK_UserGameReview_User FOREIGN KEY (UserId) REFERENCES [User](Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserGameReview_Game FOREIGN KEY (GameId) REFERENCES Game(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_UserGameReview UNIQUE (UserId, GameId)
);

CREATE TABLE AppLog (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Timestamp DATETIME2 DEFAULT GETDATE(),
    Level NVARCHAR(20) NOT NULL,
    Message NVARCHAR(1000) NOT NULL
);

INSERT INTO GameType (Name) VALUES 
('PC Game'),
('Console Game'),
('Mobile Game'),
('Browser Game');

INSERT INTO Genre (Name) VALUES 
('Action'),
('Adventure'),
('RPG'),
('Strategy'),
('Simulation'),
('Sports'),
('Racing'),
('Horror'),
('Puzzle'),
('Fighting');

INSERT INTO Game (Name, Description, ReleaseDate, Publisher, GameTypeId) VALUES 
('The Witcher 3: Wild Hunt', 'Open world fantasy RPG game', '2015-05-19', 'CD Projekt Red', 1),
('FIFA 24', 'Football simulation game', '2023-09-29', 'EA Sports', 2),
('Among Us', 'Social deduction party game', '2018-06-15', 'InnerSloth', 3),
('Counter-Strike 2', 'Tactical first-person shooter', '2023-09-27', 'Valve Corporation', 1),
('Candy Crush Saga', 'Match-three puzzle game', '2012-04-12', 'King', 3);

INSERT INTO GameGenre (GameId, GenreId) VALUES 
(1, 2), 
(1, 3), 
(2, 6), 
(3, 9), 
(4, 1), 
(5, 9); 


INSERT INTO [User] (Username, Email, PasswordHash, FirstName, LastName, Role)
VALUES
    ('admin',  'admin@gameplatform.com',  '$2a$11$lCpiLWysUgvPThXKP.8.Z.JbGDDJ1WzCCuq6pPZazBdaLGuxfBrqi', 'Admin', 'User',  'Admin'), --password admin123
    ('gamer1', 'gamer1@example.com',      'hashed_password_1',     'Marko', 'Mariæ', 'User'),
    ('gamer2', 'gamer2@example.com',      'hashed_password_2',     'Ana',   'Aniæ',  'User');


INSERT INTO UserGameReview (UserId, GameId, Rating, Review, IsApproved) VALUES 
(2, 1, 9, 'Odlièana igra! Jedna od najboljih RPG igara ikad.', 1),
(3, 1, 8, 'Fantastièna prièa i likovi, preporuèujem!', 1),
(2, 4, 10, 'Najbolji FPS multiplayer!', 0),
(3, 2, 7, 'Dobra simulacija, ali mogla je biti bolja.', 1);





SELECT Id, Username, Email, PasswordHash, CreatedDate 
FROM [User] 
WHERE Username = 'admin';