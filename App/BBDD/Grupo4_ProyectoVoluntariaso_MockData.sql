USE [PROYECTOINTER]
GO

-- 1. MAESTROS: CICLOS, ODS, HABILIDADES E INTERESES
INSERT INTO [dbo].[CICLOS] ([CURSO], [NOMBRE]) VALUES 
(1, 'ASIR - Administración de Sistemas Informáticos en Red'),
(2, 'DAW - Desarrollo de Aplicaciones Web'),
(1, 'DAM - Desarrollo de Aplicaciones Multiplataforma');

INSERT INTO [dbo].[ODS] ([nombre], [descripcion], [color]) VALUES 
('Fin de la pobreza', 'Poner fin a la pobreza en todas sus formas', '#E5243B'),
('Hambre cero', 'Poner fin al hambre y lograr la seguridad alimentaria', '#DDA63A'),
('Educación de Calidad', 'Garantizar una educación inclusiva', '#C5192D'),
('Acción por el clima', 'Combatir el cambio climático y sus efectos', '#3F7E44');

INSERT INTO [dbo].[HABILIDADES] ([nombre]) VALUES ('Programación'), ('Trabajo en equipo'), ('Idiomas'), ('Comunicación'), ('Liderazgo');
INSERT INTO [dbo].[INTERESES] ([nombre]) VALUES ('Medio Ambiente'), ('Tecnología'), ('Enseñanza'), ('Cuidado Animal'), ('Mayores');
INSERT INTO [dbo].[NECESIDADES] ([nombre]) VALUES ('Material escolar'), ('Herramientas limpieza'), ('Ropa'), ('Alimentos');

-- 2. ORGANIZACIONES (Cumpliendo la regla CIFSRULE: Letra + 8 números)
INSERT INTO [dbo].[ORGANIZACIONES] ([CIF], [NOMBRE], [EMAIL], [PASSWORD], [SECTOR], [DIRECCION], [LOCALIDAD], [CP], [DESCRIPCION], [CONTACTO], [ESTADO])
VALUES 
('A12345678', 'EcoSalva', 'info@ecosalva.org', 'securepass1', 'Medio Ambiente', 'Calle Verde 10', 'Madrid', '28001', 'Protección de ecosistemas locales', 'Ana Silva', 'ACTIVA'),
('B87654321', 'EducaTodo', 'contacto@educatodo.es', 'securepass2', 'Educación', 'Av. Saber 5', 'Barcelona', '08005', 'Refuerzo escolar gratuito', 'Luis Peña', 'ACTIVA');

-- 3. VOLUNTARIOS (Cumpliendo la regla NIFSRULE: 8 números + Letra)
INSERT INTO [dbo].[VOLUNTARIOS] ([DNI], [NOMBRE], [APELLIDO1], [APELLIDO2], [CORREO], [PASSWORD], [ZONA], [FECHA_NACIMIENTO], [COCHE], [ESTADO_VOLUNTARIO], [CURSO_CICLOS], [NOMBRE_CICLOS])
VALUES 
('12345678Z', 'Carlos', 'Ruiz', 'Sánchez', 'carlos@mail.com', 'p1', 'Norte', '2001-05-20', 1, 'ACTIVO', 2, 'DAW - Desarrollo de Aplicaciones Web'),
('87654321X', 'Marta', 'Gómez', 'Pérez', 'marta@mail.com', 'p2', 'Sur', '1999-11-10', 0, 'ACTIVO', 1, 'ASIR - Administración de Sistemas Informáticos en Red'),
('11223344K', 'Elena', 'Torres', 'Blanco', 'elena@mail.com', 'p3', 'Centro', '2002-02-15', 0, 'ACTIVO', 1, 'DAM - Desarrollo de Aplicaciones Multiplataforma');

-- 4. ACTIVIDADES (Relacionadas con las Organizaciones)
INSERT INTO [dbo].[ACTIVIDADES] ([NOMBRE], [ESTADO], [ESTADO_APROBACION], [DIRECCION], [FECHA_INICIO], [FECHA_FIN], [MAX_PARTICIPANTES], [CIF_EMPRESA])
VALUES 
('Reforestación Urbana', 'Abierta', 'APROBADO', 'Parque Central', '2026-03-10 09:00', '2026-03-10 14:00', 25, 'A12345678'),
('Apoyo Python DAW', 'Abierta', 'APROBADO', 'Centro Social Joven', '2026-04-01 16:00', '2026-06-01 20:00', 5, 'B87654321');

-- 5. RELACIONES Y ASIGNACIONES
-- Habilidades de los Voluntarios
INSERT INTO [dbo].[VOLUNTARIOS_HABILIDADES] (DNI, HABILIDAD_ID) VALUES ('12345678Z', 1), ('12345678Z', 2), ('87654321X', 3);

-- Intereses de los Voluntarios
INSERT INTO [dbo].[VOLUNTARIOS_INTERESES] (DNI, INTERES_ID) VALUES ('12345678Z', 2), ('87654321X', 1), ('11223344K', 3);

-- Configuración de las Actividades (ODS, Habilidades requeridas y Necesidades)
INSERT INTO [dbo].[ACTIVIDADES_ODS] (CODACTIVIDAD, ODS_ID) VALUES (1, 4), (2, 3);
INSERT INTO [dbo].[ACTIVIDADES_HABILIDADES] (CODACTIVIDAD, HABILIDAD_ID) VALUES (1, 2), (2, 1);
INSERT INTO [dbo].[ACTIVIDADES_NECESIDADES] (CODACTIVIDAD, NECESIDAD_ID) VALUES (1, 2), (2, 1);

-- 6. INSCRIPCIONES (Relación Voluntarios con Actividades)
INSERT INTO [dbo].[INSCRIPCIONES] ([ESTADO], [DNI_VOLUNTARIO], [CODACTIVIDAD])
VALUES 
('CONFIRMADA', '12345678Z', 2),
('PENDIENTE', '87654321X', 1),
('PENDIENTE', '11223344K', 2);

GO
PRINT 'Script actualizado: Todos los registros insertados con éxito.';