namespace AulaOnlineInterfaces.Exercicio1;

public class Cachorro : IAnimal
{
    public void Falar()
    {
        Console.WriteLine("O cachorro está latindo");
    }

    public void Mover()
    {
        Console.WriteLine("O cachorro está se movendo");
    }
}