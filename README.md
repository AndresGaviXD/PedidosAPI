# PedidosAPI

API RESTful desarrollada en ASP.NET Core 7 para la gestión de pedidos, productos y clientes mediante Clean Architecture, autenticación basada en JWT con manejo de roles, y acceso a datos mediante Entity Framework Core con Fluent API sobre SQL Server

---

## Tabla de contenidos

- [Requisitos](#requisitos)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Configuración del entorno](#configuración-del-entorno)
- [Migraciones de base de datos](#migraciones-de-base-de-datos)
- [Ejecutar la API](#ejecutar-la-api)
- [Autenticación JWT](#autenticación-jwt)
- [Endpoints disponibles](#endpoints-disponibles)
- [Roles y permisos](#roles-y-permisos)
- [Ejemplos de uso](#ejemplos-de-uso)
- [Modelo relacional](#modelo-relacional)

---

## Requisitos

Para correr el proyecto se necesita lo siguiente:

| .NET SDK | 7.0 
| Visual Studio | 2022 
| SQL Server | Express 2019 
| EF Core CLI | 7.0 

---

## Estructura del proyecto

El proyecto lo desarrollé siguiendo los principios de Clean Architecture dividido en cuatro capas con responsabilidades claramente separadas

---

## Configuración del entorno

### 1. Cadena de conexión

Abre el archivo `src/PedidosAPI.WebAPI/appsettings.json` para ajustar la cadena de conexión como lo tengas configurado en tu SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PedidosDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "MiClaveSecretaSuperSegura2026PedidosAPI!",
    "Issuer": "PedidosAPI",
    "Audience": "PedidosAPIUsers"
  }
}
```

De ser el caso si requieres autenticación por el SQL Server, agrega esta linea y reemplaza el campo Password por la contraseña que tengas configurada

```
Server=localhost;Database=PedidosDB;User Id=sa;Password=Password;TrustServerCertificate=True;
```

### 3. Instalar EF Core CLI

```bash
dotnet tool install --global dotnet-ef
```

---

## Migraciones de base de datos

Ejecuta los siguientes comandos desde la raiz de la solución

```bash
dotnet ef migrations add InitialCreate \
  --project src/PedidosAPI.Infrastructure \
  --startup-project src/Pedidos.WebAPI

dotnet ef database update \
  --project src/PedidosAPI.Infrastructure \
  --startup-project src/Pedidos.WebAPI
```

## Ejecutar la API

cClic derecho en `PedidosAPI.WebAPI` > **Set as Startup Project** > `F5`.


## Autenticación JWT

La API usa autenticación basada en tokens JWT con soporte de roles. Todos los endpoints —excepto `POST /api/auth/login`— requieren un token válido en el header de la petición

### Credenciales de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `cliente` | `Cliente123!` | Cliente |

### Obtener el token

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}
```

Respuesta esperada:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "role": "Admin",
  "expiration": "2024-01-15T20:00:00Z"
}
```

### Usar el token en las peticiones

Agrega el siguiente header en cada request autenticado:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

En Swagger UI haz clic en el botón Authorize, ingresa `Bearer <tu_token>` y confirma.

---


## Roles y permisos

| Endpoint | Admin | Cliente |
|---|---|---|
| `POST /api/auth/login` | Permitido | Permitido |
| `POST /api/clientes` | Permitido | Denegado |
| `GET /api/productos` | Permitido | Permitido |
| `PUT /api/productos/{id}` | Permitido | Denegado |
| `POST /api/pedidos` | Permitido | Permitido |
| `GET /api/pedidos/{id}` | Permitido | Permitido |

---

## Ejemplos de uso

### Crear un cliente

```http
POST /api/clientes
Authorization: Bearer <token_admin>
Content-Type: application/json

{
  "nombre": "Ana García",
  "email": "ana@mail.com"
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "nombre": "Ana García",
  "email": "ana@mail.com",
  "fechaRegistro": "2024-01-15T10:30:00Z"
}
```

### Crear un pedido

```http
POST /api/pedidos
Authorization: Bearer <token>
Content-Type: application/json

{
  "clienteId": 1,
  "items": [
    { "productoId": 1, "cantidad": 2 },
    { "productoId": 3, "cantidad": 1 }
  ]
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "fechaPedido": "2024-01-15T10:35:00Z",
  "total": 5320000.00,
  "cliente": {
    "id": 1,
    "nombre": "Ana García",
    "email": "ana@mail.com",
    "fechaRegistro": "2024-01-15T10:30:00Z"
  },
  "productos": [
    {
      "productoId": 1,
      "nombreProducto": "Laptop Dell Inspiron",
      "cantidad": 2,
      "precioUnitario": 2500000.00,
      "subtotal": 5000000.00
    },
    {
      "productoId": 3,
      "nombreProducto": "Teclado Mecánico HyperX",
      "cantidad": 1,
      "precioUnitario": 320000.00,
      "subtotal": 320000.00
    }
  ]
}
```

### Actualizar un producto

```http
PUT /api/productos/1
Authorization: Bearer <token_admin>
Content-Type: application/json

{
  "precio": 2800000.00,
  "stock": 15
}
```

---

## Modelo relacional

```
Clientes
  Id             INT IDENTITY(1,1)  PK
  Nombre         NVARCHAR(150)      NOT NULL
  Email          NVARCHAR(200)      NOT NULL  UNIQUE
  FechaRegistro  DATETIME2          NOT NULL

Productos
  Id             INT IDENTITY(1,1)  PK
  Nombre         NVARCHAR(200)      NOT NULL
  Precio         DECIMAL(18,2)      NOT NULL
  Stock          INT                NOT NULL
  FechaCreacion  DATETIME2          NOT NULL

Pedidos
  Id             INT IDENTITY(1,1)  PK
  ClienteId      INT                NOT NULL  FK -> Clientes(Id)  ON DELETE RESTRICT
  FechaPedido    DATETIME2          NOT NULL
  Total          DECIMAL(18,2)      NOT NULL

PedidoProductos
  PedidoId       INT                NOT NULL  FK -> Pedidos(Id)   ON DELETE CASCADE
  ProductoId     INT                NOT NULL  FK -> Productos(Id) ON DELETE RESTRICT
  Cantidad       INT                NOT NULL
  PK compuesta: (PedidoId, ProductoId)
```


