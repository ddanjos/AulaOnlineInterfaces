namespace AulaOnlineInterfaces.Exercicio5;

public class Carro : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine("O carro está partindo para " + destino + " chegaremos em breve");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("O carro chegou no destino!");
    }
}