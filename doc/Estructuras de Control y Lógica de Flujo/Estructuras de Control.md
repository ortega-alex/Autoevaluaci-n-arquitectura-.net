
# Estructuras de Control y Lógica de Flujo, 

## Bucles y Colecciones:

### La Diferencia Fundamental en Una Frase
for = Usas cuando sabes o controlas el índice (posición exacta)
foreach = Usas cuando solo te importa el elemento, no su posición

ejercicio: 
```csharp
string[] nombres = new string[] { "Juan", "Pedro", "Luis", "Maria", "Jose" };

// trabajando con el indice
for (int i = 0; i < nombres.Length; i++)
{
    Console.WriteLine($"El nombre {nombres[i]} tiene {i} posición");
}

// trabajando con el elemento
foreach (string nombre in nombres)
{
    Console.WriteLine($"Nombre {nombre}");
}
```

### Cuando usar for
* Necesitas modificar la colección
* Necesitas la posición exacta
* Necesitas acceder a la posición de los elementos
* Necesitas control complejo del flujo
* Recoridos inversos 
* Trabajar con tipos que no son IEnumerable

### Cuando usar foreach
* Solo necesitas leer cada elemento
* Necesidad de codigo mas limpio y legible
* Trabajar con cualquier IEnumerable (lista, array, etc)
* No necesitas modificar la colección
* Trabajas con colecciones que no soportan indexación

### Casos de uso para while y do-while (ej. ejecución de background workers o lectura de flujos de red/archivos).

```csharp
// Leer archivos 

public void LeerArchivo(string ruta)
{
    if (!File.Exists(ruta))
    {
        Console.WriteLine($"Archivo {ruta} no existe");
        return;
    }

    try 
    {
        using (StreamReader sr = new StreamReader(ruta))
        {
            string linea;
            while ((linea = sr.ReadLine()) != null)
            {
                Console.WriteLine(linea);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al leer archivo {ruta}: {ex.Message}");
    }
}
``` 

```csharp
// TCP que escucha conexiones

public void AtenderCliente(TcpClient cliente)
{
    using (NetworkStream stream = cliente.GetStream())
    {
        byte[] buffer = new byte[1024];
        int bytesLeidos;

        // DO-WHILE: Primero lee, luego verifica si hay mas datos 
        do 
        {
            bytesLeidos = stream.Read(buffer, 0, buffer.Length);
            if (bytesLeidos > 0)
            {
                string mensaje = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);
                Console.WriteLine($"Mensaje de {cliente.Client.RemoteEndPoint}: {mensaje}");

                // responde al cliente
                string respuesta = $"Recibido: {mensaje}";
                byte[] respuestaBytes = Encoding.UTF8.GetBytes(respuesta);
                stream.Write(respuestaBytes, 0, respuestaBytes.Length);
            }
        } while (bytesLeidos > 0);
    }

    Console.WriteLine("Cliente desconectado");
}
```

```csharp
// Procesamiento de colas
private readonly ConcurrentQueue<Tarea> colaTarea = new ConcurrentQueue<Tarea>();
private bool procesado  = true;

private void ProcesarCola()
{
    // WHILE: Procesar indefinidamente hasta qe se detenga
    while (procesado)
    {
        // DO-WHILE: Procesar todas las tareas pendientes
        bool hayTareas;
        do 
        {
            hayTareas = colaTarea.TryDequeue(out Tarea tarea);
            if (hayTareas) 
            {
                try {
                    Console.WriteLine($"Procesando tarea {tarea.Id}");
                    tarea();  // ejecuta la tarea
                }
                cathc (Exception ex)
                {
                    Console.WriteLine($"Error al procesar tarea {tarea.Id}: {ex.Message}");
                }
            }
        } while (hayTareas); // mientras haya tareas pendientes

        Theread.Sleep(1000);  // espera 1 segundo
    }

    Console.WriteLine("Procesador desconectado");
}
```
