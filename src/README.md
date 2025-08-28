# Test Backend

Este proyecto es una API backend desarrollada en **.NET 9** que implementa el patrón **Vertical Slice Architecture** para una mejor separación de responsabilidades y escalabilidad. 

## Características principales

- **.NET 9**: Aprovecha las últimas características y mejoras de rendimiento del framework.
- **Vertical Slice Architecture**: Cada feature (slice) se implementa de forma independiente, agrupando comandos, queries, handlers y modelos relacionados, facilitando el mantenimiento y la evolución del sistema.
- **Entity Framework Core**: Acceso a datos con soporte para múltiples proveedores (PostgreSQL, InMemory para testing).
- **Testing**: Pruebas automatizadas con xUnit y pruebas de endpoints usando `WebApplicationFactory`.
- **OpenAPI/Swagger**: Documentación automática de la API.
- **CORS**: Configuración flexible para permitir el acceso desde diferentes orígenes.
- **Inyección de dependencias**: Servicios y casos de uso registrados para facilitar la extensibilidad y el testeo.
- **Semillas de datos**: Inicialización de datos de ejemplo para desarrollo y pruebas.

## Estructura del proyecto

- `Features/`: Cada carpeta representa un slice vertical (por ejemplo, CarBrands) con sus comandos, queries, modelos y lógica de negocio.
- `Database/`: Contexto de EF Core y migraciones.
- `Extensions/`: Métodos de extensión para configuración y utilidades.
- `UnitTestCarBrand/`: Pruebas unitarias y de integración para los endpoints principales.

## Cómo ejecutar

1. Clona el repositorio.
2. Restaura los paquetes NuGet.
3. Configura la cadena de conexión en `appsettings.json` si usas PostgreSQL.
4. Ejecuta el proyecto con Visual Studio 2022 o `dotnet run`.

## Pruebas

Ejecuta las pruebas con:
dotnet test

Esto ejecutará todos los tests unitarios y de integración definidos en el proyecto, asegurando la calidad y el correcto funcionamiento de los endpoints y la lógica de negocio.