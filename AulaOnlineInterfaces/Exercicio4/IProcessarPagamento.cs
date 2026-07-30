namespace AulaOnlineInterfaces.Exercicio4;

public interface IProcessarPagamento
{
    void ProcessarPagamento(decimal valor);
    void CancelarPagamento();
}