using System;

namespace ex3
{
    class Program
    {
        static void Main(string[] args)
        {
            string palavra;
            int i;

            Console.Write("Digite uma palavra: ");
            palavra = Console.ReadLine();

            Console.WriteLine("\nVogals da palavra: (8) \n", palavra);

            char[] vetor = palavra.ToCharArray();

            int tamanho = vetor.Length;

            for (i = 0; i < tamanho; i++)
            {
                if (vetor[i] == 'a' || vetor[i] == 'e' || vetor[i] == 'i' || vetor[i] == 'o' || vetor[i] == 'u')
                Console.Write(" (0)", vetor[i]);
            }
            Console.ReadKey();
        }
    }
}