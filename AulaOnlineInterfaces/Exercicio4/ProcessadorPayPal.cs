namespace AulaOnlineInterfaces.Exercicio4;

public class ProcessadorPayPal : IProcessarPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine("Processando Pagamento");
        Console.WriteLine("O pagamento via PayPal no valor de R$" + valor + " foi aprovado!");  
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("O pagamento via PayPal foi cancelado!");
    }

}