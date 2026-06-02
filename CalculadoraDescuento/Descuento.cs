// Coding Dojo · TDD · Ingeniería de Software I
//
// REGLAS DEL EJERCICIO:
// Aplicar TDD para implementar las siguientes reglas de descuento:
//
//   R1: Si compra 1 pizza, sin descuento.
//   R2: Si compra 3 o más, 10% de descuento.
//   R3: Si el monto pasa de 1000, 5% adicional.
//   R4: Combinables: 3+ pizzas Y monto > 1000 → 15% total.
//   R5: Tope máximo 20% — nunca más.
//
// IMPORTANTE:
//   - NO implementes nada aún. Empezá por escribir el primer test en Tests/DescuentoTests.cs
//   - Hacé que falle (RED), luego mínimo código aquí para pasarlo (GREEN), luego refactorizá.
//   - Avanzá test por test (R1 → R2 → R3 → R4 → R5).
using System;

namespace CalculadoraDescuento;

public class Descuento
{
    // TU IMPLEMENTACIÓN VA ACÁ.
    // Empezá tras escribir el primer test que falle.

    public decimal Calcular(decimal monto, int cantidadPizzas)
    {
        
        //en este caso lo minimo que debe de hacer para R1 es devolver le monto.
        return monto;
    }

    public decimal Calcular10Descuento(decimal monto, int cantidadPizzas)
    {
        if (cantidadPizzas >= 3) return monto * 0.9m;
        return monto;
    }
}
