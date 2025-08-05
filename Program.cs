using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class Aluno
{
    public string Nome { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static string caminhoArquivo = "alunos.json";
    static List<Aluno> alunos = new();

    static void Main()
    {
        CarregarDados();

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Cadastrar aluno");
            Console.WriteLine("2. Mostrar aprovados (nota >= 7)");
            Console.WriteLine("3. Mostrar média da turma");
            Console.WriteLine("4. Mostrar aluno com maior nota");
            Console.WriteLine("5. Salvar e sair");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarAluno(); break;
                case "2": MostrarAprovados(); break;
                case "3": MostrarMedia(); break;
                case "4": MostrarMaiorNota(); break;
                case "5":
                    SalvarDados();
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void CadastrarAluno()
    {
        Console.Write("Nome do aluno: ");
        string nome = Console.ReadLine();

        double nota;
        while (true)
        {
            Console.Write("Nota do aluno (0 a 10): ");
            if (double.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 10)
                break;

            Console.WriteLine("Nota inválida. Digite um valor entre 0 e 10.");
        }

        alunos.Add(new Aluno { Nome = nome, Nota = nota });
        Console.WriteLine("Aluno cadastrado com sucesso.");
    }

    static void MostrarAprovados()
    {
        var aprovados = alunos.Where(a => a.Nota >= 7).ToList();

        if (aprovados.Count == 0)
        {
            Console.WriteLine("Nenhum aluno aprovado.");
            return;
        }

        Console.WriteLine("\nAlunos aprovados:");
        foreach (var aluno in aprovados)
            Console.WriteLine($"{aluno.Nome} - Nota: {aluno.Nota}");
    }

    static void MostrarMedia()
    {
        if (alunos.Count == 0)
        {
            Console.WriteLine("Nenhum aluno cadastrado.");
            return;
        }

        double media = alunos.Average(a => a.Nota);
        Console.WriteLine($"Média da turma: {media:F2}");
    }

    static void MostrarMaiorNota()
    {
        if (alunos.Count == 0)
        {
            Console.WriteLine("Nenhum aluno cadastrado.");
            return;
        }

        double maiorNota = alunos.Max(a => a.Nota);
        var melhores = alunos.Where(a => a.Nota == maiorNota);

        Console.WriteLine("Aluno(s) com a maior nota:");
        foreach (var aluno in melhores)
            Console.WriteLine($"{aluno.Nome} - Nota: {aluno.Nota}");
    }

    static void SalvarDados()
    {
        var json = JsonSerializer.Serialize(alunos, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(caminhoArquivo, json);
        Console.WriteLine("Dados salvos com sucesso.");
    }

    static void CarregarDados()
    {
        if (File.Exists(caminhoArquivo))
        {
            string json = File.ReadAllText(caminhoArquivo);
            alunos = JsonSerializer.Deserialize<List<Aluno>>(json) ?? new List<Aluno>();
            Console.WriteLine("Dados carregados com sucesso.");
        }
    }
}
