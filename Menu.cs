using System;
class BrickRace
{
    static void Main(string[] args)
{
        bool isRunning = true;

        while (isRunning)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    IniciarJogo();
                    break;

                case "2":
                    MostrarIntrucoes();
                    // Lógica para la opción 2
                    break;
                case "3":
                    MostrarUltimoResultado();
                    break;

                case "0":
                    Console.WriteLine("saindo do jogo...volte logo!");
                   isRunning = false;
break; 
                default:
                    Console.WriteLine("comando inválido!presione qualquer tecla para tentar de novo :)");
                    break;
            }
        }
}

static void MostrarMenu()
{
   Console.Clear();
        Console.WriteLine("╔═════════════════════════════════════════════╗");
        Console.WriteLine("║               BRICK RACE - C#               ║");
        Console.WriteLine("║          Corrida em C# - SA 03              ║");
        Console.WriteLine("╠═════════════════════════════════════════════╣");
        Console.WriteLine("║ 1 - Iniciar jogo                            ║");
        Console.WriteLine("║ 2 - Instruções                              ║");
        Console.WriteLine("║ 3 - Ver último resultado                    ║");
        Console.WriteLine("║ 0 - Sair                                    ║");
        Console.WriteLine("╚═════════════════════════════════════════════╝");
        Console.Write("Escolha uma opção: ");
    }

    static void IniciarJogo()
    {
        Console.Clear();
        Console.WriteLine("Iniciando o jogo... (lógica da partida entra aqui)");
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();
        // Lógica para iniciar o jogo
    }

    static void MostrarInstrucoes();
    {
        Console.Clear();
        Console.WriteLine("===INSTRUÇÕES===");
        Console.WriteLine("MISSÃO: desviar do maximo de obstaculos possiveis alternando entre as pistas.");
        Console.WriteLine("CONTROLES:utilize as setas do teclado 🡸 e 🡺 (ou com as teclas A/D) para trocar de pista.");

    }