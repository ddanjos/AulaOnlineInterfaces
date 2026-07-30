namespace AulaOnlineInterfaces.Exercicio3;

public class PlayerStreaming : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("Você está assistindo um maluco no pedaço");
    }

    public void Pause()
    {
        Console.WriteLine("A série foi pausada");
    }
    public void Stop()
    {
        Console.WriteLine("A reprodução foi interrompida.");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine("Foram avançados " + segundos + " Segundos da sua série");
    } 
}