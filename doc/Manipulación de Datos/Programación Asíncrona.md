## Código Síncrono (Bloqueante)

```csharp
// Esto es lo que NO queremos hacer en una aplicación web
public string ObtenerDatos()
{
    Console.WriteLine("Iniciando operación...");

    // Esto BLOQUEA el hilo por 5 segundos
    Thread.Sleep(5000);  // ❌ NUNCA en producción web!

    Console.WriteLine("Operación completada");
    return "Datos";
}

// ¿Qué pasa si 1000 usuarios llaman esto?
// - 1000 hilos bloqueados por 5 segundos
// - El servidor se queda sin hilos
// - Nuevos usuarios no pueden conectarse
// - ¡El servidor colapsa!
```

## Código Asíncrono (No Bloqueante)

```csharp
// Esto es lo que DEBEMOS hacer
public async Task<string> ObtenerDatosAsync()
{
    Console.WriteLine("Iniciando operación...");

    // Esto NO bloquea el hilo
    await Task.Delay(5000);  // ✅ Libera el hilo por 5 segundos

    Console.WriteLine("Operación completada");
    return "Datos";
}

// ¿Qué pasa si 1000 usuarios llaman esto?
// - Los hilos se liberan mientras esperan
// - El servidor puede manejar MUCHAS más conexiones
// - ¡Escalabilidad masiva!
```

## Task vs Task<T>

```csharp
// Task = Operación que NO retorna valor (void asíncrono)
public async Task ProcesarAsync()
{
    await Task.Delay(1000);
    Console.WriteLine("Procesado");
}

// Task<T> = Operación que SÍ retorna valor
public async Task<string> ObtenerNombreAsync()
{
    await Task.Delay(1000);
    return "Juan";
}

// Uso
Task procesar = ProcesarAsync();      // No esperamos resultado
Task<string> nombre = ObtenerNombreAsync();  // Esperamos string
```

## Patrón Fundamental: Async All The Way Up

❌ MAL: Async void (solo para eventos)

```csharp
// ¡PELIGROSO! Solo para event handlers
public async void ButtonClick_Click(object sender, EventArgs e)
{
    // Esto puede causar crashes silenciosos
    await ProcesarAsync();
}

// ¿Por qué es malo?
// - No se puede capturar excepciones
// - Difícil de probar
// - Comportamiento impredecible
```

✅ BIEN: Async Task

```csharp
// Para la mayoría de casos
public async Task ProcesarDatosAsync()
{
    try
    {
        await OperacionAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        throw;  // La excepción se propaga correctamente
    }
}
```

# Patrones Avanzados

## Fire and Forget (Disparar y Olvidar)

```csharp
public class BackgroundService
{
    // Útil para logging, notificaciones, etc.
    public void RegistrarEventoAsync(string evento)
    {
        // No esperamos el resultado
        _ = RegistrarEnBaseDeDatosAsync(evento);
    }

    private async Task RegistrarEnBaseDeDatosAsync(string evento)
    {
        try
        {
            await Task.Delay(100);  // Simular guardado
            Console.WriteLine($"Evento registrado: {evento}");
        }
        catch (Exception ex)
        {
            // Log error pero no lanzar excepción
            Console.WriteLine($"Error registrando evento: {ex.Message}");
        }
    }
}
```

## Async Lazy Initialization

```csharp
public class LazyService
{
    private readonly Lazy<Task<ExpensiveService>> _lazyService;

    public LazyService()
    {
        _lazyService = new Lazy<Task<ExpensiveService>>(
            () => CrearServicioExpensivoAsync());
    }

    public Task<ExpensiveService> Service => _lazyService.Value;

    private async Task<ExpensiveService> CrearServicioExpensivoAsync()
    {
        await Task.Delay(1000);  // Simular inicialización costosa
        return new ExpensiveService();
    }
}

class ExpensiveService { }
```

## Async Cache Pattern

```csharp
public class AsyncCache<TKey, TValue>
{
    private readonly Dictionary<TKey, TValue> _cache = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<TValue> GetOrAddAsync(
        TKey key,
        Func<TKey, Task<TValue>> factory)
    {
        // Primero verificar sin lock (optimista)
        if (_cache.TryGetValue(key, out var cached))
            return cached;

        // Lock para evitar múltiples factories
        await _semaphore.WaitAsync();

        try
        {
            // Verificar de nuevo (puede haber cambiado mientras esperaba lock)
            if (_cache.TryGetValue(key, out cached))
                return cached;

            // Crear valor
            var value = await factory(key);
            _cache[key] = value;
            return value;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}

// Uso
var cache = new AsyncCache<string, Usuario>();
var usuario = await cache.GetOrAddAsync("usuario-1", async key =>
{
    return await _repository.GetUsuarioPorEmailAsync(key);
});
```

# Reglas de Oro

```csharp
// 1. ✅ Async ALL the way up (desde el controller hasta la base de datos)
public async Task<IActionResult> Get()  // Controller
{
    var data = await _service.GetAsync();  // Service
    return Ok(data);
}

// 2. ✅ Usar Task<T> para valores de retorno
public async Task<List<Usuario>> GetUsuariosAsync()

// 3. ✅ Usar Task para métodos void
public async Task ProcesarAsync()

// 4. ✅ Siempre pasar CancellationToken cuando sea posible
public async Task<List<Usuario>> GetUsuariosAsync(CancellationToken token)

// 5. ✅ Usar ConfigureAwait(false) en librerías reutilizables
await db.SaveChangesAsync().ConfigureAwait(false);

// 6. ✅ Para operaciones paralelas usar Task.WhenAll
await Task.WhenAll(tarea1, tarea2, tarea3);

// 7. ❌ NUNCA .Result o .Wait()
var resultado = miTask.Result;  // NO!
miTask.Wait();  // NO!

// 8. ❌ NUNCA async void (excepto event handlers)
async void MiMetodo() { }  // NO! (excepto UI events)

// 9. ✅ Siempre capturar excepciones en fire-and-forget
_ = MiMetodoAsync().ContinueWith(t => LogError(t.Exception), 
    TaskContinuationOptions.OnlyOnFaulted);
```