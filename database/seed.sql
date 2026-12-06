-- Datos de prueba de PassGO (todos ficticios).
-- Se ejecuta contra CoreDB e IntegracionDB, que deben contener los mismos datos con los mismos IDs.
-- Es re-ejecutable: borra los datos existentes y vuelve a insertarlos.
-- Lo ejecuta automáticamente database/setup.ps1.
--
-- Credenciales de prueba:
--   Empleado admin  (CoreApplication y Caja):  admin   / Admin123!
--   Empleado cajero (solo Caja):              cajero  / Cajero123!
--   Ciudadano (Web, se entra con la cédula):  100000001 / Prueba123!
--   Ciudadano (Web, se entra con la cédula):  100000002 / Prueba123!

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Limpieza, en orden inverso a las claves foráneas
DELETE FROM PASAPORTE;
DELETE FROM DATOS_TUTOR;
DELETE FROM SOLICITUD;
DELETE FROM USUARIO;
DELETE FROM EMPLEADO;

-- Empleados
-- El EMP_NUM 1 debe existir: Web asigna empNum = 1 a las solicitudes que crea.
SET IDENTITY_INSERT EMPLEADO ON;
INSERT INTO EMPLEADO (EMP_NUM, EMP_NOMBRE, EMP_APELLIDO, EMP_USUARIO, EMP_CLAVE, EMP_CEDULA, EMP_FECHA_INGRESO, EMP_SEXO, EMP_ROL) VALUES
    (1, 'Ana',   'Administradora', 'admin',  'Admin123!',  '900000001', '2024-01-15', 'F', 'admin'),
    (2, 'Carlos','Cajero',         'cajero', 'Cajero123!', '900000002', '2024-03-01', 'M', 'cajero');
SET IDENTITY_INSERT EMPLEADO OFF;

-- Ciudadanos
SET IDENTITY_INSERT USUARIO ON;
INSERT INTO USUARIO (USU_NUM, USU_NOMBRE, USU_APELLIDO, USU_CEDULA, USU_CLAVE, USU_SEXO) VALUES
    (1, 'Juan',  'Pérez', '100000001', 'Prueba123!', 'M'),
    (2, 'María', 'Gómez', '100000002', 'Prueba123!', 'F');
SET IDENTITY_INSERT USUARIO OFF;

-- Solicitudes en distintos estados del flujo
SET IDENTITY_INSERT SOLICITUD ON;
INSERT INTO SOLICITUD (SOL_NUMERO, SOL_CEDULA, SOL_CORREO, SOL_TELEFONO, SOL_OFICINA, SOL_RAZON, SOL_NOMBRE, SOL_APELLIDO, SOL_DIRECCION,
                       SOL_FECHA_NACIMIENTO, SOL_LUGAR_NACIMIENTO, SOL_PAIS_NACIMIENTO, SOL_SEXO, SOL_TIPO, SOL_MOTIVO_RENOVACION, SOL_ESTADO, USU_NUM, EMP_NUM) VALUES
    -- Pasaporte ya entregado
    (1, '100000001', 'juan.perez@example.com',  '555-0101', 'Oficina Central', 'Turismo',  'Juan',  'Pérez', 'Calle Falsa 123',
        '1990-05-20', 'Santo Domingo', 'DOM - Dominicana', 'M', 'Normal',  'Primera vez', 'Aprobada',  1, 1),
    -- Recién creada, pendiente de revisión
    (2, '100000001', 'juan.perez@example.com',  '555-0101', 'Oficina Central', 'Trabajo',  'Juan',  'Pérez', 'Calle Falsa 123',
        '1990-05-20', 'Santo Domingo', 'DOM - Dominicana', 'M', 'Express', 'Expiracion',  'Pendiente', 1, 1),
    -- Aprobada, pasaporte por imprimir
    (3, '100000002', 'maria.gomez@example.com', '555-0102', 'Oficina Norte',   'Estudios', 'María', 'Gómez', 'Avenida Siempre Viva 742',
        '1985-11-02', 'Santiago',      'DOM - Dominicana', 'F', 'Normal',  'Perdida',     'Aprobada',  2, 2),
    -- Solicitud de un menor, tramitada por su madre (tutora)
    (4, '100000003', 'maria.gomez@example.com', '555-0102', 'Oficina Norte',   'Turismo',  'Lucas', 'Gómez', 'Avenida Siempre Viva 742',
        '2015-07-10', 'Santiago',      'DOM - Dominicana', 'M', 'Menor',   'Primera vez', 'Enviada',   2, 2);
SET IDENTITY_INSERT SOLICITUD OFF;

SET IDENTITY_INSERT DATOS_TUTOR ON;
INSERT INTO DATOS_TUTOR (TUT_NUMERO, SOL_NUMERO, TUT_NOMBRE, TUT_APELLIDO, TUT_DIRECCION, TUT_FECHA_NACIMIENTO, TUT_PAIS_NACIMIENTO) VALUES
    (1, 4, 'María', 'Gómez', 'Avenida Siempre Viva 742', '1985-11-02', 'DOM - Dominicana');
SET IDENTITY_INSERT DATOS_TUTOR OFF;

SET IDENTITY_INSERT PASAPORTE ON;
INSERT INTO PASAPORTE (PAS_NUMERO, SOL_NUMERO, USU_NUM, PAS_CODIGO_PAIS, PAS_NACIONALIDAD, PAS_FECHA_EXPEDICION, PAS_FECHA_EXPIRACION, PAS_ESTADO) VALUES
    (1, 1, 1, 'DOM', 'Dominicana', '2025-02-10', '2031-02-10', 'Entregado'),
    (2, 3, 2, 'DOM', 'Dominicana', '2026-11-20', '2032-11-20', 'Por imprimir');
SET IDENTITY_INSERT PASAPORTE OFF;

COMMIT TRANSACTION;

PRINT 'Datos de prueba cargados en ' + DB_NAME();
