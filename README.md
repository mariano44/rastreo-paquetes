# Rastreo de paquetes

Sistema pequeño de paquetería: el personal registra envíos y actualiza su estado, y el cliente consulta su guía en una página pública.

**Sitio en línea:** https://rastreo-paquetes-8vhu.onrender.com (si está dormido, la primera carga tarda cerca de un minuto)

**Tecnologías:** C# con ASP.NET Core (.NET 10), PostgreSQL con Entity Framework Core, React con TypeScript.

![Panel con entregas por día y envíos atrasados](capturas/panel.png)

## Qué hace

- Inicio de sesión con dos roles. El operador maneja clientes y envíos; el administrador, además, usuarios y sucursales.
- Registro de envíos con número de guía automático.
- Cambios de estado con historial: recibido, en tránsito, en reparto, entregado o con incidencia.
- Rastreo público por guía, sin nombres, teléfonos, direcciones ni notas internas.
- Panel con entregas por día y envíos atrasados.

| Rastreo público | Detalle del envío |
|---|---|
| ![Rastreo público](capturas/rastreo.png) | ![Detalle](capturas/detalle.png) |

| Lista de envíos | Administración |
|---|---|
| ![Envíos](capturas/envios.png) | ![Administración](capturas/administracion.png) |

## Ejecutarlo en Windows

Necesitas el SDK de .NET 10, Node.js y PostgreSQL. Usa una ruta corta, como `C:\dev\rastreo-paquetes`: algunas herramientas fallan cuando la ruta pasa de 260 caracteres.

1. Crea el usuario y las bases locales, una sola vez. Pide la contraseña de `postgres`:

   ```powershell
   & "C:\Program Files\PostgreSQL\18\bin\psql.exe" -h localhost -U postgres -f backend/crear-base-local.sql
   ```

2. Arranca la API. Crea las tablas y los datos de ejemplo por sí sola:

   ```powershell
   dotnet run --project backend/Rastreo.Api
   ```

3. En otra terminal, arranca las pantallas:

   ```powershell
   cd frontend; npm install; npm run dev
   ```

4. Abre http://localhost:5173. Las cuentas de ejemplo están en `backend/Rastreo.Api/appsettings.Development.json`.

## Pruebas

```powershell
dotnet test backend
```

Arrancan la API completa contra PostgreSQL, en la base `rastreo_pruebas`, que se vacía en cada ejecución. Cubren permisos, validaciones, historial, privacidad del rastreo, panel y cambios simultáneos.

## Cómo está organizado

| Carpeta | Contenido |
|---|---|
| `backend/Rastreo.Api/Models` | Las cinco tablas como clases de C# |
| `backend/Rastreo.Api/Data` | Conexión, relaciones, migraciones y datos iniciales |
| `backend/Rastreo.Api/Dtos` | Lo que la API recibe y devuelve |
| `backend/Rastreo.Api/Services` | Guías, reglas de estado, fechas y tokens |
| `backend/Rastreo.Api/Controllers` | Las rutas de la API |
| `backend/Rastreo.Tests` | Pruebas |
| `frontend/src` | Pantallas |

```mermaid
erDiagram
    clientes ||--o{ envios : envia
    sucursales ||--o{ envios : "origen y destino"
    envios ||--|{ eventos_envio : historial
    sucursales ||--o{ eventos_envio : ocurre_en
    usuarios ||--o{ eventos_envio : registra
```

Cambios de estado permitidos (`ReglasEstado.cs`):

```mermaid
stateDiagram-v2
    [*] --> Recibido
    Recibido --> EnTransito
    EnTransito --> EnReparto
    EnReparto --> Entregado
    Recibido --> Incidencia
    EnTransito --> Incidencia
    EnReparto --> Incidencia
    Incidencia --> EnTransito
    Incidencia --> EnReparto
    Entregado --> [*]
```

## Decisiones

- **Guía aleatoria.** Con números seguidos, cualquiera podría recorrer todos los envíos desde la página pública. Esa página también limita las consultas por minuto.
- **Reporte en SQL directo.** Las entregas por día usan `generate_series` para incluir los días en cero. Está en `PanelController.cs`.
- **Zona horaria.** Las fechas se guardan en UTC y los días se calculan con `ZonaHoraria`, que por defecto es `America/Mexico_City`.
- **Cambios simultáneos.** Si dos personas modifican el mismo envío a la vez, la segunda recibe un aviso y no pisa el cambio de la primera.

## Publicarlo en Render y Neon

El `Dockerfile` genera una sola imagen con la API y las pantallas. `render.yaml` describe el servicio.

1. En Neon, crea un proyecto en la región AWS US West (Oregon) y copia la conexión en formato **.NET**.
2. Sube este repositorio a GitHub.
3. En Render, elige **New > Blueprint** y conecta el repositorio.
4. Escribe los valores que pide:

| Variable | Valor |
|---|---|
| `ConnectionStrings__Rastreo` | La conexión de Neon: `Host=...;Database=...;Username=...;Password=...;SSL Mode=Require` |
| `AdminInicial__Correo` | Correo del primer administrador |
| `AdminInicial__Contrasena` | Una contraseña nueva y larga, distinta de la de desarrollo |

Render genera `Jwt__Llave` por su cuenta. La primera vez, la aplicación crea las tablas, el administrador y los envíos de ejemplo. Para empezar sin ejemplos, cambia `DatosDemo` a `"false"` en `render.yaml` antes de publicar.

En el plan gratuito, la aplicación se duerme sin visitas y la siguiente carga puede tardar cerca de un minuto.

En otro hospedaje con contenedores, usa el puerto 8080 y las mismas variables, más `Jwt__Llave` con un texto aleatorio de 32 caracteres o más. Usa `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` solo si hay un proxy delante.
