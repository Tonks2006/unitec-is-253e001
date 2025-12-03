using System.Timers;

double lado1 = 7;
double lado2 = 7;
double lado3 = 7;
double baseTriangulo = 7;
double alturaTriangulo = 6.06;

double Perimetro = Application.Figura261E01.Perimetro(lado1, lado2, lado3);
double Area = Application.Figura261E01.Area(baseTriangulo, alturaTriangulo);
double Volumen = Application.Figura261E01.Volumen(Area, alturaTriangulo);

Console.WriteLine($"El perimetro de la base de un prisma triangular de lados {lado1}cm, {lado2}cm, {lado3}cm, es {Perimetro}cm");
Console.WriteLine($"El area de la base del triangulo es {Area}cm2");
Console.WriteLine($"El volumen del prisma triangular con altura de {alturaTriangulo}cm es {Volumen}cm3");
