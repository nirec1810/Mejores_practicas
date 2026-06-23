# Best Practices Workshop — UDLA

Aplicación web **ASP.NET Core MVC** desarrollada como solución al taller de mejores prácticas y patrones de diseño de la Universidad de las Américas (UDLA). El sistema gestiona una flota de vehículos e implementa cuatro patrones GoF para resolver las restricciones técnicas del escenario propuesto.

---

## Contexto del Problema

Pepito, desarrollador junior de *Codificando Con Patrones Cía. Ltda.*, recibió una aplicación de gestión de automóviles con los siguientes problemas:

| # | Restricción | Descripción |
|---|---|---|
| 1 | Repositorio defectuoso | Los métodos CRUD de `IVehicleRepository` no funcionan como QA espera |
| 2 | BD no disponible | El esquema de base de datos no está listo; se necesita persistencia temporal |
| 3 | Escalabilidad del modelo | El negocio solicita 20+ propiedades por defecto en el siguiente sprint |
| 4 | Nuevos modelos de vehículos | El Arquitecto prevé la creación recurrente de modelos (Ford Escape, etc.) |

---

## Solución Implementada

Cada problema se resolvió con un patrón de diseño específico:

### 🔵 Singleton — `MemoryCollection`
Garantiza una única colección de vehículos en RAM mientras la base de datos no está disponible. El constructor privado impide crear instancias adicionales accidentalmente.

```csharp
// Una sola instancia en toda la aplicación
var coleccion = MemoryCollection.Instance;
```

### 🟢 Repository Pattern — `IVehicleRepository`
Abstrae el acceso a datos. Cuando la BD esté lista, el cambio es **una sola línea** en `ServicesConfiguration.cs`:

```csharp
// Actualmente (en memoria):
services.AddTransient<IVehicleRepository, MyVehiclesRepository>();

// Cuando la BD esté lista, solo cambiar esto:
services.AddTransient<IVehicleRepository, DBVehicleRepository>();
```

### Builder — `CarBuilder`
Centraliza los valores por defecto del modelo `Vehicle`. Agregar cada nueva propiedad del próximo sprint = un campo privado + un método setter. Sin tocar ningún otro archivo.

```csharp
var auto = new CarBuilder()
    .setColor("blue")
    .setModel("Mustang")
    .Build();
```

### Factory Method — `CarFactory`
Encapsula la creación de cada modelo. Nuevo modelo = nueva subclase. No se modifica código existente (Open/Closed).

```csharp
// Agregar Ford Escape: solo crear esta clase, nada más
public class FordEscapeFactory : CarFactory
{
    public override Car Create() => new Car("red", "Ford", "Escape");
}
```

---

---

## Cómo ejecutar

### Prerrequisitos

- [.NET Core SDK 3.1](https://dotnet.microsoft.com/en-us/download/dotnet/3.1)
- Visual Studio 2019+ o VS Code con extensión C#

### Ejecución local

```bash
# Clonar el repositorio
git clone https://github.com/<tu-usuario>/Best-Practices-Udla-Workshop.git
cd Best-Practices-Udla-Workshop

# Restaurar dependencias y ejecutar
cd BestPractices
dotnet restore
dotnet run
```

La aplicación estará disponible en `https://localhost:5001`.

---

## Patrones de Diseño Aplicados

| Patrón | Categoría | Clase principal | Problema resuelto |
|---|---|---|---|
| Singleton | Creacional | `MemoryCollection` | Persistencia temporal sin BD |
| Repository | Arquitectónico | `IVehicleRepository` | Desacoplar acceso a datos |
| Builder | Creacional | `CarBuilder` | Escalabilidad de propiedades |
| Factory Method | Creacional | `CarFactory` | Creación extensible de modelos |

---

## Notas de Implementación

- **Sin base de datos activa**: toda la persistencia ocurre en la `MemoryCollection` (Singleton). Los datos se pierden al reiniciar la aplicación — esto es intencional durante la fase de desarrollo.
- **Para migrar a BD real**: implementar los métodos en `DBVehicleRepository` y actualizar la línea de DI en `ServicesConfiguration.cs`.
- **Siguiente sprint**: agregar las 20 propiedades directamente en `CarBuilder` sin modificar controladores ni vistas.

---
