using System;
using Microsoft.Data.Sqlite;

public class Aluno
{
    public string Nome { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static string connectionString = "Data Source=alunos.db";

    static void Main()
    {
        InicializarBanco();

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Cadastrar aluno");
            Console.WriteLine("2. Mostrar aprovados (nota >= 7)");
            Console.WriteLine("3. Mostrar média da turma");
            Console.WriteLine("4. Mostrar aluno com maior nota");
            Console.WriteLine("5. Sair");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarAluno(); break;
                case "2": MostrarAprovados(); break;
                case "3": MostrarMedia(); break;
                case "4": MostrarMaiorNota(); break;
                case "5": return;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    static void InicializarBanco()
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Alunos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Nota REAL NOT NULL
            );";
        cmd.ExecuteNonQuery();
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

        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Alunos (Nome, Nota) VALUES ($nome, $nota)";
        cmd.Parameters.AddWithValue("$nome", nome);
        cmd.Parameters.AddWithValue("$nota", nota);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Aluno cadastrado com sucesso.");
    }

    static void MostrarAprovados()
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Nome, Nota FROM Alunos WHERE Nota >= 7";

        using var reader = cmd.ExecuteReader();

        Console.WriteLine("\nAlunos aprovados:");
        if (!reader.HasRows)
        {
            Console.WriteLine("Nenhum aluno aprovado.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)} - Nota: {reader.GetDouble(1)}");
        }
    }

    static void MostrarMedia()
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT AVG(Nota) FROM Alunos";

        object result = cmd.ExecuteScalar();
        if (result != DBNull.Value)
            Console.WriteLine($"Média da turma: {Convert.ToDouble(result):F2}");
        else
            Console.WriteLine("Nenhum aluno cadastrado.");
    }

    static void MostrarMaiorNota()
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Nome, Nota 
            FROM Alunos 
            WHERE Nota = (SELECT MAX(Nota) FROM Alunos)";

        using var reader = cmd.ExecuteReader();

        Console.WriteLine("Aluno(s) com maior nota:");
        if (!reader.HasRows)
        {
            Console.WriteLine("Nenhum aluno cadastrado.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)} - Nota: {reader.GetDouble(1)}");
        }
    }
}
