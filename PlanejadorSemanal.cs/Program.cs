using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PLANEJADOR SEMANAL - ATIVIDADES DO COTIDIANO ===\n");

        // Mostra o dia atual
        DateTime hoje = DateTime.Now;
        string diaAtual = hoje.ToString("dddd", new CultureInfo("pt-BR"));
        Console.WriteLine($"Hoje é {diaAtual}, {hoje.ToString("dd/MM/yyyy")}");

        // Solicita o dia da semana
        Console.WriteLine("\nEscolha um dia da semana:");
        Console.WriteLine("1 - Segunda-feira");
        Console.WriteLine("2 - Terça-feira");
        Console.WriteLine("3 - Quarta-feira");
        Console.WriteLine("4 - Quinta-feira");
        Console.WriteLine("5 - Sexta-feira");
        Console.WriteLine("6 - Sábado");
        Console.WriteLine("7 - Domingo");

        Console.Write("\nDigite o número do dia (1-7): ");
        string input = Console.ReadLine();

        // Valida a entrada
        if (int.TryParse(input, out int dia))
        {
            // Verifica se o dia é válido (entre 1 e 7)
            if (dia < 1 || dia > 7)
            {
                Console.WriteLine("Dia inválido! Digite um número entre 1 e 7.");
            }
            else
            {
                string nomeDia = ObterNomeDia(dia);
                Console.WriteLine($"\n=== PROGRAMAÇÃO PARA {nomeDia.ToUpper()} ===");

                // Exibe as atividades do dia
                ExibirAtividades(dia);

                // Verifica se é dia útil ou fim de semana
                VerificarTipoDia(dia);

                // Dicas e lembretes
                ExibirDicasELembretes(dia);
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida! Digite apenas números de 1 a 7.");
        }

        // Pausa para ver o resultado no console
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static string ObterNomeDia(int dia)
    {
        return dia switch
        {
            1 => "Segunda-feira",
            2 => "Terça-feira",
            3 => "Quarta-feira",
            4 => "Quinta-feira",
            5 => "Sexta-feira",
            6 => "Sábado",
            7 => "Domingo",
            _ => "Dia inválido"
        };
    }

    static void ExibirAtividades(int dia)
    {
        Console.WriteLine("\n📅 ATIVIDADES PROGRAMADAS:");

        switch (dia)
        {
            case 1: // Segunda-feira
                Console.WriteLine("• 07:00 - Acordar cedo e exercitar-se");
                Console.WriteLine("• 08:30 - Café da manhã");
                Console.WriteLine("• 09:00 - Trabalho/Estudos");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 14:00 - Reunião semanal");
                Console.WriteLine("• 18:00 - Planejamento da semana");
                Console.WriteLine("• 20:00 - Jantar");
                Console.WriteLine("• 21:00 - Tempo livre");
                break;

            case 2: // Terça-feira
                Console.WriteLine("• 07:30 - Acordar");
                Console.WriteLine("• 08:00 - Café da manhã");
                Console.WriteLine("• 09:00 - Trabalho/Estudos");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 14:00 - Projeto importante");
                Console.WriteLine("• 17:00 - Academia/Exercícios");
                Console.WriteLine("• 19:30 - Jantar");
                Console.WriteLine("• 21:00 - Leitura");
                break;

            case 3: // Quarta-feira
                Console.WriteLine("• 07:30 - Acordar");
                Console.WriteLine("• 08:00 - Café da manhã");
                Console.WriteLine("• 09:00 - Trabalho/Estudos");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 14:00 - Tarefas administrativas");
                Console.WriteLine("• 16:00 - Meio da semana - pausa especial");
                Console.WriteLine("• 18:00 - Compras/Mercado");
                Console.WriteLine("• 20:00 - Jantar");
                Console.WriteLine("• 21:30 - Série/Filme");
                break;

            case 4: // Quinta-feira
                Console.WriteLine("• 07:30 - Acordar");
                Console.WriteLine("• 08:00 - Café da manhã");
                Console.WriteLine("• 09:00 - Trabalho/Estudos");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 14:00 - Finalizar pendências da semana");
                Console.WriteLine("• 17:00 - Academia/Exercícios");
                Console.WriteLine("• 19:30 - Jantar");
                Console.WriteLine("• 21:00 - Preparação para sexta");
                break;

            case 5: // Sexta-feira
                Console.WriteLine("• 07:30 - Acordar");
                Console.WriteLine("• 08:00 - Café da manhã");
                Console.WriteLine("• 09:00 - Trabalho/Estudos");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 15:00 - Encerramento da semana");
                Console.WriteLine("• 17:00 - Happy hour (opcional)");
                Console.WriteLine("• 19:00 - Jantar especial");
                Console.WriteLine("• 21:00 - Entretenimento/Sair");
                break;

            case 6: // Sábado
                Console.WriteLine("• 08:30 - Acordar sem pressa");
                Console.WriteLine("• 09:00 - Café da manhã reforçado");
                Console.WriteLine("• 10:00 - Limpeza da casa");
                Console.WriteLine("• 12:00 - Almoço");
                Console.WriteLine("• 14:00 - Lazer/Hobbies");
                Console.WriteLine("• 16:00 - Atividade ao ar livre");
                Console.WriteLine("• 19:00 - Jantar");
                Console.WriteLine("• 21:00 - Tempo com família/amigos");
                break;

            case 7: // Domingo
                Console.WriteLine("• 09:00 - Acordar naturalmente");
                Console.WriteLine("• 09:30 - Café da manhã especial");
                Console.WriteLine("• 11:00 - Atividade relaxante");
                Console.WriteLine("• 13:00 - Almoço em família");
                Console.WriteLine("• 15:00 - Descanso/Cochilo");
                Console.WriteLine("• 17:00 - Preparação para próxima semana");
                Console.WriteLine("• 19:00 - Jantar");
                Console.WriteLine("• 20:30 - Relaxar e dormir cedo");
                break;
        }
    }

    static void VerificarTipoDia(int dia)
    {
        Console.WriteLine("\n📋 TIPO DE DIA:");

        if (dia >= 1 && dia <= 5)
        {
            Console.WriteLine("📊 Dia útil - Foco no trabalho/estudos");
            Console.WriteLine("⏰ Rotina mais rígida");
            Console.WriteLine("💼 Produtividade em alta");
        }
        else
        {
            Console.WriteLine("🎉 Fim de semana - Tempo para relaxar");
            Console.WriteLine("😴 Pode acordar mais tarde");
            Console.WriteLine("🎮 Tempo para lazer e hobbies");
        }
    }

    static void ExibirDicasELembretes(int dia)
    {
        Console.WriteLine("\n💡 DICAS E LEMBRETES:");

        switch (dia)
        {
            case 1:
                Console.WriteLine("• Prepare-se mentalmente para a semana");
                Console.WriteLine("• Organize sua mesa de trabalho");
                Console.WriteLine("• Beba bastante água");
                break;

            case 2:
                Console.WriteLine("• Mantenha o foco nos projetos");
                Console.WriteLine("• Não esqueça do exercício físico");
                break;

            case 3:
                Console.WriteLine("• Meio da semana - mantenha o ritmo!");
                Console.WriteLine("• Faça compras se necessário");
                Console.WriteLine("• Organize documentos pendentes");
                break;

            case 4:
                Console.WriteLine("• Finalize tarefas da semana");
                Console.WriteLine("• Prepare-se para a sexta-feira");
                break;

            case 5:
                Console.WriteLine("• Encerre bem a semana");
                Console.WriteLine("• Celebre as conquistas");
                Console.WriteLine("• Planeje o fim de semana");
                break;

            case 6:
                Console.WriteLine("• Aproveite para descansar");
                Console.WriteLine("• Cuide da casa e organização");
                Console.WriteLine("• Tempo para hobbies");
                break;

            case 7:
                Console.WriteLine("• Descanso total");
                Console.WriteLine("• Prepare roupas para segunda");
                Console.WriteLine("• Durma cedo para começar bem a semana");
                break;
        }
    }
}