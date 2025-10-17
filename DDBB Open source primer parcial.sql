CREATE DATABASE ControlAsistenciaDB;
GO


USE ControlAsistenciaDB;
GO


CREATE TABLE Personas (
    Id INT IDENTITY(1,1) PRIMARY KEY,         
    Nombre NVARCHAR(100) NOT NULL,          
    Apellido NVARCHAR(100) NOT NULL       
);
GO

CREATE TABLE Asistencias (
    Id INT IDENTITY(1,1) PRIMARY KEY,         
    PersonaId INT NOT NULL,         
    Fecha DATE NOT NULL,                     
    Estado NVARCHAR(20) NOT NULL,          
    CONSTRAINT FK_Asistencias_Personas FOREIGN KEY (PersonaId)
        REFERENCES Personas(Id)              
        ON DELETE CASCADE                     
);
GO


INSERT INTO Personas (Nombre, Apellido) VALUES
('Ana', 'Pérez'),
('Luis', 'Gómez'),
('María', 'López'),
('Carlos', 'Rodríguez'),
('Sofía', 'Martínez');
GO


INSERT INTO Asistencias (PersonaId, Fecha, Estado) VALUES
(1, '2025-10-10', 'Presente'),
(2, '2025-10-10', 'Ausente'),
(3, '2025-10-10', 'Tarde'),
(4, '2025-10-11', 'Presente'),
(5, '2025-10-11', 'Presente');
GO


SELECT * FROM Personas;
SELECT * FROM Asistencias;
GO



