using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a quantidade de ingressos inteiros: ");
        int ingressosInteiros = int.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade de ingressos meia-entrada: ");
        int ingressosMeia = int.Parse(Console.ReadLine());

        Console.Write("Digite o dia da semana do filme: ");
        string diaSemana = Console.ReadLine().ToLower();

        Console.Write("O filme é nacional? (true/false): ");
        bool filmeNacional = bool.Parse(Console.ReadLine());

        double precoUnitario;

        if (filmeNacional)
        {
            precoUnitario = 5.0; 
        }
        else if (diaSemana == "quarta-feira")
        {
            precoUnitario = 14.25;
        }
        else
        {
            precoUnitario = 28.50;
        }

        double total = (ingressosInteiros * precoUnitario) + (ingressosMeia * precoUnitario / 2);

        Console.WriteLine($"O total a se pagar pelos ingressos é R$ {total:F2}");
    }
}
