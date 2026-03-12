using System;

namespace desconto;

public static class Desconto
{
    public static void Executar()
    {
        Console.WriteLine("digite o valor do produto: ");
        double valor = double.Parse(Console.ReadLine()!);

        Console.WriteLine("digite a porcentagem de desconto: ");
        double porcentagem = double.Parse(Console.ReadLine()!);

        double desconto = valor * porcentagem / 100;
        double valorFinal = valor - desconto;

        Console.WriteLine("o valor do desconto é: " + desconto);
        Console.WriteLine("o valor final do produto é: " + valorFinal);


    }

    
}