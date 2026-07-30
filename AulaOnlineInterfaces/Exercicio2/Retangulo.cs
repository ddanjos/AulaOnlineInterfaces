namespace AulaOnlineInterfaces.Exercicio2;

public class Retangulo : IFormaGeometrica
{
    public double Area { get; set; }
    public double Perimetro { get; set; }
    public double Base {get; set;}
    public double Altura { get; set; }

    public Retangulo(double bBase, double altura)
    
    {
     Base = bBase;
     Altura = altura;    
    }
    public double CalcularPerimetro()
    {
            return Perimetro = 2 * (Base + Altura);
    }

    public double CacularArea()
    {
        return Area = Base * Altura;
    }
}