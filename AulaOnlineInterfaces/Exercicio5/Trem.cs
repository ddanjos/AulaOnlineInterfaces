namespace AulaOnlineInterfaces.Exercicio5;

public class Trem : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine("O trem está partindo para " + destino + " chegaremos em breve");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("O trem chegou no destino!");
    }
}