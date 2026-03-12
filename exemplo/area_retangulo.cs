using System;

namespace area_ret01;

public static class AreaRetangulo
{
    public static void Executar()
    {
        Console.WriteLine("gigite a base(b): ");
        int b = int.Parse(Console.ReadLine()!);

        Console.WriteLine("gigite a altura(h): ");
        int h = int.Parse(Console.ReadLine()!);

        Console.WriteLine("a area do retangulo é: " + (b * h));


    }

    
}
