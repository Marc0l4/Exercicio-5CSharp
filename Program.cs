using System;

class Program
{
    static void Main()
    {
        Nota();
    }

    static void Nota()
    {
        Console.Write("Digite sua nota: ");
        int nota = int.Parse(Console.ReadLine() ?? "0");
        if (nota >= 70)
        {
            Console.WriteLine("Aprovado!");
        }
        else
        {
            Console.WriteLine("Reprovado!");
        }
    }


}