using Biblioteca.Data;
using Biblioteca.Helpers;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

// Formulário de cadastro/edição de Autor
public class AutorFormViewModel : ViewModelBase
{
    readonly Dao<Autor> _dao = new();
    readonly Autor _autor;

    public bool Editando => _autor.Id != 0;
    public string TituloTela => Editando ? "Editar autor" : "Novo autor";

    string _nome = "", _pais = "";
    bool _vivo;
    public string Nome { get => _nome; set => Set(ref _nome, value); }
    public string Pais { get => _pais; set => Set(ref _pais, value); }
    public bool Vivo { get => _vivo; set => Set(ref _vivo, value); }

    public Command SalvarCommand { get; }
    public Command ExcluirCommand { get; }

    public AutorFormViewModel(Autor? autor)
    {
        _autor = autor ?? new Autor();
        _nome = _autor.Nome;
        _pais = _autor.Pais;
        _vivo = _autor.Vivo;
        SalvarCommand = new Command(Salvar);
        ExcluirCommand = new Command(Excluir);
    }

    void Salvar()
    {
        // Validações antes de gravar
        if (string.IsNullOrWhiteSpace(Nome)) { Mensagem.Erro("Informe o nome do autor."); return; }
        if (Nome.Trim().Length < 3) { Mensagem.Erro("O nome deve ter pelo menos 3 letras."); return; }
        if (string.IsNullOrWhiteSpace(Pais)) { Mensagem.Erro("Informe o país."); return; }

        _autor.Nome = Nome.Trim();
        _autor.Pais = Pais.Trim();
        _autor.Vivo = Vivo;
        _dao.Salvar(_autor);

        Mensagem.Mostrar("Autor salvo!");
        Fechar();
    }

    async void Excluir()
    {
        // Não pode excluir autor que tem livros
        if (new Dao<Livro>().Listar().Any(l => l.AutorId == _autor.Id))
        { await Mensagem.Erro("Este autor possui livros e não pode ser excluído."); return; }

        if (!await Mensagem.Confirmar($"Deseja excluir {_autor.Nome}?")) return;

        _dao.Excluir(_autor);
        Mensagem.Mostrar("Autor excluído!");
        Fechar();
    }
}
