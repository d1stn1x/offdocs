CREATE DATABASE OfficialDocsDB;
GO

USE OfficialDocsDB;
GO


CREATE TABLE Customers (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Address NVARCHAR(300),
    Phone NVARCHAR(50)
);


CREATE TABLE Executors (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Position NVARCHAR(100)
);


CREATE TABLE DocumentTypes (
    Id INT IDENTITY PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL
);


CREATE TABLE Contracts (
    Id INT IDENTITY PRIMARY KEY,
    CustomerId INT NOT NULL,
    ExecutorId INT NOT NULL,
    DocumentTypeId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    ContractDate DATE NOT NULL,
    ValidUntil DATE NOT NULL,

    CONSTRAINT FK_Contracts_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers(Id),

    CONSTRAINT FK_Contracts_Executors
        FOREIGN KEY (ExecutorId) REFERENCES Executors(Id),

    CONSTRAINT FK_Contracts_DocumentTypes
        FOREIGN KEY (DocumentTypeId) REFERENCES DocumentTypes(Id)
);


CREATE TABLE GeneratedFiles (
    Id INT IDENTITY PRIMARY KEY,
    ContractId INT NOT NULL,
    FileType NVARCHAR(10) NOT NULL, 
    FilePath NVARCHAR(300) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_GeneratedFiles_Contracts
        FOREIGN KEY (ContractId) REFERENCES Contracts(Id)
);


INSERT INTO DocumentTypes (Title)
VALUES 
('Договор оказания услуг'),
('Трудовой договор'),
('Договор аренды');

INSERT INTO Executors (Name, Position)
VALUES 
('Иванов И.И.', 'Менеджер'),
('Петров П.П.', 'Юрист');

INSERT INTO Customers (Name, Address, Phone)
VALUES
('ООО Ромашка', 'г. Москва, ул. Ленина, 1', '+7 900 123-45-67'),
('ИП Сидоров', 'г. Казань, ул. Баумана, 10', '+7 900 765-43-21');
