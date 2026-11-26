using System.Collections.ObjectModel;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class LivrosViewModel : ViewModelBase
{
    readonly Dao<Livro> _dao = new();
    List<Livro> _todos = new();
    public ObservableCollection<Livro> Lista { get; } = new();

    string _busca = "";
    public string Busca
    {
        get => _busca;
        set { Set(ref _busca, value); Filtrar(); }
    }

    public void Carregar()
    {
        var autores = new Dao<Autor>().Listar();
        _todos = _dao.Listar();
        // descobre o nome do autor de cada livro
        foreach (var l in _todos)
            l.NomeAutor = autores.FirstOrDefault(a => a.Id == l.AutorId)?.Nome ?? "";
        Filtrar();
    }

    void Filtrar()
    {
        var texto = (Busca ?? "").Trim();
        Lista.Clear();
        foreach (var l in _todos.Where(l => l.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase)
                                         || l.NomeAutor.Contains(texto, StringComparison.OrdinalIgnoreCase)))
            Lista.Add(l);
    }
}
