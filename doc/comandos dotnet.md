listar los sdks instalados
```bash
dotnet --list-sdks
```

crear una nueva solución
```bash
dotnet new sln
```

crear una nueva clase
```bash
dotnet new class
```

crear una bliblioteca de clases
```bash
dotnet new classlib -o [name]
```


crear un api rest
```bash
dotnet new webapi -o [name]
```

agreagr un proyecto a una solución
```bash
dotnet sln add [name]
```

agreagr referencias a un proyecto
```bash
cd [proyect] &&
dotnet add reference [path]
```

restaurar paquetes
```bash
dotnet restore
```

crear proyectos 
```bash
dotnet new build
```

establecer como proyecto de inicio
```bash
dotnet sln [name].sln
``` 

ejecutar proyecto
```bash
dotnet run
```
[nota] el comando funciona solo en proyecto que contengar un archivo Program.cs por ende se tiene que ejecutar en la ruta del proyecto o utilizar el tag --project [path]

ej:
```bash
dotnet run --project [path]
```

instalacion de paquetes
```bash
dotnet add package [package]
```

ej: 
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Swashbuckle.AspNetCore
```

listar paquetes instalados
```bash
dotnet list package
```