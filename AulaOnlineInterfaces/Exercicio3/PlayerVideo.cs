namespace AulaOnlineInterfaces.Exercicio3;

public class PlayerVideo : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("Reproduzindo o vídeo Como estudar inglês");
    }

    public void Pause()
    {
        Console.WriteLine("A reprodução foi pausada");
    }
    public void Stop()
    {
        Console.WriteLine("A reprodução do vídeo foi interrompido.");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine("Foram avançados " + segundos + " Segundos");
    }
}