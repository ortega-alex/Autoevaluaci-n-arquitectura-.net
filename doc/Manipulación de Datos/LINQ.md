# LINQ (Language Integrated Query)

## ¿Qué es LINQ?

LINQ = Language INtegrated Query.
Es la capacidad de escribir consultas estilo SQL directamente en C#.

```csharp
// SIN LINQ (código tradicional)
List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
List<int> pares = new List<int>();

foreach (int num in numeros)
{
    if (num % 2 == 0)
        pares.Add(num);
}

// CON LINQ (mucho más limpio)
var pares = numeros.Where(n => n % 2 == 0).ToList();
```

## Dos Sintaxis de LINQ

1. Sintaxis de Métodos (Fluent Syntax) - La más usada

```csharp
var resultado = coleccion
    .Where(x => x.Condicion)
    .Select(x => x.Propiedad)
    .OrderBy(x => x)
    .ToList();
```

2. Sintaxis de Métodos (Fluent Syntax) - La más usada

````csharp
var resultado = from x in coleccion
                where x.Condicion
                select x.Propiedad;
            ```

````

Ambas hacen lo mismo, elige la que prefieras.

## .Where() - Filtrar elementos

El más común. Filtra elementos según una condición.

```csharp
using static LINQEjemplos.DatosEjemplo;

public class EjemploWhere
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // Filtrar usuarios activos
        var activos = usuarios.Where(u => u.Activo);
        Console.WriteLine("Usuarios activos:");
        foreach (var u in activos)
            Console.WriteLine($"  - {u.Nombre} (Activo: {u.Activo})");

        // Filtrar por edad
        var mayores25 = usuarios.Where(u => u.Edad > 25);
        Console.WriteLine($"\nUsuarios > 25 años: {mayores25.Count()}");

        // Múltiples condiciones
        var ventasJovenesActivos = usuarios.Where(u => u.DepartamentoId == 1 && u.Edad < 30 && u.Activo);
        Console.WriteLine("\nVentas, jovenes (<30), activos:");
        foreach (var u in ventasJovenesActivos)
            Console.WriteLine($"  - {u.Nombre} (Edad: {u.Edad})");

        // Filtrar por fecha
        var registradosEnero = usuarios.Where(u => u.FechaRegistro.Month == 1);
        Console.WriteLine("\nRegistrados en Enero:");
        foreach (var u in registradosEnero)
            Console.WriteLine($"  - {u.Nombre} - {u.FechaRegistro:d}");

        // Filtrar con string.Contains
        var emailGmail = usuarios.Where(u => u.Email.Contains("gmail"));
        Console.WriteLine($"\nUsuarios con Gmail: {emailGmail.Count()}");

        // Encadenar Where (equivalente a &&)
        var resultado = usuarios
            .Where(u => u.Edad >= 25)
            .Where(u => u.Activo)
            .Where(u => u.DepartamentoId == 2);
        Console.WriteLine($"\nTI, >=25 años, activos: {resultado.Count()}");
    }
}
```

## .Select() - Proyectar/Transformar elementos

Extrae o transforma datos de cada elemento.

```csharp
public class EjemploSelect
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // Select básico: extraer una propiedad
        var nombres = usuarios.Select(u => u.Nombre);
        Console.WriteLine("Nombres de usuarios:");
        foreach (var nombre in nombres)
            Console.WriteLine($"  - {nombre}");

        // Select con transformación
        var nombresMayuscula = usuarios.Select(u => u.Nombre.ToUpper());
        Console.WriteLine("\nNombres en mayúscula:");
        foreach (var nombre in nombresMayuscula)
            Console.WriteLine($"  - {nombre}");

        // Select a tipo anónimo (muy común)
        var infoBasica = usuarios.Select(u => new
        {
            u.Nombre,
            u.Email,
            EsMayor = u.Edad >= 18
        });

        Console.WriteLine("\nInformación básica:");
        foreach (var info in infoBasica)
            Console.WriteLine($"  {info.Nombre}: {info.Email} (Mayor: {info.EsMayor})");

        // Select con cálculo
        var conDescuento = usuarios.Select(u => new
        {
            u.Nombre,
            EdadProxima = u.Edad + 1
        });

        // Select con índice (sobrecarga con índice)
        var conIndice = usuarios.Select((u, index) => new
        {
            Posicion = index + 1,
            u.Nombre
        });
        Console.WriteLine("\nCon posición:");
        foreach (var item in conIndice)
            Console.WriteLine($"  {item.Posicion}. {item.Nombre}");

        // Select anidado (para colecciones dentro de colecciones)
        var pedidos = Pedidos;
        var resumenPedidos = pedidos.Select(p => new
        {
            p.Id,
            p.Total,
            EstadoCorto = p.Estado switch
            {
                "Completado" => "✅",
                "Pendiente" => "⏳",
                "Cancelado" => "❌",
                _ => "❓"
            }
        });

        Console.WriteLine("\nResumen de pedidos:");
        foreach (var p in resumenPedidos)
            Console.WriteLine($"  Pedido {p.Id}: {p.EstadoCorto} - ${p.Total}");
    }
}
```

## .FirstOrDefault() y similares

Obtener un solo elemento.

```csharp
public class EjemploFirstOrDefault
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // First() - Lanza excepción si no encuentra
        try
        {
            var primerUsuario = usuarios.First();
            Console.WriteLine($"Primer usuario: {primerUsuario.Nombre}");

            var ana = usuarios.First(u => u.Nombre == "Ana Pérez");
            Console.WriteLine($"Ana encontrada: {ana.Email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // FirstOrDefault() - Retorna null/default si no encuentra (más seguro)
        var juan = usuarios.FirstOrDefault(u => u.Nombre == "Juan Pérez");
        if (juan == null)
            Console.WriteLine("\nJuan Pérez no encontrado (sin excepción)");

        var activo = usuarios.FirstOrDefault(u => u.Activo);
        Console.WriteLine($"Primer usuario activo: {activo?.Nombre ?? "Ninguno"}");

        // LastOrDefault() - Último elemento
        var ultimo = usuarios.LastOrDefault();
        Console.WriteLine($"\nÚltimo usuario: {ultimo?.Nombre}");

        var ultimoActivo = usuarios.LastOrDefault(u => u.Activo);
        Console.WriteLine($"Último usuario activo: {ultimoActivo?.Nombre}");

        // SingleOrDefault() - Espera EXACTAMENTE uno (o ninguno)
        try
        {
            var unico = usuarios.SingleOrDefault(u => u.Id == 5);
            Console.WriteLine($"\nUsuario con Id=5: {unico?.Nombre}");

            // Esto lanza excepción porque hay múltiples
            // var varios = usuarios.SingleOrDefault(u => u.Activo);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError con Single: {ex.Message}");
        }

        // ElementAtOrDefault() - Por posición
        var tercero = usuarios.ElementAtOrDefault(2);
        Console.WriteLine($"\nTercer usuario: {tercero?.Nombre}");

        var decimo = usuarios.ElementAtOrDefault(9);
        Console.WriteLine($"Décimo usuario: {decimo?.Nombre ?? "No existe"}");
    }
}
```

## .GroupBy() - Agrupar elementos

Similar a GROUP BY en SQL.

```csharp
public class EjemploGroupBy
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // Agrupar por departamento
        var porDepartamento = usuarios.GroupBy(u => u.DepartamentoId);

        Console.WriteLine("=== Usuarios por departamento ===");
        foreach (var grupo in porDepartamento)
        {
            Console.WriteLine($"\nDepartamento {grupo.Key}:");
            foreach (var user in grupo)
                Console.WriteLine($"  - {user.Nombre} ({user.Edad} años)");
        }

        // GroupBy con agregaciones
        var estadisticas = usuarios.GroupBy(u => u.DepartamentoId)
            .Select(g => new
            {
                DepartamentoId = g.Key,
                Cantidad = g.Count(),
                EdadPromedio = g.Average(u => u.Edad),
                EdadMinima = g.Min(u => u.Edad),
                EdadMaxima = g.Max(u => u.Edad),
                Nombres = string.Join(", ", g.Select(u => u.Nombre))
            });

        Console.WriteLine("\n=== Estadísticas por departamento ===");
        foreach (var stats in estadisticas)
        {
            Console.WriteLine($"\nDepto {stats.DepartamentoId}:");
            Console.WriteLine($"  Cantidad: {stats.Cantidad}");
            Console.WriteLine($"  Edad promedio: {stats.EdadPromedio:F1}");
            Console.WriteLine($"  Edades: {stats.EdadMinima} - {stats.EdadMaxima}");
            Console.WriteLine($"  Usuarios: {stats.Nombres}");
        }

        // Agrupar por múltiples campos
        var porEstadoYActivo = usuarios.GroupBy(u => new { u.Activo, u.DepartamentoId });

        Console.WriteLine("\n=== Agrupación múltiple (Activo + Depto) ===");
        foreach (var grupo in porEstadoYActivo)
        {
            Console.WriteLine($"\nActivo: {grupo.Key.Activo}, Depto: {grupo.Key.DepartamentoId}");
            foreach (var user in grupo)
                Console.WriteLine($"  - {user.Nombre}");
        }

        // GroupBy con transformación de elementos
        var gruposConInfo = usuarios.GroupBy(u => u.DepartamentoId,
            u => new { u.Nombre, u.Edad });

        Console.WriteLine("\n=== GroupBy con selector de elementos ===");
        foreach (var grupo in gruposConInfo)
        {
            Console.WriteLine($"\nDepto {grupo.Key}:");
            foreach (var item in grupo)
                Console.WriteLine($"  - {item.Nombre} ({item.Edad})");
        }

        // Ejemplo práctico: pedidos por usuario
        var pedidos = Pedidos;
        var pedidosPorUsuario = pedidos.GroupBy(p => p.UsuarioId)
            .Select(g => new
            {
                UsuarioId = g.Key,
                TotalPedidos = g.Count(),
                MontoTotal = g.Sum(p => p.Total),
                Promedio = g.Average(p => p.Total),
                Pedidos = g.ToList()
            });

        Console.WriteLine("\n=== Resumen de pedidos por usuario ===");
        foreach (var resumen in pedidosPorUsuario)
        {
            Console.WriteLine($"\nUsuario {resumen.UsuarioId}:");
            Console.WriteLine($"  Pedidos: {resumen.TotalPedidos}");
            Console.WriteLine($"  Total gastado: ${resumen.MontoTotal:F2}");
            Console.WriteLine($"  Promedio por pedido: ${resumen.Promedio:F2}");
        }
    }
}
```

## Joins - Unir colecciones (incluyendo .Join() y .GroupJoin())

.Join() - Inner Join

```csharp
public class EjemploJoin
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;
        var departamentos = Departamentos;
        var pedidos = Pedidos;

        // JOIN básico (Inner Join)
        var usuariosConDepto = usuarios.Join(
            departamentos,                    // Tabla interna
            u => u.DepartamentoId,           // Key externa (usuarios)
            d => d.Id,                       // Key interna (departamentos)
            (usuario, departamento) => new   // Resultado
            {
                Usuario = usuario.Nombre,
                Departamento = departamento.Nombre,
                usuario.Email,
                usuario.Edad
            });

        Console.WriteLine("=== Usuarios con su departamento (JOIN) ===");
        foreach (var item in usuariosConDepto)
        {
            Console.WriteLine($"  {item.Usuario} - {item.Departamento} ({item.Edad} años)");
        }

        // JOIN con condición adicional (Where después del join)
        var ventasActivos = usuarios
            .Where(u => u.Activo && u.DepartamentoId == 1)
            .Join(departamentos,
                u => u.DepartamentoId,
                d => d.Id,
                (u, d) => new { u.Nombre, d.Nombre, u.Edad });

        Console.WriteLine("\n=== Usuarios activos de Ventas ===");
        foreach (var item in ventasActivos)
            Console.WriteLine($"  {item.Nombre} - {item.Nombre} ({item.Edad})");

        // GroupJoin (Left Join) - Incluye todos los usuarios aunque no tengan departamento
        var usuariosConDeptoLeft = departamentos.GroupJoin(
            usuarios,
            d => d.Id,
            u => u.DepartamentoId,
            (departamento, usuariosDelDepto) => new
            {
                Departamento = departamento.Nombre,
                Usuarios = usuariosDelDepto.Select(u => u.Nombre).ToList(),
                Cantidad = usuariosDelDepto.Count()
            });

        Console.WriteLine("\n=== Departamentos con sus usuarios (LEFT JOIN) ===");
        foreach (var depto in usuariosConDeptoLeft)
        {
            Console.WriteLine($"\n{depto.Departamento} ({depto.Cantidad} usuarios):");
            foreach (var user in depto.Usuarios)
                Console.WriteLine($"  - {user}");
        }

        // JOIN múltiple (tres tablas)
        var pedidosCompletos = pedidos
            .Where(p => p.Estado == "Completado")
            .Join(usuarios,
                p => p.UsuarioId,
                u => u.Id,
                (pedido, usuario) => new { pedido, usuario })
            .Join(departamentos,
                temp => temp.usuario.DepartamentoId,
                d => d.Id,
                (temp, departamento) => new
                {
                    PedidoId = temp.pedido.Id,
                    Usuario = temp.usuario.Nombre,
                    Departamento = departamento.Nombre,
                    temp.pedido.Total,
                    temp.pedido.Fecha
                });

        Console.WriteLine("\n=== Pedidos completos con info de usuario y departamento ===");
        foreach (var item in pedidosCompletos)
        {
            Console.WriteLine($"  Pedido {item.PedidoId}: {item.Usuario} ({item.Departamento}) - ${item.Total}");
        }
    }
}
```

## .Include() - Para Entity Framework (Carga Eager)

Nota: .Include() es específico de Entity Framework (bases de datos), no funciona con colecciones en memoria. Para colecciones en memoria usamos .Select() anidado.

```csharp
// Esto es para ENTITY FRAMEWORK (base de datos)
// using Microsoft.EntityFrameworkCore;

/*
// Con EF Core:
var pedidosConDetalles = context.Pedidos
    .Include(p => p.Usuario)           // Carga el usuario relacionado
    .Include(p => p.Detalles)          // Carga los detalles del pedido
        .ThenInclude(d => d.Producto)  // Carga producto dentro de detalles
    .Where(p => p.Estado == "Completado")
    .ToList();

// Equivalente en colecciones en memoria (Select anidado):
*/

public class EjemploInclude
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;
        var pedidos = Pedidos;

        // Simular "Include" en memoria con Select
        var pedidosConUsuario = pedidos.Select(p => new
        {
            Pedido = p,
            Usuario = usuarios.FirstOrDefault(u => u.Id == p.UsuarioId)
        });

        Console.WriteLine("=== Pedidos con información del usuario ===");
        foreach (var item in pedidosConUsuario)
        {
            Console.WriteLine($"\nPedido {item.Pedido.Id}:");
            Console.WriteLine($"  Total: ${item.Pedido.Total}");
            Console.WriteLine($"  Estado: {item.Pedido.Estado}");
            Console.WriteLine($"  Usuario: {item.Usuario?.Nombre ?? "Desconocido"}");
            Console.WriteLine($"  Email: {item.Usuario?.Email ?? "N/A"}");
        }

        // Join más completo con todos los datos
        var pedidosDetallados = pedidos
            .Join(usuarios,
                p => p.UsuarioId,
                u => u.Id,
                (pedido, usuario) => new { pedido, usuario })
            .Join(Departamentos,
                temp => temp.usuario.DepartamentoId,
                d => d.Id,
                (temp, depto) => new
                {
                    temp.pedido.Id,
                    temp.pedido.Fecha,
                    temp.pedido.Total,
                    temp.pedido.Estado,
                    Usuario = temp.usuario.Nombre,
                    UsuarioEmail = temp.usuario.Email,
                    Departamento = depto.Nombre,
                    Ubicacion = depto.Ubicacion
                });

        Console.WriteLine("\n=== Reporte completo de pedidos ===");
        foreach (var pedido in pedidosDetallados)
        {
            Console.WriteLine($"\nPedido #{pedido.Id}:");
            Console.WriteLine($"  Fecha: {pedido.Fecha:d}");
            Console.WriteLine($"  Total: ${pedido.Total}");
            Console.WriteLine($"  Estado: {pedido.Estado}");
            Console.WriteLine($"  Usuario: {pedido.Usuario} ({pedido.UsuarioEmail})");
            Console.WriteLine($"  Departamento: {pedido.Departamento} - {pedido.Ubicacion}");
        }
    }
}
```

## Métodos de Agregación

```csharp
public class EjemploAgregacion
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;
        var pedidos = Pedidos;

        // Count - Número de elementos
        int totalUsuarios = usuarios.Count();
        int activos = usuarios.Count(u => u.Activo);
        Console.WriteLine($"Total usuarios: {totalUsuarios}");
        Console.WriteLine($"Usuarios activos: {activos}");

        // Sum - Suma de valores
        decimal totalVentas = pedidos.Sum(p => p.Total);
        decimal totalCompletados = pedidos.Where(p => p.Estado == "Completado").Sum(p => p.Total);
        Console.WriteLine($"\nTotal ventas: ${totalVentas:F2}");
        Console.WriteLine($"Total ventas completadas: ${totalCompletados:F2}");

        // Average - Promedio
        double edadPromedio = usuarios.Average(u => u.Edad);
        decimal pedidoPromedio = pedidos.Average(p => p.Total);
        Console.WriteLine($"\nEdad promedio: {edadPromedio:F1} años");
        Console.WriteLine($"Pedido promedio: ${pedidoPromedio:F2}");

        // Min / Max - Mínimo y máximo
        int edadMin = usuarios.Min(u => u.Edad);
        int edadMax = usuarios.Max(u => u.Edad);
        decimal pedidoMin = pedidos.Min(p => p.Total);
        decimal pedidoMax = pedidos.Max(p => p.Total);

        Console.WriteLine($"\nEdades - Mín: {edadMin}, Máx: {edadMax}");
        Console.WriteLine($"Pedidos - Mín: ${pedidoMin}, Máx: ${pedidoMax}");

        // Obtener el objeto con el valor máximo
        var usuarioMasJoven = usuarios.OrderBy(u => u.Edad).FirstOrDefault();
        var usuarioMayor = usuarios.OrderByDescending(u => u.Edad).FirstOrDefault();
        var pedidoMasCaro = pedidos.OrderByDescending(p => p.Total).FirstOrDefault();

        Console.WriteLine($"\nUsuario más joven: {usuarioMasJoven?.Nombre} ({usuarioMasJoven?.Edad} años)");
        Console.WriteLine($"Usuario mayor: {usuarioMayor?.Nombre} ({usuarioMayor?.Edad} años)");
        Console.WriteLine($"Pedido más caro: ${pedidoMasCaro?.Total} (ID: {pedidoMasCaro?.Id})");

        // Aggregate - Agregación personalizada
        string nombresConcatenados = usuarios
            .Select(u => u.Nombre)
            .Aggregate((acumulado, siguiente) => $"{acumulado}, {siguiente}");
        Console.WriteLine($"\nUsuarios: {nombresConcatenados}");

        // Aggregate con semilla
        int sumaEdades = usuarios.Aggregate(0, (acumulado, u) => acumulado + u.Edad);
        Console.WriteLine($"Suma de edades: {sumaEdades}");
    }
}
```

## Métodos de Ordenación

```csharp
public class EjemploOrdenamiento
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // OrderBy - Orden ascendente
        var porNombre = usuarios.OrderBy(u => u.Nombre);
        Console.WriteLine("=== Usuarios ordenados por nombre ===");
        foreach (var u in porNombre)
            Console.WriteLine($"  {u.Nombre}");

        // OrderByDescending - Orden descendente
        var porEdadDesc = usuarios.OrderByDescending(u => u.Edad);
        Console.WriteLine("\n=== Usuarios ordenados por edad (mayor a menor) ===");
        foreach (var u in porEdadDesc)
            Console.WriteLine($"  {u.Nombre}: {u.Edad} años");

        // ThenBy / ThenByDescending - Ordenamiento múltiple
        var ordenMultiple = usuarios
            .OrderBy(u => u.DepartamentoId)      // Primero por departamento
            .ThenBy(u => u.Edad)                 // Luego por edad
            .ThenByDescending(u => u.Nombre);    // Luego por nombre (desc)

        Console.WriteLine("\n=== Orden múltiple (Depto, Edad, Nombre) ===");
        foreach (var u in ordenMultiple)
        {
            Console.WriteLine($"  Depto {u.DepartamentoId}: {u.Nombre} ({u.Edad} años)");
        }

        // Reverse - Invertir orden
        var invertido = usuarios.Reverse();
        Console.WriteLine("\n=== Orden inverso ===");
        foreach (var u in invertido)
            Console.WriteLine($"  {u.Nombre}");
    }
}
```

## Métodos de Paginación

```csharp
public class EjemploPaginacion
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;

        // Take - Tomar primeros N elementos
        var primeros3 = usuarios.Take(3);
        Console.WriteLine("=== Primeros 3 usuarios ===");
        foreach (var u in primeros3)
            Console.WriteLine($"  {u.Nombre}");

        // Skip - Saltar primeros N elementos
        var saltar3 = usuarios.Skip(3);
        Console.WriteLine("\n=== Saltar primeros 3 ===");
        foreach (var u in saltar3)
            Console.WriteLine($"  {u.Nombre}");

        // Paginación: Skip + Take
        int pagina = 2;
        int elementosPorPagina = 2;
        var pagina2 = usuarios
            .Skip((pagina - 1) * elementosPorPagina)
            .Take(elementosPorPagina);

        Console.WriteLine($"\n=== Página {pagina} (mostrando {elementosPorPagina} elementos) ===");
        foreach (var u in pagina2)
            Console.WriteLine($"  {u.Nombre}");

        // TakeWhile - Tomar mientras se cumpla condición
        var menoresDe30 = usuarios
            .OrderBy(u => u.Edad)
            .TakeWhile(u => u.Edad < 30);

        Console.WriteLine("\n=== Menores de 30 (ordenados) ===");
        foreach (var u in menoresDe30)
            Console.WriteLine($"  {u.Nombre}: {u.Edad} años");

        // SkipWhile - Saltar mientras se cumpla condición
        var despuesDe25 = usuarios
            .OrderBy(u => u.Edad)
            .SkipWhile(u => u.Edad < 25);

        Console.WriteLine("\n=== Usuarios con edad >= 25 ===");
        foreach (var u in despuesDe25)
            Console.WriteLine($"  {u.Nombre}: {u.Edad} años");
    }
}
```

## Métodos de Conjuntos

```csharp
public class EjemploConjuntos
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;
        
        // Distinct - Elementos únicos
        var departamentosUnicos = usuarios.Select(u => u.DepartamentoId).Distinct();
        Console.WriteLine("=== Departamentos únicos ===");
        foreach (var depto in departamentosUnicos)
            Console.WriteLine($"  Departamento {depto}");
        
        // Distinct con comparador personalizado
        var nombresUnicos = usuarios.Select(u => u.Nombre.Split(' ')[0]).Distinct();
        Console.WriteLine("\n=== Nombres únicos (primer nombre) ===");
        foreach (var nombre in nombresUnicos)
            Console.WriteLine($"  {nombre}");
        
        // Except - Elementos en primera pero no en segunda
        var idsPrimeros3 = usuarios.Take(3).Select(u => u.Id);
        var idsResto = usuarios.Skip(3).Select(u => u.Id);
        var soloEnPrimeros = idsPrimeros3.Except(idsResto);
        Console.WriteLine("\n=== IDs solo en primeros 3 ===");
        foreach (var id in soloEnPrimeros)
            Console.WriteLine($"  ID {id}");
        
        // Intersect - Elementos en ambas
        var activos = usuarios.Where(u => u.Activo).Select(u => u.Id);
        var mayores25 = usuarios.Where(u => u.Edad > 25).Select(u => u.Id);
        var activosYMayores25 = activos.Intersect(mayores25);
        
        Console.WriteLine("\n=== Usuarios activos Y mayores de 25 ===");
        foreach (var id in activosYMayores25)
        {
            var user = usuarios.First(u => u.Id == id);
            Console.WriteLine($"  {user.Nombre} (Activo: {user.Activo}, Edad: {user.Edad})");
        }
        
        // Union - Elementos en cualquiera
        var depto1 = usuarios.Where(u => u.DepartamentoId == 1).Select(u => u.Nombre);
        var depto2 = usuarios.Where(u => u.DepartamentoId == 2).Select(u => u.Nombre);
        var union = depto1.Union(depto2);
        
        Console.WriteLine("\n=== Usuarios de Depto 1 o Depto 2 ===");
        foreach (var nombre in union)
            Console.WriteLine($"  {nombre}");
    }
}
```

## Métodos de Comprobación
```csharp
public class EjemploComprobacion
{
    public static void Demostrar()
    {
        var usuarios = Usuarios;
        
        // Any - ¿Al menos uno cumple?
        bool hayActivos = usuarios.Any(u => u.Activo);
        bool hayMayores40 = usuarios.Any(u => u.Edad > 40);
        
        Console.WriteLine($"¿Hay usuarios activos? {hayActivos}");
        Console.WriteLine($"¿Hay usuarios > 40 años? {hayMayores40}");
        
        // All - ¿Todos cumplen?
        bool todosActivos = usuarios.All(u => u.Activo);
        bool todosMayores18 = usuarios.All(u => u.Edad >= 18);
        
        Console.WriteLine($"\n¿Todos activos? {todosActivos}");
        Console.WriteLine($"¿Todos mayores de 18? {todosMayores18}");
        
        // Contains - ¿Contiene elemento específico?
        var ana = usuarios.FirstOrDefault(u => u.Nombre == "Ana Pérez");
        bool contieneAna = usuarios.Contains(ana);
        
        Console.WriteLine($"\n¿Contiene a Ana? {contieneAna}");
        
        // SequenceEqual - ¿Dos secuencias son iguales?
        var primeros2 = usuarios.Take(2);
        var mismosPrimeros2 = usuarios.Take(2);
        bool sonIguales = primeros2.SequenceEqual(mismosPrimeros2);
        
        Console.WriteLine($"\n¿Primeros 2 son iguales? {sonIguales}");
    }
}
```