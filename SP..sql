CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Sexo CHAR(1) NOT NULL
);

go

CREATE PROCEDURE sp_Usuario_CRUD
    @Accion NVARCHAR(10),
    @Id INT = NULL,
    @Nombre NVARCHAR(100) = NULL,
    @FechaNacimiento DATE = NULL,
    @Sexo CHAR(1) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Usuarios (Nombre, FechaNacimiento, Sexo)
        VALUES (@Nombre, @FechaNacimiento, @Sexo);
    END

    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Usuarios
        SET Nombre = @Nombre,
            FechaNacimiento = @FechaNacimiento,
            Sexo = @Sexo
        WHERE Id = @Id;
    END

    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Usuarios
        WHERE Id = @Id;
    END

    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT Id, Nombre, FechaNacimiento, Sexo
        FROM Usuarios;
    END
END;



