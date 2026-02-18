// Projeto simples de cadastro de alunos
// tem que ter metodos de cadastro, consulta, exclusão e atualização de dados

using System;
using System.Collections.Generic;
using System.Diagnostics;

class Aluno
{
    public string Nome {get; set;}
    public int Idade {get; set;}
    public string Curso {get;set;}

    public Aluno(string Nome, int Idade, string Curso)
    {
        this.Nome = Nome;
        this.Idade = Idade;
        this.Curso = Curso;
    }

    public override string ToString()
    {
        return $"Nome: {Nome}, Idade: {Idade}, Curso: {Curso}";
    }

    public void AtualizarDados(string Nome, int Idade, string Curso)
    {
        this.Nome = Nome;
        this.Idade = Idade;
        this.Curso = Curso;
    }

    public void ExcluirDados()
    {
        this.Nome = null;
        this.Idade = 0;
        this.Curso = null;
    }
    public static void Main(string[] args)
{
    List<Aluno> alunos = new List<Aluno>();
    string[] nomes = { "João", "Giovanna", "Leo" };
    string[] cursos = { "Engenharia", "Medicina", "Tecnologia" };

    for (int i = 0; i < nomes.Length; i++)
    {
        Console.WriteLine($"Digite a idade do aluno {nomes[i]}: ");
        if (int.TryParse(Console.ReadLine(), out int idade))
        {
            alunos.Add(new Aluno(nomes[i], idade, cursos[i]));
        }
        else
        {
            Console.WriteLine("Idade inválida. Usando 0.");
            alunos.Add(new Aluno(nomes[i], 0, cursos[i]));
        }
    }

    // Consulta dos alunos
    Console.WriteLine("\nAlunos Cadastrados:");
    foreach (Aluno aluno in alunos)
    {
        Console.WriteLine(aluno);
    }

    // Atualizar dados do primeiro aluno
    Console.WriteLine("\nDigite a nova idade para João Silva:");
    int idadenv = int.Parse(Console.ReadLine());
    alunos[0].AtualizarDados("João Silva", idadenv, "Engenharia de Software");

    Console.WriteLine("\nDados Atualizados:");
    foreach (Aluno aluno in alunos)
    {
        Console.WriteLine(aluno);
    }

    // Excluir dados do segundo aluno
    alunos[1].ExcluirDados();
    Console.WriteLine("\nDados do aluno excluído:");
    foreach (Aluno aluno in alunos)
    {
        Console.WriteLine(aluno);
    }

    Console.WriteLine("\nFim do programa.");
    }
}