using System;
using Xunit;
using Application; // Namespace donde está Figura261E01

namespace Application.UnitTest
{
    public class TestTriangulo
    {
        // 1. UNIT TEST: Perímetro P = a + b + c
        [Theory(DisplayName = "UnitTestTrianguloPerimetro")]
        [InlineData(3, 4, 5, 12)]
        [InlineData(5, 12, 13, 30)]
        [InlineData(10, 10, 10, 30)]
        [InlineData(6, 8, 10, 24)]
        [InlineData(7, 24, 25, 56)]
        [InlineData(8, 15, 17, 40)]
        [InlineData(9, 40, 41, 90)]
        [InlineData(11, 60, 61, 132)]
        [InlineData(12, 35, 37, 84)]
        [InlineData(20, 21, 29, 70)]
        [InlineData(2, 2, 3, 7)]
        [InlineData(5, 5, 8, 18)]
        [InlineData(10, 10, 5, 25)]
        [InlineData(1.5, 2.5, 3.5, 7.5)]
        [InlineData(0.5, 0.5, 0.5, 1.5)]
        [InlineData(100, 100, 100, 300)]
        [InlineData(15, 20, 25, 60)]
        [InlineData(1, 1, 1, 3)]
        [InlineData(50, 40, 30, 120)]
        [InlineData(9, 9, 9, 27)]
        public void TrianguloPerimetro_CalculatesCorrectly(double a, double b, double c, double esperado)
        {
            // ACT
            double resultado = Figura261E01.Perimetro(a, b, c); 
            Assert.Equal(esperado, resultado);
        }

        // 2. UNIT TEST: Área A = (b * d) / 2
        [Theory(DisplayName = "UnitTestTrianguloArea")]
        [InlineData(10, 5, 25)]
        [InlineData(4, 3, 6)]
        [InlineData(6, 8, 24)]
        [InlineData(5, 10, 25)]
        [InlineData(20, 10, 100)]
        [InlineData(8, 4, 16)]
        [InlineData(3, 3, 4.5)]
        [InlineData(12, 12, 72)]
        [InlineData(100, 2, 100)]
        [InlineData(1, 1, 0.5)]
        [InlineData(7, 3, 10.5)]
        [InlineData(9, 9, 40.5)]
        [InlineData(15, 4, 30)]
        [InlineData(2.5, 4, 5)]
        [InlineData(5, 2.5, 6.25)]
        [InlineData(10, 0.5, 2.5)]
        [InlineData(50, 50, 1250)]
        [InlineData(2, 100, 100)]
        [InlineData(11, 5, 27.5)]
        [InlineData(6, 6, 18)]
        public void TrianguloArea_CalculatesCorrectly(double b, double d, double esperado)
        {
            // ACT
            double resultado = Figura261E01.Area(b, d);
            Assert.Equal(esperado, resultado);
        }

        // 3. UNIT TEST: Volumen V = A * hPrisma
        [Theory(DisplayName = "UnitTestTrianguloVolumen")]
        [InlineData(25, 10, 250)]
        [InlineData(6, 5, 30)]
        [InlineData(24, 2, 48)]
        [InlineData(25, 4, 100)]
        [InlineData(100, 1, 100)]
        [InlineData(16, 10, 160)]
        [InlineData(4.5, 2, 9)]
        [InlineData(72, 10, 720)]
        [InlineData(100, 5, 500)]
        [InlineData(0.5, 10, 5)]
        [InlineData(10.5, 2, 21)]
        [InlineData(40.5, 10, 405)]
        [InlineData(30, 3, 90)]
        [InlineData(5, 4, 20)]
        [InlineData(6.25, 2, 12.5)]
        [InlineData(2.5, 10, 25)]
        [InlineData(1250, 2, 2500)]
        [InlineData(100, 0.5, 50)]
        [InlineData(27.5, 2, 55)]
        [InlineData(18, 3, 54)]
        public void TrianguloVolumen_CalculatesCorrectly(double area, double hPrisma, double esperado)
        {
            // ACT: Llama a Figura261E01.Volumen (Tu nombre de método)
            double resultado = Figura261E01.Volumen(area, hPrisma);
            Assert.Equal(esperado, resultado);
        }

        public void IntegracionTrianguloVolumen_CalculatesAreaThenVolume(double b, double d, double hPrisma, double esperado)
        {
            // ARRANGE/ACT: INTEGRA dos funciones
            double area = Figura261E01.Area(b, d);
            double resultado = Figura261E01.Volumen(area, hPrisma);
            
            Assert.Equal(esperado, resultado);
        }
    }
}