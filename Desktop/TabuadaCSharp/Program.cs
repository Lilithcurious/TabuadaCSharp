using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("---------- Tabuada ----------");
        Console.WriteLine("Digite qual tabuada você quer ver (1 a 10) ou pressione Enter para sair:");

        while (true)
        {
            string input = Console.ReadLine();

            // Se o usuário pressionar Enter sem digitar nada, sai
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Saindo... Até logo!");
                break;
            }

            // Tenta converter a entrada para número
            if (int.TryParse(input, out int numero))
            {
                if (numero >= 1 && numero <= 10)
                {
                    Console.WriteLine($"\nTabuada do {numero}:");
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine($"{numero} x {i} = {numero * i}");
                    }
                }
                else
                {
                    Console.WriteLine("Poxa! Leia novamente, era de 1 a 10.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida! Por favor, digite um número de 1 a 10 ou pressione Enter para sair.");
            }

            Console.WriteLine("\nPressione Enter para continuar ou digitar outra tabuada...");
        }
    }
}
