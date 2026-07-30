namespace AulaOnlineInterfaces.Exercicio5;

public class Aviao : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine("O avião está decolando para " + destino + " chegaremos em breve");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("O avião chegou no destino!");
    }
    
}