# Lost & Found System — Diagramas de flujo

Documento de apoyo para exponer cómo funciona la aplicación.
Los diagramas están en formato **Mermaid**: se renderizan automáticamente en GitHub, VS Code
(extensión Markdown Preview Mermaid) y en https://mermaid.live (donde puedes exportarlos a PNG/SVG).

---

## 1. Recorrido del usuario (flujo principal)

```mermaid
flowchart TD
    Start([El usuario entra al sitio]) --> Home[Página de inicio<br/>estadísticas y objetos recientes]
    Home --> Browse{¿Qué desea hacer?}

    Browse -->|Explorar objetos| List[Listado público<br/>buscar y filtrar por categoría]
    List --> Details[Ver detalles de un objeto]
    Details --> Matches[Ver posibles coincidencias]

    Browse -->|Reportar un objeto| Auth{¿Tiene sesión iniciada?}
    Auth -->|No| Login[Registrarse o Iniciar sesión]
    Login --> Create[Formulario de reporte<br/>título, categoría, estado, lugar, foto]
    Auth -->|Sí| Create

    Create --> Validate{¿Datos e imagen válidos?}
    Validate -->|No| Create
    Validate -->|Sí| Save[(Guardar objeto en la base de datos)]
    Save --> Engine[[Motor de coincidencias automático]]
    Engine --> List

    Details --> Owner{¿Es el dueño<br/>del objeto?}
    Owner -->|Sí| Actions[Marcar como devuelto<br/>Yo mismo lo encontré<br/>Eliminar]
    Owner -->|No| ReadOnly[Solo lectura]

    Browse -->|Administrar| AdminCheck{¿Tiene rol Admin?}
    AdminCheck -->|No| Denied[Acceso denegado<br/>redirige a inicio de sesión]
    AdminCheck -->|Sí| Dash[Panel de administración<br/>KPIs, tasa de resolución, actividad]
    Dash --> Manage[Gestión de objetos<br/>filtrar y eliminar]
```

---

## 2. Motor de coincidencias (el corazón del sistema)

Cada vez que se publica un objeto, el sistema busca automáticamente su "pareja"
(un perdido contra los encontrados, o viceversa) y calcula un puntaje de similitud.

```mermaid
flowchart TD
    A([Nuevo objeto guardado]) --> B{¿Cuál es su estado?}
    B -->|Perdido| C[Buscar ENCONTRADOS<br/>de la misma categoría]
    B -->|Encontrado| D[Buscar PERDIDOS<br/>de la misma categoría]

    C --> E[Para cada candidato]
    D --> E
    E --> F[Calcular puntaje de similitud 0-100]
    F --> G[/Misma categoría +30<br/>Palabras del título +25<br/>Misma ubicación +25<br/>Palabras de la descripción +20/]
    G --> H{¿Puntaje mayor o igual a 50%?}
    H -->|No| E
    H -->|Sí| I{¿Ya existe esa coincidencia?}
    I -->|Sí| E
    I -->|No| J[(Registrar coincidencia<br/>estado: Pendiente)]
    J --> E
    E --> K([Fin del proceso])
```

---

## 3. Arquitectura técnica

```mermaid
flowchart LR
    subgraph Cliente
      Browser[Navegador<br/>vistas Razor + Bootstrap 5]
    end

    subgraph Servidor["Servidor ASP.NET Core 10 · Kestrel"]
      MW[Middleware<br/>Autenticación y Ruteo]
      Ctrl[Controladores<br/>Home · Items · Account · Admin]
      Svc[MatchingService<br/>lógica de coincidencias]
      Idn[ASP.NET Core Identity<br/>usuarios y roles]
    end

    DB[(Base de datos<br/>SQLite · app.db)]

    Browser <-->|HTTP| MW
    MW --> Ctrl
    Ctrl --> Svc
    Ctrl --> Idn
    Svc -->|EF Core| DB
    Idn -->|EF Core| DB
    Ctrl -->|EF Core| DB
```

---

## Guion sugerido para exponer (1-2 min)

1. **Qué resuelve:** conectar objetos perdidos con encontrados dentro de una comunidad.
2. **Tres roles:** visitante (solo explora), usuario registrado (reporta y gestiona sus objetos)
   y administrador (supervisa todo el sistema).
3. **Flujo central:** un usuario reporta un objeto → se valida → se guarda → el *motor de coincidencias*
   se ejecuta automáticamente y, si encuentra una pareja con ≥ 50% de similitud, la registra.
4. **Motor de coincidencias:** compara categoría, título, ubicación y descripción, asignando puntos.
5. **Panel admin:** métricas en tiempo real, tasa de resolución y actividad reciente.
6. **Tecnología:** ASP.NET Core MVC 10, Entity Framework Core y SQLite; autenticación con Identity.
