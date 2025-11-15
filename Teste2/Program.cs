using System;

namespace Teste2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Sequência de Fibonacci ===");
            Console.Write("Digite um número inteiro, positivo, maior que 0 e menor que 20: ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int numero) || numero <= 0 || numero >= 20)
            {
                Console.WriteLine("Entrada inválida. É necessário informar um número inteiro entre 1 e 19.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Gerando {numero} números da sequência de Fibonacci:");

            int a = 1;
            int b = 1;

            if (numero >= 1) Console.Write(a);
            if (numero >= 2) Console.Write(" " + b);

            for (int i = 3; i <= numero; i++)
            {
                int c = a + b;
                Console.Write(" " + c);
                a = b;
                b = c;
            }

            Console.WriteLine();
        }
    }
}
