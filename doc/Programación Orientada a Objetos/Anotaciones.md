# uso correcto de modificadores en c# 

1. public -> Accesihble para cualquier clase
2. private -> Accesible solo para la clase que lo declara
3. protected -> Accesible para la clase que lo declara y para sus clases heredadas
4. internal -> Accesible solo para el proyecto (Todos los archivos que compilan juntos en un mismo .dll o .exe)

## combianciones utiles
1. protected internal = protected o internal -> Accesible para la clase deribadas o desde cualquier calase del mismo ensamblador
2. private protected = protected y internal -> Accesibles para clases derivadas y que esten en el mismo ensamblador


# Herencia y Composición: Diferencias, ventajas y cuándo usar cada una.
* Herencia (Es un / "Is a"): Una clase es un tipo de otra clase. Ejm: Perro es un animal.
* Composición (Es una / "Has a"): Una clase tiene  una parte de otra clase. Ejm: Perro tiene un hueso.

## Cuando usar herencia
* Cuando existe una relacion "Is a" clara natural entre clases.
* Cuando las subclases comparte comportamientos comunes.
* Cuando se necesita usar polimorfismo. 
* Cuando necesitas sobreescribir métodos (virual/override).

### Ejemplo 
```csharp
public class Animal
{
    public string Nombre { get; set; }

    public virtual void HacerSonido()
    {
        Console.WriteLine("Animal haciendo sonido");
    }
}

public class Perro : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine(%"{Nombre} dice: !Guau!");
    }
}
```

## mal uso 
```csharp
public class Pajaro
{
    public virtual void Volar() {
        Console.WriteLine("Pajaro volo");
    }
}

public class Pinguino : Pajaro {
    public override void Volar() {
        throw new Exception("Pinguino no puede volar");
    }
}
```


## Cuando usar composición
* Cuando existe una real relación "Has a" entre clases.
* Cuando quieres reutilizar comportamientos sin herencia.
* Cuando la relacion puede cambiar en tiempo de ejecución.
* Para evitar jerarquias profundas y fragiles.
* Cuando quieres mayor flexibilidad y desacoplamiento.

### Ejemplo
```csharp
public class Motor 
{
    public vouid Encender() => Console.WriteLine("Motor encendido");
    public void Apagar() => Console.WriteLine("Motor apagado");
}

public class Trasmision 
{
    public void CambiarMarcha(int marcha) => Console.WriteLine($"Cambiando marcha a {marcha}");
}

public class Carro 
{
    privete Motor motor;
    private Trasmision transmision;

    public Carro() {
        motor = new Motor();
        transmision = new Trasmision();
    }
}
```

# Clases Abstractas y Superclases
(aclaracion) "Superclase" no es un tipo especial de clase. Es simplemente la clase de la que heredas.

```csharp
public class Animal          // ← Esta es la SUPERCLASE (o clase base/padre) 
``` 

## Clases Abstractas: El concepto visual
es como un molde incompleto: defines lo común, pero dejas huecos que las clases hijas deben llenar.

### Regla de Oro #1: NO se puede instanciar una clase abstracta

```csharp
public abstract class Animal
{
    public string Nombre { get; set; }
}

// ❌ ESTO NO FUNCIONA:
Animal animal = new Animal();  // Error! No puedo crear un "Animal" genérico

// ✅ Esto SÍ funciona:
Perro perro = new Perro();     // Perro es concreta (no abstracta)
```

¿Por qué? Porque Animal es un concepto muy genérico. En la vida real no existe un "animal" sin especie. Siempre es un perro, gato, pájaro, etc.

### Regla de Oro #2: Los métodos abstractos NO tienen cuerpo

```csharp
public abstract class Animal
{
    // Método normal (con cuerpo) - TODOS los animales lo heredan igual
    public void Dormir() => Console.WriteLine("Zzzzz");

    
    // Método abstracto (sin cuerpo) - CADA animal debe implementar su versión
    public abstract void HacerSonido();  // ← Solo la declaración, sin llaves {}
}

public class Perro : Animal
{
    // OBLIGATORIO: Implementar HacerSonido()
    public override void HacerSonido()
    {
        Console.WriteLine("Guau guau!");  // ← Aquí va el cuerpo
    }
}

public class Gato : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Miau miau!");
    }
}
```

Analogía:

Método normal = "Todos los animales respiran de la misma forma" (lo implementas una vez)

Método abstracto = "Cada animal hace su propio sonido" (dejas el espacio vacío para que cada uno lo llene)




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

# Clase Abstracta vs Interfaz 

## Clase Abstracta:
* Es una clase incompleta que no puede ser instanciada
* Puede tener código implementado (métodos con cuerpo)
* Puede tener constructores, campos, propiedades

## Interfaz:
* Es un contrato que dice "quien me implemente DEBE tener estos métodos"
* NO puede tener implementación (solo declaraciones)
* NO puede tener campos (solo propiedades, métodos, eventos)


