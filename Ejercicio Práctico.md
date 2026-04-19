# Ejercicio Práctico Integrador (Autoevaluación)

Para consolidar el aprendizaje de esta guía, le invitamos a construir desde cero una Web
API en .NET utilizando Entity Framework Core (con base de datos en memoria o SQLite).
Nota: Como estándar de la industria, el código (clases, propiedades y métodos) debe
estar estrictamente en inglés.

Contexto: Cloud Resource Management System (Sistema de Gestión de Recursos Cloud)
Debe construir el núcleo de un sistema tipo IaaS (Infrastructure as a Service) que gestiona
el aprovisionamiento de distintos recursos en la nube, calculando sus costos operativos
en base a sus especificaciones técnicas.

1. Requerimientos de Dominio (POO e Interfaces):
    * Superclase Abstracta: Cree la clase CloudResource con las propiedades: Id
(Guid), ResourceName (string), Region (string), BaseHourlyRate (decimal),
Premium(boolean).
    * Herencia: Cree dos clases que hereden de la superclase:
        * VirtualMachine: Agregue propiedades como name, CpuCores (int) y
RamMemoryGb (int).
        * ManagedDatabase: Agregue propiedades como name, DatabaseEngine
(string) y StorageCapacityGb (int).
    * Interfaces: Cree la interfaz IMonthlyBillable con el método decimal
CalculateEstimatedMonthlyCost(int activeHours).
        * VirtualMachine y ManagedDatabase deben implementar esta interfaz
con lógicas distintas (Ejemplo: El costo de la VM aumenta según sus Cores,
mientras que el de la Base de Datos aumenta según su almacenamiento).

2. Requerimientos de API (REST Controllers):
    * Implemente endpoints para aprovisionar (crear) recursos: POST
/api/resources/virtual-machines y POST /api/resources/managed-databases.
    * Implemente un endpoint para listar el inventario: GET /api/resources. Este debe
listar todos los recursos aprovisionados (polimorfismo), devolviendo su información
básica y el costo estimado mensual (asumiendo un estándar de 730 horas al mes).

3. Restricciones de Calidad y Arquitectura (Obligatorias):
    * Cero Entidades en la Presentación: Está estrictamente prohibido recibir o devolver
las clases de dominio (VirtualMachine, CloudResource, etc.) en los controladores.
Debe diseñar DTOs (ej. VirtualMachineRequestDto, ResourceResponseDto).
    * Inversión de Dependencias (DIP): Está prohibido instanciar el DbContext o clases
de lógica en los controladores (ej. new ResourceService()). Debe crear e inyectar
interfaces (ej. IResourceService).
    * Separación de Responsabilidades: El controlador solo debe recibir la petición,
validar el DTO y llamar al servicio. La lógica de negocio pertenece a la capa de
Servicios.
    * Lógica de Flujo Obligatoria: *En el endpoint GET /api/resources, no puede utilizar
LINQ (.Sum(), .ForEach(), etc.) para calcular el costo total de los recursos. Debe
demostrar el uso correcto de estructuras de control iterativas clásicas (foreach o
while) y el uso de un switch para aplicar descuentos o recargos lógicos (Ej. si la
región es "us-east-1", aplicar un 5% de descuento).
    * Lógica Financiera: Si la propiedad nombre de cualquier objeto que se intenta
guardar contiene la palabra "Premium" (sin importar mayúsculas o minúsculas),
debe tener un recargo automáticamente de Q100.00; y actualizar el campo
“premiun” a TRUE de ser necesario. Si al insertar un objeto la propiedad “premium”
enviada tiene activo (TRUE) el campo “premium” validar que se haga un recargo
de Q100.00.