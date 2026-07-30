namespace AulaOnlineInterfaces.Exercicio4;

public class ProcessadorBoleto : IProcessarPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine("Processando Pagamento");
        Console.WriteLine("O pagamento do boleto no valor de R$" + valor + " foi aprovado!");  
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("O pagamento do boleto foi cancelado!");
    }
    
}