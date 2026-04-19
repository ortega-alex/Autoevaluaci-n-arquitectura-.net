# Cloud Resource Management System

## Structure

```
src/
├── Domain/
│   ├── Entities/
│   │   ├── CloudResource.cs        (abstract base class)
│   │   ├── VirtualMachine.cs       (inherits CloudResource)
│   │   └── ManagedDatabase.cs     (inherits CloudResource)
│   └── Interfaces/
│       ├── IMonthlyBillable.cs    (billing behavior)
│       └── IResourceRepository.cs (persistence abstraction)
│
├── Application/
│   ├── DTOs/
│   │   ├── VirtualMachineRequestDto.cs
│   │   ├── DatabaseRequestDto.cs
│   │   └── ResourceResponseDto.cs
│   ├── Services/
│   │   └── ResourceService.cs     (business logic)
│   └── Interfaces/
│       └── IResourceService.cs     (DI abstraction)
│
├── Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs        (EF Core DbContext)
│   └── Repositories/
│       └── ResourceRepository.cs   (implements IResourceRepository)
│
└── WebApi/
    ├── Controllers/
    │   └── ResourcesController.cs (endpoints)
    └── Program.cs                 (DI registration)
```

## Principles

- **SRP**: Each class has one responsibility
- **ISP**: Interfaces are specific (IMonthlyBillable, IResourceService)
- **DIP**: High-level modules (Application) depend on abstractions (Interfaces)
- **OCP**: Open for extension, closed for modification

## Rules

1. Zero domain entities in presentation layer (Controllers)
2. No LINQ in Controllers for calculations
3. Use foreach/while for iterations, switch for region discounts
4. Premium resources get Q100 surcharge automatically