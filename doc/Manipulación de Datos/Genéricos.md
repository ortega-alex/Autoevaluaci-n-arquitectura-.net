# Genéricos 
Los genéricos son tipos que pueden ser utilizados en muchos contextos.

## Convención de nombres:
* T = Type (tipo principal)
* TKey, TValue = Para diccionarios
* TEntity = Para entidades de base de datos
* TResult = Para resultados de operaciones

Que problemas resuelven los genéricos:

```csharp
// sin genéricos
// Necesito una pila para enteros
public class PilaEnteros
{
    private int[] elementos = new int[100];
    private int posicion = 0;
    
    public void Push(int item) => elementos[posicion++] = item;
    public int Pop() => elementos[--posicion];
}

// Necesito una pila para strings
public class PilaStrings
{
    private string[] elementos = new string[100];
    private int posicion = 0;
    
    public void Push(string item) => elementos[posicion++] = item;
    public string Pop() => elementos[--posicion];
}

// Necesito una pila para clientes...
// ¡100% código repetido! 😫
``` 

```csharp
// con genéricos
public class Pila<T>
{
    private T[] elementos = new T[100]; // Array de tipo T
    private int posicion = 0;

    public void Push(T item) => elementos[posicion++] = item;
    public T Pop() => elementos[--posicion];
}

// uso con diferentes tipos
Pila<int> pilaEnteros = new Pila<int>();
pilaEnteros.Push(1);
int numero = pilaEnteros.Pop();

Pila<string> pilaStrings = new Pila<string>();
pilaStrings.Push("Juan");
string nombre = pilaStrings.Pop();

Pila<Cliente> pilaClientes = new Pila<Cliente>();
pilaClientes.Push(new Cliente("Juan", "Perez"));
Cliente cliente = pilaClientes.Pop();
```

##   Repository<T>

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

// Entidades de ejemplo
public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public int Edad { get; set; }
}

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class Pedido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; }
}

// ========== REPOSITORIO GENÉRICO ==========
public interface IRepository<T> where T : class
{
    T GetById(int id);
    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    void SaveChanges();
}

// Implementación genérica
public class Repository<T> : IRepository<T> where T : class
{
    private readonly List<T> _database;  // Simulando DB en memoria
    private int _nextId = 1;
    private readonly Dictionary<int, T> _store = new Dictionary<int, T>();
    
    public Repository()
    {
        _database = new List<T>();
    }
    
    public T GetById(int id)
    {
        if (_store.ContainsKey(id))
            return _store[id];
        return null;
    }
    
    public IEnumerable<T> GetAll()
    {
        return _store.Values.ToList();
    }
    
    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
    {
        // En un caso real, esto se traduciría a SQL
        // Aquí simulamos con LINQ en memoria
        return _store.Values.AsQueryable().Where(predicate).ToList();
    }
    
    public void Add(T entity)
    {
        // Asignar ID usando reflexión (simplificado)
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty != null)
        {
            idProperty.SetValue(entity, _nextId++);
        }
        
        _store[_nextId - 1] = entity;
        Console.WriteLine($"Agregado {typeof(T).Name} con ID {_nextId - 1}");
    }
    
    public void Update(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty != null)
        {
            int id = (int)idProperty.GetValue(entity);
            if (_store.ContainsKey(id))
            {
                _store[id] = entity;
                Console.WriteLine($"Actualizado {typeof(T).Name} con ID {id}");
            }
        }
    }
    
    public void Delete(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty != null)
        {
            int id = (int)idProperty.GetValue(entity);
            if (_store.Remove(id))
            {
                Console.WriteLine($"Eliminado {typeof(T).Name} con ID {id}");
            }
        }
    }
    
    public void SaveChanges()
    {
        Console.WriteLine($"Cambios guardados para {typeof(T).Name}");
    }
}

// ========== REPOSITORIO ESPECÍFICO (con métodos adicionales) ==========
public interface IUsuarioRepository : IRepository<Usuario>
{
    Usuario GetByEmail(string email);
    IEnumerable<Usuario> GetUsuariosMayoresDe(int edad);
}

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public Usuario GetByEmail(string email)
    {
        return Find(u => u.Email == email).FirstOrDefault();
    }
    
    public IEnumerable<Usuario> GetUsuariosMayoresDe(int edad)
    {
        return Find(u => u.Edad > edad);
    }
}

// ========== USO DEL REPOSITORIO ==========
class Program
{
    static void Main()
    {
        Console.WriteLine("=== REPOSITORIO GENÉRICO ===\n");
        
        // Repositorio para Usuarios
        IRepository<Usuario> usuarioRepo = new Repository<Usuario>();
        
        usuarioRepo.Add(new Usuario { Nombre = "Ana Pérez", Email = "ana@email.com", Edad = 25 });
        usuarioRepo.Add(new Usuario { Nombre = "Luis Gómez", Email = "luis@email.com", Edad = 30 });
        usuarioRepo.Add(new Usuario { Nombre = "Carlos Ruiz", Email = "carlos@email.com", Edad = 18 });
        
        usuarioRepo.SaveChanges();
        
        Console.WriteLine("\n--- Todos los usuarios ---");
        foreach (var user in usuarioRepo.GetAll())
        {
            Console.WriteLine($"{user.Id}: {user.Nombre} ({user.Edad} años)");
        }
        
        // Repositorio para Productos
        IRepository<Producto> productRepo = new Repository<Producto>();
        
        productRepo.Add(new Producto { Nombre = "Laptop", Precio = 999.99m, Stock = 10 });
        productRepo.Add(new Producto { Nombre = "Mouse", Precio = 29.99m, Stock = 50 });
        productRepo.Add(new Producto { Nombre = "Teclado", Precio = 79.99m, Stock = 30 });
        
        productRepo.SaveChanges();
        
        Console.WriteLine("\n--- Productos con precio > 50 ---");
        var productosCaros = productRepo.Find(p => p.Precio > 50);
        foreach (var prod in productosCaros)
        {
            Console.WriteLine($"{prod.Id}: {prod.Nombre} - ${prod.Precio}");
        }
        
        // Repositorio específico de Usuarios
        IUsuarioRepository usuarioRepoEspecifico = new UsuarioRepository();
        usuarioRepoEspecifico.Add(new Usuario { Nombre = "Marta López", Email = "marta@email.com", Edad = 35 });
        
        Console.WriteLine("\n--- Usuario por email ---");
        var usuario = usuarioRepoEspecifico.GetByEmail("marta@email.com");
        if (usuario != null)
            Console.WriteLine($"Encontrado: {usuario.Nombre}");
        
        Console.WriteLine("\n--- Usuarios mayores de 25 ---");
        var mayores = usuarioRepoEspecifico.GetUsuariosMayoresDe(25);
        foreach (var user in mayores)
        {
            Console.WriteLine($"{user.Nombre} - {user.Edad} años");
        }
    }
}
```