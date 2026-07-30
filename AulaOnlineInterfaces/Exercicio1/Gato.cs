namespace AulaOnlineInterfaces.Exercicio1;

public class Gato : IAnimal
{
    public void Falar()
    {
        Console.WriteLine("O gato está miando");
    }

    public void Mover()
    {
        Console.WriteLine("O gato está se movendo");
    }
}