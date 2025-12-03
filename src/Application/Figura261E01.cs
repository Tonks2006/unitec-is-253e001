
namespace Application;

public class Figura261E01
{
    public static double Perimetro(double lado1, double lado2, double lado3)
    {
        return lado1 + lado2 + lado3;
    }
    public static double Area(double baseTriangulo, double alturaTriangulo)
    {
        return (baseTriangulo * alturaTriangulo) / 2;

    }
    public static double Volumen(double Area, double alturaTriangulo)
    {
        return Area * alturaTriangulo;
    }
}   