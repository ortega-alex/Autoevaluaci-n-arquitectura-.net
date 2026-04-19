
## Ramificación y Evaluación:

###  Múltiples if-else vs. switch
Ambos deciden que camino tomar segun el valor de una variable.
Ambos hacen lo mismo

si es 1 -> hacer cosas
si es 2 -> hacer otras cosas
etc. 

#### IF-ELSE: El más flexible (pero verboso)
```csharp
int numero = 1;
if (numero == 1)
{
    Console.WriteLine("Es 1");
}
else if (numero == 2)
{
    Console.WriteLine("Es 2");
}
else if (numero == 3)
{
    Console.WriteLine("Es 3");
}
else
{
    Console.WriteLine("Es otro numero");
}
```

#### Ventajas:
* Puede evaluar cualquier expresión boleana (rangos, combinaciones, etc)
* Es más legible para condiciones complejas

#### Desventajas:
* Verboso cuando hay muchas condiciones
* Menos legible para mas de 10+ opciones

#### Switch: El más compacto (pero menos flexible)
```csharp
int numero = 1;
switch (numero)
{
    case 1:
        Console.WriteLine("Es 1");
        break;
    case 2:
        Console.WriteLine("Es 2");
        break;
    case 3:
        Console.WriteLine("Es 3");
        break;
    default:
        Console.WriteLine("Es otro numero");
        break;
}
```

#### Ventajas:
* Mas limpio para 5+ opciones de un solo valor
* El compilador optimiza mejor (tabla de saltos)
* El default maneja valores no contemplados 

#### Desventajas:
* Solo funciona con un tipo especifico (int, string, etc)
* No puede evaliuar rangos facilmente (nota > 90 && nota < 100)
* Sintaxis verbosa (necesita break o return)


### Shitch Expresion (C# 8.0)
```csharp

// switch clasico (verboso)
switch (mes)
{
    case 12:
    case 1:
    case 2:
        return "Invierno";
    case 3:
    case 4:
    case 5:
        return "Verano";
    case 6:
    case 7:
    case 8:
        return "Otoño";
    case 9:
    case 10:
    case 11:
        return "Primavera";
    default:
        return "Mes inválido";
}

// switch expresion (más compacto)
string estacionDelAnio = mes switch
{
    12 or 1 or 2 => "Invierno",
    3 or 4 or 5 => "Verano",
    6 or 7 or 8 => "Otoño",
    9 or 10 or 11 => "Primavera",
    _ => "Mes inválido"
};

``