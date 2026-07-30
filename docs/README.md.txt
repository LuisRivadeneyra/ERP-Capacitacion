# Documentación Técnica

Esta carpeta contiene la documentación técnica del proyecto, diagramas de arquitectura y capturas de pantalla que facilitan la comprensión del funcionamiento del sistema.

---

# Contenido

## Arquitectura

Documentación relacionada con la arquitectura del proyecto.

Ejemplos:

- Arquitectura Backend
- Arquitectura General
- Flujo de comunicación entre Angular, ASP.NET Core y PostgreSQL

---

## Capturas de pantalla

Las capturas muestran el funcionamiento de la aplicación y de la API.

Actualmente incluyen:

- Arquitectura Backend
- Frontend Angular
- Swagger
- Listado de Usuarios
- Validaciones

---

# Arquitectura General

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

# Backend

La API fue desarrollada utilizando ASP.NET Core 8 siguiendo una arquitectura por capas.

Capas implementadas:

- Controllers
- Logic
- Data
- Entities

La documentación de los endpoints se encuentra disponible mediante Swagger.

---

# Frontend

El cliente fue desarrollado utilizando Angular.

La estructura principal incluye:

- Components
- Services
- Models
- Routing

La aplicación consume la API REST desarrollada en ASP.NET Core.

---

# Base de datos

La base de datos fue desarrollada en PostgreSQL.

Incluye:

- Esquema
- Tablas
- Funciones PL/pgSQL
- Datos de ejemplo
- Consultas de prueba

---

# API REST

Los servicios implementados permiten realizar operaciones CRUD sobre los módulos desarrollados.

Operaciones disponibles:

- GET
- POST
- PUT
- DELETE

Los endpoints pueden consultarse mediante Swagger.

---

# Objetivo

La finalidad de esta documentación es complementar el código fuente del proyecto y facilitar la comprensión de su arquitectura, funcionamiento e implementación.