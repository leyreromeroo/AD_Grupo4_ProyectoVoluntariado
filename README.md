# AD_Grupo4: Sistema de Gestión de Voluntariado "PROYECTOINTER"

Este proyecto consiste en el diseño y desarrollo de la capa de persistencia para una aplicación de escritorio desarrollada en C# utilizando .NET Framework y Windows Forms. La base de datos está optimizada para interactuar con la lógica de negocio de la aplicación mediante procedimientos almacenados y reglas de integridad.

## Funcionalidades de la Aplicación (Capa de Datos)

A continuación se describen las funcionalidades principales de la plataforma y su implementación técnica en SQL para dar soporte a la interfaz de Windows Forms:

### 1. Gestión de Usuarios y Autenticación
La aplicación gestiona perfiles diferenciados mediante el uso de reglas de validación que aseguran la calidad del dato antes de que llegue a la base de datos:
* Registro de Voluntarios: Implementa la regla NIFSRULE para validar el formato del DNI (8 dígitos y letra).
* Registro de Organizaciones: Utiliza la regla CIFSRULE para validar el formato del CIF (letra y 8 dígitos).
* Autenticación: La aplicación de C# realiza consultas sobre las tablas VOLUNTARIOS y ORGANIZACIONES para validar credenciales únicas.

### 2. Configuración de Perfiles Académicos
Para facilitar la selección en controles tipo ComboBox o ListBox en Windows Forms, la base de datos estructura la formación de los voluntarios:
* El sistema vincula a cada voluntario con un ciclo específico (ASIR, DAW, DAM) mediante una clave foránea compuesta hacia la tabla CICLOS.
* Esto permite realizar filtrados automáticos en la interfaz de C# para mostrar solo los candidatos adecuados según el curso y nombre del ciclo.

### 3. Panel de Gestión de Actividades
Las organizaciones pueden proponer proyectos cuyo ciclo de vida se controla desde la base de datos:
* Validación de Proyectos: Las actividades nacen con un ESTADO_APROBACION en 'PENDIENTE' por defecto.
* Control de Aforo: El campo MAX_PARTICIPANTES permite a la aplicación .NET validar si quedan plazas disponibles antes de procesar una nueva inscripción.
* Actualización Masiva: Mediante el procedimiento ActualizarEstadoActividad, la aplicación puede modificar el estado de los proyectos de forma eficiente.

### 4. Sistema de Matching (ODS y Habilidades)
La funcionalidad central de búsqueda y emparejamiento utiliza lógica de servidor para optimizar el rendimiento del cliente C#:
* Filtrado Avanzado: El procedimiento almacenado ODSYCICLO permite a la interfaz de Windows Forms obtener una lista de actividades que coincidan con el impacto social (ODS) y el perfil académico del alumno de forma instantánea.
* Competencias: Se gestionan relaciones muchos a muchos entre voluntarios, actividades y habilidades técnicas a través de tablas de unión dedicadas.

### 5. Inscripciones y Seguimiento
Cuando un usuario gestiona su participación desde un DataGridView o formulario de inscripción:
* Se registra la vinculación en la base de datos asociando el DNI del voluntario con el código de la actividad.
* El estado de la inscripción se gestiona de forma centralizada para que la aplicación refleje cambios de estado (Confirmada, Pendiente, etc.) en tiempo real.

### 6. Mantenimiento y Rendimiento del Sistema
Para asegurar que la aplicación de escritorio sea fluida y el almacenamiento eficiente:
* El procedimiento EliminarActividadesArchivadas limpia automáticamente los datos obsoletos de actividades con estado 'Archivada' y más de un año de antigüedad.
* Se han definido índices no agrupados en las columnas más consultadas, como el CIF de empresa en actividades, para minimizar los tiempos de respuesta de las consultas SQL desde .NET.

## Detalles del Entorno de Desarrollo

* Base de Datos: Microsoft SQL Server (v16.0 / Nivel de compatibilidad 160).
* Cliente: Aplicación de escritorio C# (.NET Framework).
* Interfaz: Windows Forms (WinForms).

## Autores
* Grupo 4 - Acceso a Datos
* Fecha: Enero 2026
