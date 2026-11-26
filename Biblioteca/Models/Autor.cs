using SQLite;

namespace Biblioteca.Models;

// Tabela Autor: texto (Nome, Pais) e booleano (Vivo)
public class Autor : IEntidade
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Pais { get; set; } = "";
    public bool Vivo { get; set; } = true;
}
