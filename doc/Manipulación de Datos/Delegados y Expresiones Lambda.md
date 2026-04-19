
# Delegados 

## ¿Qué es un Delegado?

Definición simple: Un delegado es un tipo que representa una referencia a un método.

```csharp
// Un delegado es como un "contrato" que dice:
// "Cualquier método que coincida con esta firma puede ser asignado aquí"

// Declaración de delegado
public delegate int OperacionMatematica(int a, int b);

// Métodos que cumplen con el contrato
public int Sumar(int x, int y) => x + y;
public int Restar(int x, int y) => x - y;
public int Multiplicar(int x, int y) => x * y;

// Usando el delegado
OperacionMatematica operacion = Sumar;
int resultado = operacion(5, 3);  // 8

operacion = Restar;
resultado = operacion(5, 3);  // 2

operacion = Multiplicar;
resultado = operacion(5, 3);  // 15
```

Analogía: Un delegado es como un control remoto universal que puede programarse para operar diferentes dispositivos (métodos), siempre que tengan el mismo tipo de botones (firma).


## Delegados Predefinidos: Action, Func, Predicate

1. Action - No retorna valor (void)

```csharp
// Action = método que NO retorna valor (void)
// Action<T> = recibe 1 parámetro
// Action<T1, T2> = recibe 2 parámetros
// ... hasta 16 parámetros

// Ejemplos:
Action saludar = () => Console.WriteLine("Hola Mundo");
saludar();  // "Hola Mundo"

Action<string> saludarNombre = (nombre) => Console.WriteLine($"Hola {nombre}");
saludarNombre("Ana");  // "Hola Ana"

Action<string, int> presentar = (nombre, edad) => 
    Console.WriteLine($"{nombre} tiene {edad} años");
presentar("Luis", 25);  // "Luis tiene 25 años"

// Usos prácticos
List<Action> acciones = new List<Action>
{
    () => Console.WriteLine("Opción 1"),
    () => Console.WriteLine("Opción 2"),
    () => Console.WriteLine("Opción 3")
};

foreach (var accion in acciones)
    accion();

```

2.  Func - Retorna un valor 

```csharp
// Func<TResult> = recibe 0 parámetros, retorna TResult
// Func<T1, TResult> = recibe 1 parámetro, retorna TResult
// Func<T1, T2, TResult> = recibe 2 parámetros, retorna TResult
// ... hasta 16 parámetros

// Ejemplos:
Func<int> obtenerNumero = () => 42;
int numero = obtenerNumero();  // 42

Func<int, int> duplicar = (x) => x * 2;
int resultado = duplicar(5);  // 10

Func<int, int, int> sumar = (a, b) => a + b;
int suma = sumar(10, 20);  // 30

Func<string, int, string> formatear = (nombre, edad) => 
    $"{nombre} tiene {edad} años";
string texto = formatear("Carlos", 30);  // "Carlos tiene 30 años"

// Usos prácticos
List<Func<int, int>> operaciones = new List<Func<int, int>>
{
    x => x + 1,      // Incremento
    x => x * 2,      // Duplicar
    x => x * x,      // Cuadrado
    x => x / 2       // Mitad
};

int valor = 10;
foreach (var op in operaciones)
    Console.WriteLine(op(valor));
```

3. Predicate - Retorna bool (especializado)

```csharp
// Predicate<T> = Func<T, bool> (es un alias)
// Útil para filtros y condiciones

Predicate<int> esPar = (x) => x % 2 == 0;
Predicate<string> esLarga = (s) => s.Length > 5;
Predicate<Persona> esMayorDeEdad = (p) => p.Edad >= 18;

Console.WriteLine(esPar(4));     // True
Console.WriteLine(esLarga("Hola"));  // False
```

# Expresiones Lambda: La Sintaxis Moderna
Lambda = método sin nombre que puedes escribir en línea

Sintaxis Básica

```csharp
// Forma completa (con llaves y return)
(parametros) => 
{
    // múltiples líneas
    return resultado;
};

// Forma abreviada (expresión simple)
(parametros) => expresion;

// Casos especiales
() => expresion;                    // Sin parámetros
x => expresion;                     // Un parámetro (sin paréntesis)
(x, y) => expresion;                // Múltiples parámetros
(_, _) => expresion;                // Parámetros descartados

// Ejemplos:
() => 42;                                    // Sin parámetros
x => x * 2;                                  // Un parámetro
(x, y) => x + y;                             // Dos parámetros
(_, y) => y * 2;                             // Ignorar primer parámetro

```

Evolución de la sintaxis
```csharp
// 1. Método tradicional
int SumarTradicional(int a, int b)
{
    return a + b;
}

// 2. Delegado declarado
delegate int Operacion(int a, int b);
Operacion op1 = new Operacion(SumarTradicional);

// 3. Método anónimo (C# 2.0)
Operacion op2 = delegate(int a, int b) { return a + b; };

// 4. Lambda (C# 3.0 en adelante)
Operacion op3 = (a, b) => a + b;

// 5. Lambda con Func (moderno)
Func<int, int, int> op4 = (a, b) => a + b;

// 6. Lambda más concisa (type inference)
var op5 = (int a, int b) => a + b;
```