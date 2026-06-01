// Coding Dojo · versión JavaScript / Jest
//
// Mismo ejercicio · sintaxis distinta.

const { Descuento } = require('./Descuento');

describe('Descuento', () => {
  test('una pizza no aplica descuento', () => {
    // Arrange
    const calc = new Descuento();
    // Act
    const resultado = calc.calcular(100, 1);
    // Assert
    expect(resultado).toBe(100);
  });

  // R2 — descomentar cuando R1 pase:
  // test('tres pizzas aplica 10%', () => {
  //   const calc = new Descuento();
  //   const resultado = calc.calcular(100, 3);
  //   expect(resultado).toBe(90);
  // });

  // R3: monto > 1000 → 5% adicional
  // R4: combinables 15%
  // R5: tope 20%
});
