using SQLite;

namespace Biblioteca.Models;

// Tabela Emprestimo: texto, data e booleano (Devolvido)
public class Emprestimo : IEntidade
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int LivroId { get; set; }          // ligação com a tabela Livro
    public string Pessoa { get; set; } = "";
    public DateTime DataEmprestimo { get; set; } = DateTime.Today;
    public bool Devolvido { get; set; }

    [Ignore] public string TituloLivro { get; set; } = "";
    [Ignore] public string Resumo => $"Emprestado a {Pessoa} em {DataEmprestimo:dd/MM/yyyy}";
}
