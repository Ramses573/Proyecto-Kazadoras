# Proyecto Kazadoras

Sistema de escritorio para la administracion de transporte, socios, conductores, autobuses y revisiones tecnicas.

## Funcionalidades

- Autenticacion y gestion de usuarios.
- Registro de socios y conductores.
- Administracion de autobuses y asignaciones.
- Control y consulta de revisiones.
- Perfiles de usuario y vistas de detalle.
- Carga de datos de demostracion mediante SQL.

## Arquitectura

- `CapaPresentacion`: interfaz Windows Forms.
- `CapaNegocio`: reglas y validaciones.
- `CapaDatos`: acceso y persistencia.
- `CapaEntidades`: modelos del dominio.

## Tecnologias

C#, .NET 8, Windows Forms, Entity Framework Core y SQL Server.

## Ejecucion

1. Instalar .NET 8 y SQL Server.
2. Configurar una base local de desarrollo.
3. Abrir `Proyecto_Kazadoras.sln` en Visual Studio.
4. Ejecutar el proyecto `CapaPresentacion`.

Los archivos de base de datos local y configuraciones personales se excluyen del repositorio.
