CREATE TABLE Users (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(50),
    Password VARCHAR(50),
    Role VARCHAR(20)
);


CREATE TABLE Pets (
    PetID INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(50),
    Species VARCHAR(50),
    Breed VARCHAR(50),
    Age INT,
    Gender VARCHAR(10),
    Location VARCHAR(100),
    Description TEXT,
    Available TINYINT(1)
);


CREATE TABLE Requests (
    RequestID INT PRIMARY KEY AUTO_INCREMENT,
    PetID INT,
    UserID INT,
    Status VARCHAR(20),
    RequestDate DATETIME,
    FOREIGN KEY (PetID) REFERENCES Pets(PetID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);


INSERT INTO Users (Username, Password, Role)
VALUES ('admin', '123', 'Admin');

INSERT INTO Users (Username, Password, Role)
VALUES ('staff1', '123', 'Staff');

INSERT INTO Users (Username, Password, Role)
VALUES ('adopter1', '123', 'Adopter');


select * from Pets

