# Base de Datos - ERP Demo

Este directorio contiene todos los scripts necesarios para crear y probar la base de datos del proyecto.

## Requisitos

- PostgreSQL 16 o superior.
- Permisos para crear esquemas, tablas y funciones.

## Estructura

| Archivo | Descripción |
|---------|-------------|
| 01_CreateSchema.sql | Crea el esquema de la base de datos. |
| 02_CreateTables.sql | Crea todas las tablas del sistema. |
| 03_InsertSampleData.sql | Inserta datos de ejemplo para realizar pruebas. |
| 04_Functions | Contiene las funciones PL/pgSQL utilizadas por el sistema. |
| 05_TestQueries.sql | Consultas para validar el correcto funcionamiento de las funciones. |

## Orden de ejecución

1. Ejecutar `01_CreateSchema.sql`.
2. Ejecutar `02_CreateTables.sql`.
3. Ejecutar `03_InsertSampleData.sql`.
4. Ejecutar todos los scripts ubicados en la carpeta `04_Functions`.
5. Ejecutar `05_TestQueries.sql` para verificar el funcionamiento.

## Convención de nombres

Las funciones siguen la siguiente estructura:

```
cap_man_<entidad>_<acción>
```

Ejemplos:

- cap_man_usuario_lis
- cap_man_usuario_get
- cap_man_usuario_ins
- cap_man_usuario_upd
- cap_man_usuario_del

## Tecnologías

- PostgreSQL
- PL/pgSQL
