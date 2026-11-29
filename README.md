# TechRepairCR

<p align="center">
  <img src="docs/techrepair-home.png" alt="Pantalla de inicio de TechRepairCR con el titular 'Órdenes de reparación y clientes del taller', los botones Ver órdenes y Ver clientes, y una ficha de ejemplo de orden en estado En reparación" width="900">
</p>

Aplicación web para gestionar clientes y órdenes de reparación de un taller. Permite registrar clientes, crear órdenes de servicio, seguir su estado desde que el equipo ingresa hasta que se entrega y consultar todo desde una sola interfaz.

Es un proyecto académico.

## Tecnologías

- C# y .NET 10 (`net10.0`)
- ASP.NET Core MVC con vistas Razor
- ASP.NET Core Web API
- Entity Framework Core 10 (Code First con migraciones)
- SQL Server LocalDB
- ASP.NET Core Identity (autenticación)
- Bootstrap
- jQuery y AJAX

## Arquitectura

```
Controller MVC / API Controller -> Service -> Repository -> Entity Framework Core -> SQL Server
```

- **Controllers**: reciben la solicitud y devuelven una vista (MVC) o JSON (API).
- **Services**: contienen las reglas de negocio.
- **Repositories**: acceso a datos a través de `ApplicationDbContext`.
- **Excepciones de negocio**: `RecursoNoEncontradoException`, `ValidacionNegocioException` y `ConflictoNegocioException`.
- Los servicios y repositorios se registran por inyección de dependencias en `Program.cs`.

## Funcionalidades principales

- Registro e inicio de sesión de usuarios con Identity.
- CRUD de clientes con vistas Razor.
- Registro de órdenes de servicio con un formulario MVC.
- Listado de órdenes consumiendo la Web API con AJAX.
- Edición, eliminación y avance de estado de órdenes sin recargar la página.
- Filtro por estado y contadores por estado.
- Página de inicio con una ficha de ejemplo y página de privacidad.

## Clientes

CRUD completo en `ClientesController`: listar, ver detalles, crear, editar y eliminar. Los datos son nombre, teléfono y correo opcional.

**Restricción de eliminación:** un cliente que tiene órdenes asociadas no se puede eliminar. La regla se aplica en dos niveles:

- `ClienteService.EliminarAsync` lanza `ConflictoNegocioException` si el cliente tiene órdenes.
- La relación Orden-Cliente usa `DeleteBehavior.Restrict` en la base de datos.

El mensaje se muestra en la lista de clientes: "No se puede eliminar el cliente porque tiene órdenes de servicio asociadas."

## Órdenes y reglas de negocio

Cada orden tiene cliente, tipo de servicio, equipo, descripción del problema, costo estimado, estado, fecha de ingreso y fecha de entrega.

Reglas implementadas en `OrdenService`:

- **Crear:** la orden nace en estado `Pendiente`, con `FechaIngreso` igual a la fecha actual y sin `FechaEntrega`. El cliente y el tipo de servicio deben existir.
- **Validaciones:** el equipo y la descripción del problema son obligatorios, y el costo estimado debe ser mayor a cero.
- **Editar:** solo cambian cliente, tipo de servicio, equipo, descripción y costo. El estado y las fechas no se modifican por esta vía.
- **Eliminar:** solo se permite si la orden está en `Pendiente`. En otro estado se responde con conflicto (409).
- **Avanzar estado:** cambia al siguiente estado en orden fijo. Al pasar a `Entregado` se registra `FechaEntrega`. Una orden ya entregada no puede avanzar (409).

### Estados

| Estado | Texto en pantalla | Siguiente |
| --- | --- | --- |
| `Pendiente` | Pendiente | En reparación |
| `EnReparacion` | En reparación | Reparado |
| `Reparado` | Reparado | Entregado |
| `Entregado` | Entregado | No avanza |

## Interfaz de órdenes con AJAX

La vista `Ordenes/Index` y el script `wwwroot/js/ordenes.js` consumen la Web API con jQuery:

- Consulta de todas las órdenes al cargar la página.
- Filtro por estado sin recargar.
- Contadores por estado que se recalculan con cada consulta.
- Botón **Avanzar estado** mientras la orden no esté entregada.
- Botón **Editar** en cada orden, con un modal. Solo permite modificar equipo, descripción y costo estimado. El cliente y el tipo de servicio se muestran sin poder cambiarse desde esta pantalla.
- Botón **Eliminar** solo en órdenes `Pendiente`, con confirmación previa en un modal.
- Mensajes de éxito o error sin recargar la página y tabla actualizada tras cada operación.
- El costo se muestra en colones, por ejemplo `₡25 000`.

El registro de una orden nueva se hace con el formulario MVC en `Ordenes/Create`.

## Seguridad

- `ClientesController`, `OrdenesController` y `OrdenesApiController` tienen `[Authorize]`: hay que iniciar sesión para usar las funciones de gestión.
- Los formularios MVC usan `[ValidateAntiForgeryToken]`.
- En las rutas `/api`, un usuario sin sesión recibe `401` y uno sin permiso recibe `403`, en lugar de una redirección a la página de login.
- La configuración actual exige cuenta confirmada (`RequireConfirmedAccount = true`).
- El proyecto no define roles: la autorización es solo "usuario autenticado".

## Manejo de excepciones y códigos HTTP

`ApiExceptionFilter` traduce las excepciones de la API a respuestas `ProblemDetails`:

| Situación | Código |
| --- | --- |
| Lectura, actualización o eliminación correcta | `200 OK` |
| Orden creada | `201 Created` |
| Datos inválidos (validación del modelo o de negocio) | `400 Bad Request` |
| Sin sesión iniciada | `401 Unauthorized` |
| Sin permiso | `403 Forbidden` |
| Recurso no encontrado | `404 Not Found` |
| Conflicto de negocio (eliminar orden no pendiente, avanzar una orden entregada) | `409 Conflict` |
| Error inesperado | `500 Internal Server Error` con un mensaje genérico |

En un error inesperado el detalle completo solo se escribe en el log del servidor y no se devuelve al cliente. Fuera del entorno de desarrollo, la aplicación usa la página `/Home/Error`.

## Endpoints de `/api/ordenes`

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/ordenes` | Lista todas las órdenes |
| `GET` | `/api/ordenes/{id}` | Obtiene una orden por id |
| `POST` | `/api/ordenes` | Crea una orden (nace en `Pendiente`) |
| `PUT` | `/api/ordenes/{id}` | Actualiza los datos de una orden (no cambia estado ni fechas) |
| `DELETE` | `/api/ordenes/{id}` | Elimina una orden, solo si está `Pendiente` |
| `PUT` | `/api/ordenes/{id}/estado` | Avanza la orden al siguiente estado |

Cuerpo de `POST` y `PUT /api/ordenes/{id}`:

```json
{
  "clienteId": 1,
  "tipoServicioId": 2,
  "equipo": "Laptop Lenovo ThinkPad T14",
  "descripcionProblema": "La pantalla no enciende",
  "costoEstimado": 45000
}
```

Todos los endpoints requieren sesión iniciada.

## Migraciones y datos iniciales

Las migraciones están en `TechRepairCR/Data/Migrations`:

1. `CreateIdentitySchema`: tablas de Identity.
2. `AddTechRepairModels`: clientes, tipos de servicio y órdenes.
3. `RestrictClienteDelete`: restringe la eliminación de clientes con órdenes.
4. `SeedTiposServicio`: datos iniciales.

La migración `SeedTiposServicio` inserta estos registros en `TiposServicio`:

| Id | Nombre |
| --- | --- |
| 1 | Diagnóstico |
| 2 | Reparación de hardware |
| 3 | Reparación de software |
| 4 | Mantenimiento preventivo |

## Estructura principal del proyecto

```
TechRepairCR/
├── docs/
│   └── techrepair-home.png
├── README.md
└── TechRepairCR/                  (solución: TechRepairCR.slnx)
    └── TechRepairCR/              (proyecto web)
        ├── Controllers/
        │   ├── Api/OrdenesApiController.cs
        │   ├── ClientesController.cs
        │   ├── OrdenesController.cs
        │   └── HomeController.cs
        ├── Services/
        ├── Repositories/
        ├── Models/                (incluye ViewModels)
        ├── Dtos/
        ├── Exceptions/
        ├── Filters/ApiExceptionFilter.cs
        ├── Data/
        │   ├── ApplicationDbContext.cs
        │   └── Migrations/
        ├── Views/
        ├── Areas/Identity/
        ├── wwwroot/
        │   ├── css/site.css
        │   └── js/ordenes.js
        ├── Program.cs
        └── appsettings.json
```

## Cómo ejecutar el proyecto

Requisitos: Visual Studio con soporte para .NET 10 y SQL Server LocalDB (viene con la carga de trabajo de desarrollo de ASP.NET).

1. Clonar el repositorio:

   ```
   git clone https://github.com/Cordero-Jose/TechRepairCR.git
   cd TechRepairCR
   ```

2. Abrir `TechRepairCR/TechRepairCR.slnx` en Visual Studio.
3. Restaurar dependencias: clic derecho en la solución y **Restaurar paquetes NuGet**. Visual Studio también lo hace al compilar.
4. Comprobar la cadena de conexión `DefaultConnection` en `TechRepairCR/TechRepairCR/appsettings.json`. Por defecto apunta a `(localdb)\mssqllocaldb`.
5. Abrir **Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes**, seleccionar `TechRepairCR` como proyecto predeterminado y ejecutar:

   ```
   Update-Database
   ```

6. Ejecutar la aplicación con **F5** o **Ctrl+F5**.
7. Registrar un usuario desde **Registrarse** e iniciar sesión para acceder a Clientes y Órdenes.

Equivalente desde la terminal, dentro de `TechRepairCR/TechRepairCR`:

```
dotnet restore
dotnet ef database update
dotnet run
```

`dotnet ef` requiere la herramienta `dotnet-ef` instalada.
