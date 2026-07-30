namespace AulaOnlineInterfaces.Exercicio3;

public interface IReprodutorMultimidia
{
    void Play();
    void Pause();
    void Stop();
    void Avancar(int segundos);
}