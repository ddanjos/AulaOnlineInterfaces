using System;
using AulaOnlineInterfaces.Exercicio1;
using AulaOnlineInterfaces.Exercicio2;
using AulaOnlineInterfaces.Exercicio3;
using AulaOnlineInterfaces.Exercicio4;
using AulaOnlineInterfaces.Exercicio5;

namespace AulaOnlineInterfaces
{
    class Program
    {
        static void Main(string[] args)
        {
           // Exercicio1();
          //  Exercicio2();
          //  Exercicio3();
          //    Exercicio4();
              Exercicio5();
        }

        private static void Exercicio1()
        {
            Cachorro dog = new Cachorro();
            dog.Falar();    
            dog.Mover();
            Gato cat = new Gato();
            cat.Falar();
            cat.Mover();
            Passaro piupiu = new  Passaro();
            piupiu.Falar();
            piupiu.Mover();
        }

        private static void Exercicio2()
        {
            Triangulo triangulo = new Triangulo(10,20,10,11,20);
            Circulo circle = new Circulo(10);
            Retangulo retangulo = new Retangulo(10, 20);

            Console.WriteLine("Triangulo - Area: " + triangulo.CacularArea() + " Perimetro: " + triangulo.CalcularPerimetro() );
            Console.WriteLine("Circulo - Area: "   + circle.CacularArea()    + " Perimetro: " + circle.CalcularPerimetro() );
            Console.WriteLine("Retangulo - Area: " + retangulo.CacularArea() + " Perimetro: " + retangulo.CalcularPerimetro() );
        }

        private static void Exercicio3()
        {
            PlayerMP3 mp3 = new PlayerMP3();
            PlayerStreaming streaming = new PlayerStreaming();
            PlayerVideo video =  new PlayerVideo();
            
            mp3.Play();
            mp3.Pause();
            mp3.Avancar(30) ;
            mp3.Stop();
            
            streaming.Avancar(10);
            streaming.Play();   
            streaming.Stop();
            streaming.Pause();
            
            video.Play();
            video.Pause();
            video.Stop();
            video.Avancar(30);
        }

        private static void Exercicio4()
        {
            ProcessadorCartaoCredito cartao = new ProcessadorCartaoCredito();
            cartao.ProcessarPagamento(200);
            cartao.CancelarPagamento();

            ProcessadorBoleto boleto = new ProcessadorBoleto();
            boleto.ProcessarPagamento(655);
            boleto.CancelarPagamento();
             
            ProcessadorPayPal payPal = new ProcessadorPayPal();
            payPal.CancelarPagamento();
            payPal.ProcessarPagamento(411);
        }

        private static void Exercicio5()
        {
            Carro car = new Carro();
            car.IniciarViagem("Floripa");
            car.FinalizarViagem();

            Aviao viao = new Aviao();
            viao.IniciarViagem("Ibiza");
            viao.FinalizarViagem();
            
            Trem trem = new Trem();
            trem.IniciarViagem("Marrocos");
            trem.FinalizarViagem();
        }
    }
    
}

