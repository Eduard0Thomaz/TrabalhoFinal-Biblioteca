using System.Collections.ObjectModel;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

// Uma instância mostra os empréstimos "em aberto" e outra os "devolvidos" (as duas abas)
public class EmprestimosViewModel : ViewModelBase
{
    readonly Dao<Emprestimo> _dao = new();
    readonly bool _devolvidos;
    List<Emprestimo> _todos = new();
    public ObservableCollection<Emprestimo> Lista { get; } = new();

    string _busca = "";
    public string Busca
    {
        get => _busca;
        set { Set(ref _busca, value); Filtrar(); }
    }

    public EmprestimosViewModel(bool devolvidos) { _devolvidos = devolvidos; }

    public void Carregar()
    {
        var livros = new Dao<Livro>().Listar();
        _todos = _dao.Listar().Where(e => e.Devolvido == _devolvidos).ToList();
        foreach (var e in _todos)
            e.TituloLivro = livros.FirstOrDefault(l => l.Id == e.LivroId)?.Titulo ?? "";
        Filtrar();
    }

    void Filtrar()
    {
        var texto = (Busca ?? "").Trim();
        Lista.Clear();
        foreach (var e in _todos.Where(e => e.Pessoa.Contains(texto, StringComparison.OrdinalIgnoreCase)
                                         || e.TituloLivro.Contains(texto, StringComparison.OrdinalIgnoreCase)))
            Lista.Add(e);
    }
}
