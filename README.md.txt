# ERP Capacitación

Sistema ERP desarrollado como proyecto de portafolio utilizando **ASP.NET Core 8**, **Angular** y **PostgreSQL**.

El proyecto implementa una arquitectura por capas y una API REST documentada con Swagger, consumida desde una aplicación Angular.

---

# Tecnologías

## Backend

- ASP.NET Core 8 Web API
- C#
- Entity Framework Core
- Arquitectura por capas
- Swagger / OpenAPI

## Frontend

- Angular
- TypeScript
- Bootstrap 5
- HTML5
- CSS3

## Base de datos

- PostgreSQL
- PL/pgSQL

---

# Funcionalidades

## Gestión de Usuarios

- Listado de usuarios
- Búsqueda por ID
- Búsqueda por código
- Búsqueda por nombre
- Registro
- Edición
- Eliminación lógica

## API REST

- GET
- POST
- PUT
- DELETE

Documentada mediante Swagger.

---

# Arquitectura

```
Angular
      │
      ▼
ASP.NET Core Web API
      │
      ▼
PostgreSQL
```

---

# Estructura del proyecto

```
ERP-Capacitacion
│
├── backend
├── frontend
├── database
├── docs
├── README.md
└── LICENSE
```

---

# Instalación

## Backend

```bash
dotnet restore
dotnet run
```

## Frontend

```bash
npm install
ng serve
```

## Base de datos

Ejecutar los scripts contenidos en la carpeta `database` en el siguiente orden:

1. 01_CreateSchema.sql
2. 02_CreateTables.sql
3. 03_InsertSampleData.sql
4. 04_Functions
5. 05_TestQueries.sql

---

# Capturas del sistema

Las capturas se encuentran en:

```
docs/capturas_de_pantalla
```

Incluyen:

- Arquitectura del Backend
- Frontend Angular
- Swagger
- Listado de Usuarios
- Validaciones

---

# Objetivo

Este proyecto fue desarrollado como parte de mi portafolio profesional para demostrar conocimientos en:

- ASP.NET Core
- Angular
- PostgreSQL
- Arquitectura por capas
- Desarrollo de APIs REST
- Desarrollo Full Stack

---

# Autor

**Luis Rivadeneyra**