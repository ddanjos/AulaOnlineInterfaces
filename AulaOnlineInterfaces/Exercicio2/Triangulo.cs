namespace AulaOnlineInterfaces.Exercicio2;

public class Triangulo : IFormaGeometrica
{
    public double Area { get; set; }
    public double Perimetro { get; set; }
    public double Base {get; set;}
    public double Altura {get; set;}
    public double A {get; set;}
    public double B {get; set;}
    public double C  {get; set;}

    public Triangulo(double a, double b, double c, double bBase, double altura)
    {
        A = a;
        B = b;
        C = c;
        Base = bBase;
        Altura = altura;
    }
    public double CalcularPerimetro()
    {
        return Perimetro = A  + B + C;
    }

    public double CacularArea()
    {
        return Area = Base * Altura / 2;
    }
}