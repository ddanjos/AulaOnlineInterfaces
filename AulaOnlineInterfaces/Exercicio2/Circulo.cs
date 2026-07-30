namespace AulaOnlineInterfaces.Exercicio2;

public class Circulo :IFormaGeometrica
{
    
    public double Area { get; set; }
    public double Perimetro { get; set; }
    public double Raio { get; set; }

    public Circulo(double raio)
    {
        Raio = raio;
    }

    public double CacularArea()
    {
        return Area = Math.PI * Math.Pow(Raio, 2);
    }

    public double CalcularPerimetro()
    {
        return Perimetro = 2 * Math.PI * Raio;
    }
}