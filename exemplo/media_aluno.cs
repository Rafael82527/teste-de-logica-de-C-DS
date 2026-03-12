using System;

namespace media_al;

public static class MediaAluno
{
    public static void Executar()
    {
        Console.WriteLine("Digite o nome do aluno: ");
        string name = Console.ReadLine()!;

        Console.WriteLine("gigite a primeira nota: ");
        int n1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("digite a segunda nota: ");
        int n2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("digite a terceira nota: ");
        int n3 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("A media do aluno " + name + " é " + (n1 + n2 + n3) / 3);


    }

    
}