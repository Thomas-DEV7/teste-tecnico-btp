using System;
using System.Text;

namespace Teste1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Remoção de caracteres duplicados adjacentes ===");
            Console.Write("Digite uma string alfanumérica: ");

            string entrada = Console.ReadLine();

            if (entrada == null)
                return;

            string resultado = RemoverDuplicadosAdjacentes(entrada);

            Console.WriteLine();
            Console.WriteLine($"Entrada original : {entrada}");
            Console.WriteLine($"Resultado tratado: {resultado}");
        }

        static string RemoverDuplicadosAdjacentes(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            StringBuilder sb = new StringBuilder();

            char ultimo = texto[0];
            sb.Append(ultimo);

            for (int i = 1; i < texto.Length; i++)
            {
                char atual = texto[i];

                if (atual != ultimo)
                {
                    sb.Append(atual);
                    ultimo = atual;
                }
            }

            return sb.ToString();
        }
    }
}
