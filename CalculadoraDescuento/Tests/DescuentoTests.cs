// Tests del Coding Dojo · TDD
//
// PASO 1 — RED:
//   Escribí UN test que falle. NO escribas todos los tests al inicio.
//   Empezá por la regla más simple (R1).
//
// PASO 2 — GREEN:
//   En Descuento.cs, escribí el MÍNIMO código para que el test pase.
//   No te adelantes a las otras reglas.
//
// PASO 3 — REFACTOR:
//   Mejorá el código manteniendo el test verde.
//
// REPETÍ: escribí el siguiente test (R2), volvé al paso 1.

using Xunit;

namespace CalculadoraDescuento.Tests;

public class DescuentoTests
{
    [Fact]
    public void Calcular_UnaPizza_NoAplicaDescuento()
    {
        // Arrange
        var calc = new Descuento();

        // Act
        var resultado = calc.Calcular(monto: 100m, cantidadPizzas: 1);

        // Assert
        Assert.Equal(100m, resultado);
    }

    [Fact]
    public void Calcular_TresPizzas_Descuento()
    {
        // Arrange
        var calc = new Descuento();

        // Act
        var resultado = calc.Calcular10Descuento(monto: 100m, cantidadPizzas: 3);

        // Assert
        Assert.Equal(90m, resultado);
    }

    // PRÓXIMO TEST (R2) — descomentar cuando el anterior pase:
    // [Fact]
    // public void Calcular_TresPizzas_AplicaDiezPorCiento() { ... }

    // R3: monto > 1000 → 5% adicional
    // R4: 3+ pizzas Y monto > 1000 → 15% total
    // R5: tope 20% — nunca más
}
