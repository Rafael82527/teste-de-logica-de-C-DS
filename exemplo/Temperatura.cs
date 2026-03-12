using System;

namespace temperatura;

public static class temperatura01
{
    public static void Executar()
    {
        Console.WriteLine("Digite a temperatura desejada: ");
        int temperatura = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite 1 para Celsius: ");
        Console.WriteLine("Digite 2 para Fahrenheit: ");
        Console.WriteLine("Digite 3 para Kelvin: ");
        int escala = int.Parse(Console.ReadLine()!);

        if (escala == 1)
        {
            Console.WriteLine("Fahrenheit: " + (temperatura * 1.8 + 32));
            Console.WriteLine("Kelvin: " + (temperatura + 273));
        }
        else if (escala == 2)
        {
            Console.WriteLine("Celsius: " + (temperatura - 32) / 1.8);
            Console.WriteLine("Kelvin: " + ((temperatura - 32) * 5 / 9 + 273));
        }
        else if (escala == 3)
        {
            Console.WriteLine("Celsius: " + (temperatura - 273));
            Console.WriteLine("Fahrenheit: " + ((temperatura - 273) * 1.8 + 32));
        }
        else
        {
            Console.WriteLine("insira um valor valido");
        }
        
    }
}