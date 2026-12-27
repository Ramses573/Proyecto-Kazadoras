# Proyecto Kazadoras · Gestión de transporte

**Aplicación de escritorio para administrar una flota de autobuses.** Conecta el registro de vehículos, socios propietarios, choferes y revisiones en una sola herramienta.

## Qué problema resuelve

Cuando los datos de la flota están dispersos, cuesta responder preguntas sencillas como quién conduce un autobús, quién es su propietario y cuál fue el resultado de su última revisión. Kazadoras relaciona esos datos por vehículo y permite encontrarlos desde la misma aplicación.

## Cómo funciona la gestión de transporte

1. **Registrar socios y choferes.** Se crea el registro de las personas que luego se pueden seleccionar desde el formulario del autobús.
2. **Dar de alta y asignar un autobús.** Se indica el código, la placa y el tipo de vehículo, y se seleccionan el socio propietario y el chofer. La lógica valida el formato de la placa, comprueba que ambos registros existan y evita códigos o placas duplicados al registrar.
3. **Consultar la flota.** Se puede buscar el vehículo por código o ver las unidades relacionadas con un chofer o socio.
4. **Registrar revisiones.** Se selecciona el autobús y se indica la fecha, el tipo de revisión y el resultado. El sistema valida los campos y permite filtrar el historial por unidad para consultar revisiones aprobadas, rechazadas o pendientes.

[Reglas para autobuses](CapaNegocio/LogicaAutobuses.cs) · [Consulta de asignaciones](CapaPresentacion/FormVerBusAsignado.cs) · [Reglas para revisiones](CapaNegocio/LogicaRevisiones.cs)

## Capturas

| Gestión de autobuses | Gestión de revisiones |
| --- | --- |
| ![Formulario de autobuses con selección de chofer y socio](docs/capturas/autobuses.png) | ![Formulario de revisiones y listado por código de autobús](docs/capturas/revisiones.png) |

Capturas de los formularios Windows Forms con datos ficticios de demostración.

## Mi aporte · Ramses573

Desarrollé el proyecto en equipo con Mathiew López Sanchez. La pantalla «Acerca de» acredita a ambos desarrolladores. Publiqué la implementación y el script de datos de prueba en GitHub. El historial público comienza con una entrega conjunta, por lo que los enlaces al código muestran el alcance del trabajo compartido.

[Créditos en la aplicación](CapaPresentacion/AcercaDe.Designer.cs) · [Publicación inicial](https://github.com/Ramses573/Proyecto-Kazadoras/commit/8df4edf) · [Datos de prueba](InsertarDatosPrueba.sql)

## Arquitectura y tecnología

| Capa | Responsabilidad |
| --- | --- |
| [Presentación](CapaPresentacion/) | Formularios Windows Forms para administrar y consultar la flota. |
| [Negocio](CapaNegocio/) | Validaciones de registro, relaciones entre entidades y reglas de revisiones. |
| [Datos](CapaDatos/) | Acceso a SQL Server mediante Entity Framework Core. |
| [Entidades](CapaEntidades/) | Modelos de usuarios, socios, choferes, autobuses y revisiones. |

## Ejecutar en Windows

1. Instala el SDK de .NET 8 y SQL Server. La configuración incluida usa SQL Server Express y la base `TransporteDB`.
2. Prepara una base de desarrollo compatible con [TransporteContext](CapaDatos/TransporteContext.cs). Una vez creado el esquema, puedes cargar los registros ficticios con [InsertarDatosPrueba.sql](InsertarDatosPrueba.sql).
3. Abre [Proyecto_Kazadoras.sln](Proyecto_Kazadoras.sln) en Visual Studio e inicia el proyecto `CapaPresentacion`.
