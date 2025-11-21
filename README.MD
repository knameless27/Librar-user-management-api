# LibraryUserManagementAPI

API de ejemplo en ASP.NET Core (C#) que implementa:
- Endpoints CRUD para `User` (GET, POST, PUT, DELETE)
- Validación de entrada con `DataAnnotations`
- Middleware de logging (RequestLoggingMiddleware)
- Middleware de autenticación simple (SimpleAuthMiddleware)
- Documentación con Swagger / OpenAPI

## Requisitos
- .NET 8 SDK (o .NET 6/7 con pequeños ajustes)

## Estructura
- `Program.cs` – configuración principal
- `Controllers/UsersController.cs` – endpoints CRUD
- `Models/User.cs` – modelo de dominio
- `Dtos/UserCreateDto.cs`, `Dtos/UserUpdateDto.cs` – DTOs de entrada
- `Repositories/IUserRepository.cs`, `Repositories/InMemoryUserRepository.cs` – persistencia en memoria
- `Middleware/RequestLoggingMiddleware.cs`, `Middleware/SimpleAuthMiddleware.cs` – middlewares
- `appsettings.json`, `appsettings.Development.json` – configuración (incluye `ApiKey`)

## Ejecutar localmente
1. `dotnet restore`
2. `dotnet run`
3. Abrir `https://localhost:5001/swagger` (o la URL que indique la salida) para ver Swagger y probar los endpoints.

## Subir al repo
1. `git init`
2. `git add .`
3. `git commit -m "Initial commit"`
4. Crear repo en GitHub y seguir las instrucciones para subir (o `git remote add origin <url>` y `git push -u origin main`)

## Notas
- La autenticación es simple (header `X-API-KEY`). Cambialo por JWT o similar en producción.
- Para persistencia real, reemplaza `InMemoryUserRepository` por EF Core o cualquier DB.

