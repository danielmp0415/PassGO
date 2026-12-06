-- Esquema de la base local del portal Web (WebDB).
-- Web guarda aquí una copia de las solicitudes que envía a la API (Solicitud y Datos_Tutor).
-- Reproduce la base original MyDataWeb.mdf: usa nvarchar, columnas obligatorias y no tiene claves foráneas.

CREATE TABLE [dbo].[Usuario] (
    USU_NUM      INT IDENTITY PRIMARY KEY,
    USU_NOMBRE   NVARCHAR(100) NOT NULL,
    USU_APELLIDO NVARCHAR(100) NOT NULL,
    USU_CEDULA   NCHAR(11)     NOT NULL,
    USU_CLAVE    NVARCHAR(255) NOT NULL,
    USU_SEXO     NCHAR(1)      NOT NULL
);

-- En la base original esta tabla tiene columnas USU_*; Web no la utiliza.
CREATE TABLE [dbo].[Empleado] (
    USU_NUM           INT IDENTITY PRIMARY KEY,
    USU_NOMBRE        NVARCHAR(100) NOT NULL,
    USU_APELLIDO      NVARCHAR(100) NOT NULL,
    USU_USUARIO       NVARCHAR(50)  NOT NULL,
    USU_CLAVE         NVARCHAR(255) NOT NULL,
    USU_CEDULA        NCHAR(11)     NOT NULL,
    USU_FECHA_INGRESO DATE          NOT NULL,
    USU_SEXO          NCHAR(1)      NOT NULL,
    USU_ROL           NVARCHAR(50)  NOT NULL
);

CREATE TABLE [dbo].[Solicitud] (
    SOL_NUMERO            INT IDENTITY PRIMARY KEY,
    SOL_CEDULA            NCHAR(11)      NOT NULL,
    SOL_CORREO            NVARCHAR(100)  NOT NULL,
    SOL_TELEFONO          NCHAR(15)      NOT NULL,
    SOL_OFICINA           NVARCHAR(50)   NOT NULL,
    SOL_RAZON             NVARCHAR(255)  NOT NULL,
    SOL_NOMBRE            NVARCHAR(100)  NOT NULL,
    SOL_APELLIDO          NVARCHAR(100)  NOT NULL,
    SOL_DIRECCION         NVARCHAR(255)  NOT NULL,
    SOL_FECHA_NACIMIENTO  DATE           NOT NULL,
    SOL_LUGAR_NACIMIENTO  NVARCHAR(100)  NOT NULL,
    SOL_PAIS_NACIMIENTO   NVARCHAR(50)   NOT NULL,
    SOL_SEXO              NCHAR(1)       NOT NULL,
    SOL_TIPO              NVARCHAR(50)   NOT NULL,
    SOL_FOTO              VARBINARY(MAX) NULL,
    SOL_ACTA_NAC          VARBINARY(MAX) NULL,
    SOL_FOTO_CEDULA       VARBINARY(MAX) NULL,
    SOL_MOTIVO_RENOVACION NVARCHAR(255)  NULL,
    SOL_ESTADO            NVARCHAR(50)   NOT NULL
);

CREATE TABLE [dbo].[Datos_Tutor] (
    TUT_NUMERO             INT IDENTITY PRIMARY KEY,
    SOL_NUMERO             INT            NOT NULL,
    TUT_NOMBRE             NVARCHAR(100)  NOT NULL,
    TUT_APELLIDO           NVARCHAR(100)  NOT NULL,
    TUT_DIRECCION          NVARCHAR(255)  NOT NULL,
    TUT_FECHA_NACIMIENTO   DATE           NOT NULL,
    TUT_PAIS_NACIMIENTO    NVARCHAR(50)   NOT NULL,
    TUT_CARTA_AUTORIZACION VARBINARY(MAX) NULL
);

CREATE TABLE [dbo].[Pasaporte] (
    PAS_NUMERO           INT IDENTITY PRIMARY KEY,
    SOL_NUMERO           INT            NOT NULL,
    USU_NUM              INT            NOT NULL,
    PAS_CODIGO_PAIS      NVARCHAR(10)   NOT NULL,
    PAS_NACIONALIDAD     NVARCHAR(50)   NOT NULL,
    PAS_FECHA_EXPEDICION DATE           NOT NULL,
    PAS_FECHA_EXPIRACION DATE           NOT NULL,
    PAS_FIRMA            VARBINARY(MAX) NULL,
    PAS_ESTADO           NVARCHAR(50)   NOT NULL
);
