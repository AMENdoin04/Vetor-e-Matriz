using System;

namespace Ex5
{
    class Program
    {
        static void Main(string[] args)
        {
            const int tam = 10;
            string[] cursos = new string[tam];

            Console.WriteLine("* Times de Futebol *\n");

            //Chamada para execução do método para cadastro de cursos
            cursos = cadastroCursos();

            Console.WriteLine("\n** Times cadastrados no Vetor **\n");
            for (int x = 0; x < cursos.Length; x++)
            {
                Console.WriteLine("{0}º Time: {1}", x + 1, cursos[x]);
            }
            Console.ReadKey();
        }

        static string[] cadastroCursos()
        {
            string[] vetorAuxiliar = new string[5];

            //Entrada dos dados no vetor

            for (int x = 0; x < 5; x++)
            {
                Console.Write("Digite o nome do {0}º Time: ", x + 1);
                vetorAuxiliar[x] = Console.ReadLine();
            }

            return vetorAuxiliar;
        }
    }
}