using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class HomeViewModel : ViewModelBase
{
    int _autores, _livros, _abertos;
    public int TotalAutores { get => _autores; set => Set(ref _autores, value); }
    public int TotalLivros { get => _livros; set => Set(ref _livros, value); }
    public int EmprestimosAbertos { get => _abertos; set => Set(ref _abertos, value); }

    public void Carregar()
    {
        TotalAutores = new Dao<Autor>().Listar().Count;
        TotalLivros = new Dao<Livro>().Listar().Count;
        EmprestimosAbertos = new Dao<Emprestimo>().Listar().Count(e => !e.Devolvido);
    }
}
