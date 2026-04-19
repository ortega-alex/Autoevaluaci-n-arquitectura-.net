# clases simples

```csharp
public class Perro
{
    public string Nombre { get; set; }
    public void HacerSonido() => Console.WriteLine("Perro01 haciendo sonido");
}

// Uso  de clases simples
Perro perro = new Perro();
perro.Nombre = "Perro";
perro.HacerSonido();
```

Problema: Quiero un Perro y un Gato. Ambos tienen Nombre y un método HacerSonido().

# Herencia (resuelve el problema anterior)

```csharp
public class Animal
{
    public string Nombre { get; set; }
    public  void HacerSonido() => Console.WriteLine($"{Nombre} haciendo sonido");
}

public class Perro : Animal; // ya contiene Nombre y HacerSonido
public class Gato : Animal;
```

Problema: El método HacerSonido() es muy genérico. Quiero que cada animal tenga su propio sonido.

# virtual y override : sobreescribir el método HacerSonido()

```csharp
public class Anima
{
    public string Nombre { get; set; }
    public virtual void HacerSonido() => Console.WriteLine("Animal haciendo sonido");
}

public class Perro : Anima
{
    public override void HacerSonido() => Console.WriteLine($"El perro {Nombre} hace: !Guau!");
}

public class Gato : Anima
{
    public override void HacerSonido() => Console.WriteLine(!"El gato {Nombre} hace: Miau!");
}
```

# Polimorfismo

```csharp
// Creamos una lista de Animales (puede contener Perros y Gatos)
List<Animal> animales = new List<Animal>();
animales.Add(new Perro());
animales.Add(new Gato());

foreach (Animal animal in animales)
{
    animal.HacerSonido();
     // No me importa si es Perro o Gato, solo sé que es Animal y puede hacer sonido
}
```

¿Por qué es útil? Porque puedo escribir UNA función que funcione con CUALQUIER Animal:

```csharp
// Sin polimorfismo (necesito una función para cada tipo)
void HacerRuidoPerro(Perro p) => p.HacerSonido();
void HacerRuidoGato(Gato g) => g.HacerSonido();

// Con polimorfismo (UNA función para TODOS)
void HacerRuido(Animal a) => a.HacerSonido();  // Funciona con Perro, Gato, etc.
```

# Ejercicio: Clase Abstracta
```csharp
public abstract class Empleado 
{
     // Propiedades comunes (todos los empleados tienen)
    public int id { get; set; }
    public string Nombre { get; set; }

    // Clase puede tener constructores, campos, propiedades
    public Empleado(int id, string nombre)
    {
        this.id = id;
        this.Nombre = nombre;
    }

    // Metodo normal (todos los bonos se calculan igual)
    public double CalcularBono(double salario) => salario * 0.10;

    // Metodo abstracto (cada empleado debe implementar su versión)
    public abstract doble CalcularSalario();
}

public class EmpleadoPorHora : Empleado 
{
    public int HorasTrabajadas { get; set; }
    public doble TarifaPorHora { get; set; }

   // costructor propio
    public EmpleadoPorHora(int id, string nombre, int horas, double tarifa) : base(id, nombre) // llama al constructor de la superclase
    {
        HorasTrabajadas = horas;
        TarifaPorHora = tarifa;
    }

    // Implementación OBLIGATORIA del método abstracto
    public override void CalcularSalario()
    {
        return HorasTrabajadas * TarifaPorHora;
    }
}

public class EmpleadoAsalariado : Empleado
{
    public int Salario { get; set; }

    public EmpleadoAsalariado(int id, string nombre, int salario) : base(id, nombre)
    {
        Salario = salario;
    }

    // Implementación OBLIGATORIA del método abstracto
    public override void CalcularSalario()
    {
        return Salario;
    }
}

// PROGRAMA PRINCIPAL
class Program
{
    static void Main()
    {
        // ❌ No puedo hacer esto:
        // Empleado e = new Empleado("Juan", 1);  // Error!
        
        // ✅ Pero puedo usar polimorfismo:
        Empleado[] empleados = new Empleado[]
        {
            new EmpleadoPorHora("Ana", 1, 160, 15.5),
            new EmpleadoAsalariado("Luis", 2, 3000)
        };
        
        foreach (Empleado emp in empleados)
        {
            emp.MostrarInformacion();  // Polimorfismo en acción
            Console.WriteLine("---");
        }
    }
}
```
