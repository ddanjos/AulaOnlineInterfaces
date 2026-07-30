namespace AulaOnlineInterfaces.Exercicio3;

public class PlayerMP3 : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("Tocando Lucid Dreams no seu MP3");
    }

    public void Pause()
    {
        Console.WriteLine("A reprodução foi pausada");
    }
    public void Stop()
    {
        Console.WriteLine("A reprodução da música foi interrompida.");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine("Foram avançados " + segundos + " Segundos");
    }
}