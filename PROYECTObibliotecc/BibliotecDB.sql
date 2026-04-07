CREATE DATABASE BibliotecDB;
GO

USE BibliotecDB;
GO

CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Libros (
    IdLibro INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(150) NOT NULL,
    Autor NVARCHAR(100) NOT NULL,
    Editorial NVARCHAR(100) NOT NULL,
    Disponible BIT NOT NULL,
    IdCategoria INT NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);
GO

CREATE TABLE Prestamos (
    IdPrestamo INT IDENTITY(1,1) PRIMARY KEY,
    IdLibro INT NOT NULL,
    FechaPrestamo DATE NOT NULL DEFAULT GETDATE(),
    FechaDevolucion DATE NULL,
    FOREIGN KEY (IdLibro) REFERENCES Libros(IdLibro)
);
GO

INSERT INTO Categorias (Nombre) VALUES
('Biologia'),
('Arte'),
('Literatura'),
('Ficción'),
('No Ficción'),
('Ciencia'),
('Historia'),
('Infantil');
GO

CREATE PROCEDURE MostrarLibros
AS
BEGIN
    SELECT 
        L.IdLibro,
        L.Titulo,
        L.Autor,
        L.Editorial,
        L.Disponible,
        C.Nombre AS Categoria
    FROM Libros L
    INNER JOIN Categorias C ON L.IdCategoria = C.IdCategoria;
END;
GO

CREATE PROCEDURE InsertarLibro
    @Titulo NVARCHAR(150),
    @Autor NVARCHAR(100),
    @Editorial NVARCHAR(100),
    @Disponible BIT,
    @IdCategoria INT
AS
BEGIN
    INSERT INTO Libros (Titulo, Autor, Editorial, Disponible, IdCategoria)
    VALUES (@Titulo, @Autor, @Editorial, @Disponible, @IdCategoria);
END;
GO

CREATE PROCEDURE ActualizarLibro
    @IdLibro INT,
    @Titulo NVARCHAR(150),
    @Autor NVARCHAR(100),
    @Editorial NVARCHAR(100),
    @Disponible BIT,
    @IdCategoria INT
AS
BEGIN
    UPDATE Libros
    SET Titulo = @Titulo,
        Autor = @Autor,
        Editorial = @Editorial,
        Disponible = @Disponible,
        IdCategoria = @IdCategoria
    WHERE IdLibro = @IdLibro;
END;
GO

CREATE PROCEDURE EliminarLibro
    @IdLibro INT
AS
BEGIN
    DELETE FROM Libros WHERE IdLibro = @IdLibro;
END;
GO

WITH CTE AS (
    SELECT Nombre, IdCategoria,
           ROW_NUMBER() OVER (PARTITION BY Nombre ORDER BY IdCategoria) AS RN
    FROM Categorias
)
DELETE FROM CTE WHERE RN > 1;


