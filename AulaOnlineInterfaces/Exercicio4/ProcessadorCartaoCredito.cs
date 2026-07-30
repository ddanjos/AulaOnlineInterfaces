namespace AulaOnlineInterfaces.Exercicio4;

public class ProcessadorCartaoCredito : IProcessarPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine("Processando Pagamento");
        Console.WriteLine("O pagamento via cartão de crédito no valor de R$" + valor + " foi aprovado!");  
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("O pagamento via cartão de crédito foi cancelado!");
    }
}