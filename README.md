# Coding Dojo · TDD
## Calculadora de Descuento — Pediditos

Práctica del ciclo Red · Green · Refactor.

### Cómo arrancar

```bash
cd CalculadoraDescuento
dotnet test
```

El primer test va a fallar (NotImplementedException). Esa es la luz ROJA — está bien.

### Las 5 reglas (no las implementes todas a la vez)

1. **R1**: Si compra 1 pizza, sin descuento.
2. **R2**: Si compra 3 o más, 10% de descuento.
3. **R3**: Si el monto pasa de 1000, 5% adicional.
4. **R4**: Combinables: 3+ pizzas Y monto > 1000 → 15% total.
5. **R5**: Tope máximo 20% — nunca más.

### Pasos del dojo

1. **Por pareja**: driver (escribe) + navigator (dicta). Cambian roles cada 5 min.
2. Un test por regla. NO los escribas todos al inicio.
3. RED → GREEN → REFACTOR antes de pasar al siguiente test.
4. Commit después de cada GREEN. Querés poder volver atrás si algo se rompe.
5. Al final, cada pareja muestra UN ciclo completo (test → mínimo código → refactor).

### Si no tienen .NET

Pueden traducir esto a su lenguaje preferido:

- **Jest (JS/TS)**: ver Descuento.test.js (incluido como referencia)
- **PyTest (Python)**: ver test_descuento.py
- **JUnit (Java)**: similar a la versión C# — usar `@Test` y `assertEquals`

Los conceptos de TDD son universales · la sintaxis cambia · la disciplina no.

— Ing. Gadi Orellana
