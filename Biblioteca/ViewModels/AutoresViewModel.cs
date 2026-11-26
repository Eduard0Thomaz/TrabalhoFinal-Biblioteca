using System.Collections.ObjectModel;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

// Lista de autores com pesquisa em tempo real
public class AutoresViewModel : ViewModelBase
{
    readonly Dao<Autor> _dao = new();
    List<Autor> _todos = new();                       // todos os registros do banco
    public ObservableCollection<Autor> Lista { get; } = new();   // o que aparece na tela

    string _busca = "";
    public string Busca
    {
        get => _busca;
        set { Set(ref _busca, value); Filtrar(); }   // a cada letra digitada, filtra
    }

    public void Carregar()
    {
        _todos = _dao.Listar();
        Filtrar();
    }

    void Filtrar()
    {
        var texto = (Busca ?? "").Trim();
        Lista.Clear();
        foreach (var a in _todos.Where(a => a.Nome.Contains(texto, StringComparison.OrdinalIgnoreCase)
                                         || a.Pais.Contains(texto, StringComparison.OrdinalIgnoreCase)))
            Lista.Add(a);
    }
}
