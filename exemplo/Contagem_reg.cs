using System;

namespace contagem_regressiva;

public static class ContagemRegressiva
{
    public static void Executar()
    {
        Console.WriteLine("Digite o numero que você deseja fazer uma contagem regressiva: ");
        int n = int.Parse(Console.ReadLine()!);

        for (int i = n; i >= 0; i--)
        {
            Console.WriteLine(i);
        }
    }
}