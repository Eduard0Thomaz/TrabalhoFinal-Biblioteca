using SQLite;
using Biblioteca.Models;

namespace Biblioteca.Data;

// Cria o arquivo do banco e as 3 tabelas (executa uma única vez, na primeira vez que for usado)
public static class Banco
{
    public static SQLiteConnection Conexao { get; }

    static Banco()
    {
        var caminho = Path.Combine(FileSystem.AppDataDirectory, "biblioteca.db3");
        Conexao = new SQLiteConnection(caminho);
        Conexao.CreateTable<Autor>();
        Conexao.CreateTable<Livro>();
        Conexao.CreateTable<Emprestimo>();
    }
}
