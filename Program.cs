using System;

class Fibonacci
{
    static void Main()
    {
        Console.Write("Digite a quantidade de elementos: ");
        int x = int.Parse(Console.ReadLine() ?? string.Empty);

        if (x <= 0)
        {
            Console.WriteLine("O valor deve ser maior que zero.");
            return;
        }

        int anterior = 0;
        int atual = 1;

        for (int i = 0; i < x; i++)
        {
            if (i == 0)
            {
                Console.Write(anterior);
            }
            else if (i == 1)
            {
                Console.Write(", " + atual);
            }
            else
            {
                int proximo = anterior + atual;
                anterior = atual;
                atual = proximo;
                Console.Write(", " + atual);
            }
        }

        Console.WriteLine();
    }
}