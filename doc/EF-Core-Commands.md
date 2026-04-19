# Entity Framework Core - Comandos Básicos

## Requisitos
Tener instalado `dotnet-ef` globalmente:
```bash
dotnet tool install --global dotnet-ef
```

---

## Configuración Requerida

### Variable de entorno (Windows)
```cmd
setx WEBAPI_PATH "E:\Documentos\desarrollo\CSharp\Autoevaluación\src\WebApi"
```

### Variable de entorno (PowerShell)
```powershell
$env:WEBAPI_PATH = "E:\Documentos\desarrollo\CSharp\Autoevaluación\src\WebApi"
```

### Variable de entorno (Linux/macOS)
```bash
export WEBAPI_PATH="/ruta/al/WebApi"
```

> **Importante:** Cerrar y reopen la terminal después de setear la variable, o usar el comando temporal `$env:WEBAPI_PATH = "..."` antes de ejecutar los comandos.

---

## Migraciones

### Crear nueva migración
```bash
dotnet ef migrations add <Nombre> --project "..\Infraestructure\Infraestructure.csproj"
dotnet ef migrations add InitialCreate --project "..\Infraestructure\Infraestructure.csproj"
```

### Aplicar migración
```bash
dotnet ef database update
dotnet ef database update <NombreMigracion>
```

### Revertir última migración
```bash
dotnet ef database update <NombreMigracionAnterior>
dotnet ef database update 0  # Revierte a estado inicial (borra todo)
```

### Listar migraciones
```bash
dotnet ef migrations list
```

### Eliminar última migración (sin aplicar)
```bash
dotnet ef migrations remove
```

---

## Base de datos

### Aplicar migraciones pendientes
```bash
dotnet ef database update
```

### Sincronizar esquema (sin migraciones)
```bash
dotnet ef dbcontext scaffold <ConnectionString> <Provider>
dotnet ef dbcontext scaffold "Data Source=cloudresources.db" Microsoft.EntityFrameworkCore.Sqlite -o Data
```

### Eliminar base de datos
```bash
dotnet ef database drop
```

### Ver estado de la base de datos
```bash
dotnet ef database info
```

---

## DbContext

### Escaffoldar DbContext desde base existente
```bash
dotnet ef dbcontext scaffold "<ConnectionString>" <Provider> -o Data -c AppDbContext

# Ejemplo completo
dotnet ef dbcontext scaffold "Data Source=cloudresources.db" Microsoft.EntityFrameworkCore.Sqlite -o Data -c AppDbContext
```

---

## Limpieza

### Borrar base de datos y migraciones
```bash
dotnet ef database drop
rm -rf Migrations/  # Linux/macOS
rmdir /s /q Migrations  # Windows
```

---

## Notas

- Los comandos EF deben ejecutarse desde la raíz del proyecto (donde está el .sln o .csproj raíz)
- Siempre usar `--project "..\Infraestructure\Infraestructure.csproj"` para ejecutar migraciones
- **Importante:** Setear la variable `WEBAPI_PATH` antes de ejecutar comandos EF
- La configuración de conexión se lee desde `WebApi/appsettings.json` (una sola fuente de verdad)