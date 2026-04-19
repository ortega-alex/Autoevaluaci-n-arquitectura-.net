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
