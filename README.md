# Módulo de Capitalización Recursiva — Interés Compuesto

Programa de consola en C# (.NET 8) que calcula el Monto Total Acumulado de una
inversión aplicando **interés compuesto anual**, implementado mediante una
**función recursiva** (sin uso de bucles `for`/`while` para el cálculo).

## Modelo matemático

- **Caso base:** `C(0) = m`
- **Caso recursivo:** `C(n) = C(n-1) * (1 + i)`, para `n > 0`, con `i = X/100`

Donde:
| Variable | Descripción |
|---|---|
| `m` | Capital inicial depositado |
| `X` | Tasa de interés anual (%) |
| `i` | Interés en factor decimal (X/100) |
| `n` | Tiempo de la inversión en años |
| `C(n)` | Monto total acumulado después de `n` años |

## Estructura del proyecto

```
InteresCompuesto/
└── InteresCompuesto/
    ├── Program.cs                # Lógica principal y función recursiva
    └── InteresCompuesto.csproj   # Archivo de proyecto .NET
```

## Función recursiva principal

```csharp
public static double CalcularMontoAcumulado(double capitalInicial, double tasaInteres, int n)
{
    if (n < 0)
        throw new ArgumentException("El numero de anios (n) no puede ser negativo.");

    if (n == 0)                      // Caso base
        return capitalInicial;

    double i = tasaInteres / 100.0;
    return CalcularMontoAcumulado(capitalInicial, tasaInteres, n - 1) * (1 + i); // Caso recursivo
}
```

## Cómo ejecutar

Requiere [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
cd InteresCompuesto
dotnet run
```

El programa solicitará:
1. Capital inicial (m)
2. Tasa de interés anual en % (X)
3. Tiempo de la inversión en años (n) — **no se aceptan valores negativos**

## Ejemplo de uso

Entrada: `m = 1000`, `X = 10`, `n = 5`

```
Año 0: $1000.00 (Caso Base)
Año 1: $1100.00
Año 2: $1210.00
Año 3: $1331.00
Año 4: $1464.10
Año 5: $1610.51
```

## Criterios de aceptación cubiertos

- [x] Maneja `n = 0` devolviendo el capital inicial.
- [x] La tasa se convierte internamente a su equivalente decimal (`i = X/100`).
- [x] Soporta valores decimales para capital y tasa.
- [x] Implementación 100% recursiva, sin bucles `for`/`while` en el cálculo.
