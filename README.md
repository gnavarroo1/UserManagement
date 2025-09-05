# User Management API

API RESTful para gestión de usuarios desarrollada con ASP.NET Core 8.0 y Entity Framework Core con soporte para múltiples proveedores de bases de datos.

## Características

- **Framework**: ASP.NET Core 8.0
- **Base de datos**: Entity Framework Core con soporte para múltiples proveedores:
  - In-Memory Database (desarrollo)
  - SQL Server
  - SQLite
  - MySQL
  - PostgreSQL
  - MongoDB
- **Middleware personalizado**:
  - Manejo de errores
  - Autenticación por token
  - Logging de solicitudes
- **Documentación**: Swagger/OpenAPI
- **Logging**: Integrado con ILogger
- **Validación**: Data Annotations
- **CORS**: Configurado para desarrollo
- **Paginación**: Implementada en consultas de usuarios

## Endpoints Disponibles

### Usuarios

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/users` | Obtener todos los usuarios |
| GET | `/api/users/{id}` | Obtener usuario por ID |
| POST | `/api/users` | Crear nuevo usuario |
| PUT | `/api/users/{id}` | Actualizar usuario existente |
| DELETE | `/api/users/{id}` | Eliminar usuario |

## Modelo de Usuario

```json
{
  "id": 1,
  "firstName": "Juan",
  "lastName": "Pérez",
  "email": "juan.perez@email.com",
  "phoneNumber": "+1234567890",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

## Validaciones

- **FirstName**: Requerido, máximo 100 caracteres
- **LastName**: Requerido, máximo 100 caracteres
- **Email**: Requerido, formato de email válido, único, máximo 255 caracteres
- **PhoneNumber**: Opcional, formato de teléfono válido, máximo 20 caracteres

## Manejo de Errores

- **400 Bad Request**: Datos de entrada inválidos
- **401 Unauthorized**: Token de autenticación inválido o faltante
- **404 Not Found**: Usuario no encontrado
- **409 Conflict**: Email ya existe
- **500 Internal Server Error**: Error del servidor

## Autenticación

La API utiliza autenticación basada en tokens:

- Los endpoints públicos no requieren autenticación
- Los endpoints protegidos requieren un token válido en el encabezado de autorización
- El token debe enviarse en el formato: `Authorization: Bearer {token}`

## Swagger UI

La documentación interactiva está disponible en:
- **Desarrollo**: `https://localhost:7000` o `http://localhost:5000`

## Estructura del Proyecto

```
UserManagementAPI/
├── Configuration/
│   └── DatabaseConfiguration.cs
├── Controllers/
│   └── UsersController.cs
├── Data/
│   └── UserManagementDbContext.cs
├── Enums/
│   └── DatabaseProvider.cs
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── TokenAuthenticationMiddleware.cs
├── Models/
│   ├── MongoUser.cs
│   └── User.cs
├── Services/
│   ├── BaseDatabaseService.cs
│   ├── DatabaseServiceFactory.cs
│   ├── IDatabaseService.cs
│   └── Providers/
│       ├── InMemoryDatabaseService.cs
│       ├── MongoDbDatabaseService.cs
│       ├── MySqlDatabaseService.cs
│       ├── PostgreSqlDatabaseService.cs
│       ├── SqlServerDatabaseService.cs
│       └── SqliteDatabaseService.cs
├── Program.cs
├── Properties/
│   └── launchSettings.json
├── UserManagementAPI.csproj
└── appsettings.json
```

## Tecnologías Utilizadas

- **.NET 8.0**: Framework principal
- **Entity Framework Core 8.0**: ORM para acceso a datos
- **MongoDB.Driver**: Soporte para MongoDB
- **Swagger/OpenAPI**: Documentación de API
- **Múltiples proveedores de bases de datos**:
  - Microsoft.EntityFrameworkCore.InMemory
  - Microsoft.EntityFrameworkCore.SqlServer
  - Microsoft.EntityFrameworkCore.Sqlite
  - Pomelo.EntityFrameworkCore.MySql
  - Npgsql.EntityFrameworkCore.PostgreSQL
  - MongoDB.Driver
- **Patrón Factory**: Para la creación de servicios de base de datos
- **Middleware personalizado**: Para manejo de errores, autenticación y logging
- **Data Annotations**: Validación de modelos
- **ILogger**: Sistema de logging integrado

## Ejemplos de Uso con cURL

### Crear Usuario
```bash
curl -X POST "https://localhost:7000/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Juan",
    "lastName": "Pérez",
    "email": "juan.perez@email.com",
    "phoneNumber": "+1234567890"
  }'
```

### Obtener Todos los Usuarios
```bash
curl -X GET "https://localhost:7000/api/users"
```

### Obtener Usuario por ID
```bash
curl -X GET "https://localhost:7000/api/users/1"
```

### Actualizar Usuario
```bash
curl -X PUT "https://localhost:7000/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "firstName": "Juan Carlos",
    "lastName": "Pérez",
    "email": "juan.carlos.perez@email.com",
    "phoneNumber": "+1234567890"
  }'
```

### Eliminar Usuario
```bash
curl -X DELETE "https://localhost:7000/api/users/1"
```