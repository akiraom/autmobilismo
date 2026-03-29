
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
List<string> montadorasC = new List<string>();
List<string> montadorasM = new List<string>();
var equipes = new Dictionary<string, (string montadoraM, string montadoraC, List<string> PilotosEquipe)>();
var pilotos = new Dictionary<string, (string regiao, int idade, bool livre)>();
List<string> estadosBrasileiros = new List<string> { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" };

void ExibirTitulo()
{
    Console.WriteLine(@"
███████╗░█████╗░██████╗░███╗░░░███╗██╗░░░██╗██╗░░░░░░█████╗░  ██████╗░░█████╗░░█████╗░░█████╗░
██╔════╝██╔══██╗██╔══██╗████╗░████║██║░░░██║██║░░░░░██╔══██╗  ╚════██╗██╔══██╗██╔══██╗██╔══██╗
█████╗░░██║░░██║██████╔╝██╔████╔██║██║░░░██║██║░░░░░███████║  ░░███╔═╝██║░░██║██║░░██║██║░░██║
██╔══╝░░██║░░██║██╔══██╗██║╚██╔╝██║██║░░░██║██║░░░░░██╔══██║  ██╔══╝░░██║░░██║██║░░██║██║░░██║
██║░░░░░╚█████╔╝██║░░██║██║░╚═╝░██║╚██████╔╝███████╗██║░░██║  ███████╗╚█████╔╝╚█████╔╝╚█████╔╝
╚═╝░░░░░░╚════╝░╚═╝░░╚═╝╚═╝░░░░░╚═╝░╚═════╝░╚══════╝╚═╝░░╚═╝  ╚══════╝░╚════╝░░╚════╝░░╚════╝░

██████╗░██████╗░
██╔══██╗██╔══██╗
██████╦╝██████╔╝
██╔══██╗██╔══██╗
██████╦╝██║░░██║
╚═════╝░╚═╝░░╚═╝");
    Console.WriteLine("\n");
    Console.WriteLine("Boas vindas à Fórmula 2000 Brasil \n");
}
void Opcoes()
{
    ExibirTitulo();
    Console.WriteLine("1. Montadoras\n2. Equipes\n3. Pilotos\n0. Sair");

    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1:
            Montadoras();
            break;
        case 2:
            Equipes();
            break;
        case 3:
            Pilotos();
            break;
        case 0:
            Console.WriteLine("Programa finalizado");
            break;
        default:
            Console.WriteLine("Opção inválida, digite apenas as opções acima");
            Opcoes();
            break;
    }
}
void Montadoras()
{
    Console.Clear();
    Console.WriteLine("Montadores\n");
    Console.WriteLine("1. Chassis\n2. Motores\n3. Voltar");
    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1: MontadoraChassi(); break;
        case 2: MontadoraMotores(); break;
        case 3: Opcoes(); break;
        default: Console.WriteLine("Opção inválida"); Montadoras(); break;
    }
}
void MontadoraChassi()
{
    Console.Clear();
    Console.WriteLine("Montadora de Chassis\n");
    Console.WriteLine("1. Cadastrar\n2. Listar\n3. Voltar");
    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1: CadastrarMC(); break;
        case 2: ListarMC(); break;
        case 3: Montadoras(); break;
        default: Console.WriteLine("Opção inválida"); MontadoraChassi(); break;
    }
}
void CadastrarMC()
{
    Console.Clear();
    Console.Write("Digite o nome da montadora: ");
    string montadoraChassi = Console.ReadLine()!;
    montadorasC.Add(montadoraChassi);
    Console.WriteLine($"A montadora {montadoraChassi} foi registrada com sucesso");
    MontadoraChassi();
}
void ListarMC()
{
    Console.Clear();
    if (montadorasC.Count > 0)
    {
        Console.WriteLine("Listando todas montadoras de chassis\n");
        for (int i = 0; i < montadorasC.Count; i++)
        {
            Console.WriteLine($"Nome da Montadora: {montadorasC[i]} ");
        }
    }
    else
    {
        Console.WriteLine("Ainda não há montadoras de Chassi\n");
    }
    Console.Write("Digite qualque tecla para voltar");
    Console.ReadKey();
    MontadoraChassi();
}
void MontadoraMotores()
{
    Console.Clear();
    Console.WriteLine("Montadora de Motores\n");
    Console.WriteLine("1. Cadastrar\n2. Listar\n3. Voltar");
    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1: CadastrarMM(); break;
        case 2: ListarMM(); break;
        case 3: Montadoras(); break;
        default: Console.WriteLine("Opção inválida"); MontadoraChassi(); break;
    }
}
void CadastrarMM()
{
    Console.Clear();
    Console.Write("Digite o nome da montadora: ");
    string montadoraMotor = Console.ReadLine()!;
    montadorasM.Add(montadoraMotor);
    Console.WriteLine($"A montadora {montadoraMotor} foi registrada com sucesso");
    MontadoraMotores();
}
void ListarMM()
{
    Console.Clear();
    if (montadorasM.Count > 0)
    {
        Console.WriteLine("Listando todas as montadoras de motores\n");
        for (int i = 0; i < montadorasM.Count; i++)
        {
            Console.WriteLine($"Nome da Montadora: {montadorasM[i]} ");
        }
    }
    else
    {
        Console.WriteLine("Ainda não há montadoras de Motores");
    }
    Console.Write("Digite qualque tecla para voltar");
    Console.ReadLine();
    MontadoraChassi();
}
void Equipes()
{
    Console.Clear();
    Console.WriteLine("Equipes");
    Console.WriteLine("1. Cadastrar\n2. Listar\n3. Voltar");
    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1: CadastrarEquipe(); break;
        case 2: ListarEquipes(); break;
        case 3: Opcoes(); break;
        default: Console.WriteLine("Opção inválida"); Equipes(); break;
    }
}
void CadastrarEquipe()
{
    Console.Clear();
    Console.WriteLine("Cadastro de Equipes");
    Console.Write("Digite o nome da sua equipe: ");
    string equipe = Console.ReadLine()!;
    string MCEscolhida = "", MMEscolhida = "", piloto1 = "", piloto2 = "";
    if (montadorasC.Count > 0)
    {
        Console.WriteLine("Escolha a sua montadora de chassis: ");
        for (int i = 0; i < montadorasC.Count; i++)
        {
            Console.WriteLine($"{i}: {montadorasC[i]}");
        }
        Console.Write("Digite o número da montadora que deseja utilizar: ");
        int n = int.Parse(Console.ReadLine()!);
        MCEscolhida = montadorasC[n];
        Console.WriteLine($"A opção {MCEscolhida} foi definida com sucesso");
        if (montadorasM.Count > 0)
        {
            Console.WriteLine("Escolha sua montadora de motores");
            for (int i = 0; i < montadorasM.Count; i++)
            {
                Console.WriteLine($"{i}: {montadorasM[i]}");
            }
            Console.Write("Digite o número da montadora que deseja utilizar: ");
            n = int.Parse(Console.ReadLine()!);
            MMEscolhida = montadorasM[n];
            if (pilotos.Count > 1)
            {
                Console.WriteLine("Escolha seus pilotos");
                Console.WriteLine("Lista de Pilotos");
                foreach (var piloto in pilotos)
                {
                    Console.WriteLine($"Nome: {piloto.Key} | Idade: {piloto.Value.idade} | Estado: {piloto.Value.regiao} | Disponível: {(piloto.Value.livre ? "Não" : "Sim")}");
                }
                bool confirmarPiloto = false;
                while (confirmarPiloto == false)
                {
                    Console.Write("Digite o nome do primeiro piloto da sua equipe: ");
                    piloto1 = Console.ReadLine()!.ToUpper();
                    if (pilotos.ContainsKey(piloto1) && pilotos[piloto1].livre == false)
                    {
                        confirmarPiloto = true;
                    }
                    else
                    {
                        Console.WriteLine("Nome de piloto não encontrado ou não disponível, tente novamente");
                    }
                }
                confirmarPiloto = false;
                while (confirmarPiloto == false)
                {
                    Console.Write("Digite o nome do segundo piloto da sua equipe: ");
                    piloto2 = Console.ReadLine()!.ToUpper();
                    if (pilotos.ContainsKey(piloto2) && pilotos[piloto2].livre == false)
                    {
                        confirmarPiloto = true;
                    }
                    else
                    {
                        Console.WriteLine("Nome de piloto não encontrado ou não disponível, tente novamente");
                    }
                }

            }
            else
            {
                Console.WriteLine("Ainda não há pilotos o suficiente para o campeonato começar, por favor volte mais tarde");
                Opcoes();
            }
        }
        else
        {
            Console.WriteLine("Ainda não há fornecedores de motores por favor volte mais tarde");
            Opcoes();
        }
    }
    else
    {
        Console.WriteLine("Ainda não há fornecedores de chassis por favor volte mais tarde");
        Opcoes();
    }
    equipes.Add(equipe, (MMEscolhida, MCEscolhida, new List<string> { piloto1, piloto2 }));
    var ativarP1 = pilotos[piloto1];
    var ativarP2 = pilotos[piloto2];
    ativarP1.livre = true;
    ativarP2.livre = true;
    pilotos[piloto1] = ativarP1;
    pilotos[piloto2] = ativarP2;

    Console.WriteLine($"A equipe {equipe} foi registrada com sucesso");
    Console.WriteLine("Aperte qualquer tecla para voltar");
    Console.ReadKey();
    Opcoes();
}
void ListarEquipes()
{
    foreach (var equipe in equipes)
    {
        Console.WriteLine($"Nome: {equipe.Key} | Montadora Motores: {equipe.Value.montadoraM} | Montadora de Chassis {equipe.Value.montadoraC} | Pilotos: {equipe.Value.PilotosEquipe[0]} e {equipe.Value.PilotosEquipe[1]}");
    }
}
void Pilotos()
{
    Console.Clear();
    Console.WriteLine("Pilotos");
    Console.WriteLine("1. Cadastrar\n2. Listar\n3. Voltar");
    Console.Write("\nDigite algum dos números indicados para prosseguir: ");
    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1: CadastrarPilotos(); break;
        case 2: ListarPilotos(); break;
        case 3: Opcoes(); break;
        default: Console.WriteLine("Opção inválida"); Pilotos(); break;
    }

}
void CadastrarPilotos()
{
    Console.Clear();
    Console.WriteLine("Pilotos");
    Console.Write("Digite seu nome: ");
    string nome = Console.ReadLine()!.ToUpper();
    bool confirmarEstado = false;
    string origem = "";
    while (confirmarEstado == false)
    {
        Console.Write("Digite o estado em que nasceu (apenas a sigla do estado ex: SP ou RJ): ");
        origem = Console.ReadLine()!.ToUpper();
        if (estadosBrasileiros.Contains(origem))
        {
            confirmarEstado = true;
        }
        else
        {
            Console.WriteLine("O estado que você digitou não existe ou foi digitado incorretamente");
        }
    }

    Console.Write("Digite sua idade: ");
    int idade = int.Parse(Console.ReadLine()!);
    if (idade > 8 && idade < 60)
    {
        confirmarEstado |= true;
    }
    else
    {
        Console.WriteLine("Você tem uma idade muito nova ou muito avançada para participar da competição");
        Opcoes();
    }
    pilotos.Add(nome, (origem, idade, false));
    Console.WriteLine($"O(A) piloto foi registrado(a) com sucesso!");
    Opcoes();
}
void ListarPilotos()
{
    Console.Clear();
    Console.WriteLine("Lista de Pilotos");
    foreach (var piloto in pilotos)
    {
        Console.WriteLine($"Nome: {piloto.Key} | Idade: {piloto.Value.idade} | Estado: {piloto.Value.regiao} | Disponível: {(piloto.Value.livre ? "Não" : "Sim")}");
    }
    Console.Write("Aperte qualquer tecla para volar ao menu");
    Console.ReadLine();
    Pilotos();
}
Opcoes();