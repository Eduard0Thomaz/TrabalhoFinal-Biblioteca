using SQLite;

namespace Biblioteca.Models;

// Tabela Livro: texto, número inteiro (Paginas), número real (Preco) e booleano (Lido)
public class Livro : IEntidade
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public int AutorId { get; set; }          // ligação com a tabela Autor
    public int Paginas { get; set; }
    public double Preco { get; set; }
    public string Genero { get; set; } = "Ficção";
    public bool Lido { get; set; }

    // [Ignore] = campos só para exibir na tela, não viram coluna no banco
    [Ignore] public string NomeAutor { get; set; } = "";
    [Ignore] public string Resumo => $"{Genero} • {Paginas} págs • R$ {Preco:F2} • {(Lido ? "Lido" : "Não lido")}";
}
