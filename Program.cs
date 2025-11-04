using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("S = segundos => 10s = 10 segundos");
            Console.WriteLine("M = minutos => 1m = 1 minuto");
            Console.WriteLine("0 = sair");
            Console.WriteLine("Quanto tempo deseja contar? ");

            string data = Console.ReadLine()?.ToLower() ?? "";
            if (data == "0")
            {
                Console.WriteLine("Adios Muchaco!");
                System.Environment.Exit(0);
            }

            if (string.IsNullOrEmpty(data) || data.Length < 2)
            {
                Console.WriteLine("Entrada inválida. Tente novamente.");
                Thread.Sleep(2500);
                Menu();
            }
            
            char type = char.Parse(data.Substring(data.Length - 1, 1));
            int time = int.Parse(data.Substring(0, data.Length - 1));

            int multiplier = 1;

            if (type == 'm'){
                multiplier = 60;
            } else if (type == 's') {
                multiplier = 1;
            } else {
                Console.WriteLine("Tipo de tempo inválido, favor usar 's' para segundos ou 'm' para minutos.");
                Thread.Sleep(2500);
                Menu();
            }
                
            PreStart(time * multiplier);    

        }

        static void PreStart(int time)
        {
            Console.Clear();
            Console.WriteLine("Ready...");
            Thread.Sleep(1000);
            Console.Clear();
            Console.WriteLine("Set...");
            Thread.Sleep(1000);
            Console.Clear();
            Console.WriteLine("Go...");
            Thread.Sleep(1000);

            Start(time);
        }
        static void Start(int limite)
        {

            int contador = 0;

            while (contador <= limite)
            {
                Console.Clear();
                Console.WriteLine(contador);
                Thread.Sleep(1000);
                contador++;
            }

            Console.Clear();
            Console.WriteLine("Stopwatch finalizado!");
            Thread.Sleep(2500);
        }

    }
}
