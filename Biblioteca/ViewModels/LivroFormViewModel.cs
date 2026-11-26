using System.Globalization;
using Biblioteca.Data;
using Biblioteca.Helpers;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class LivroFormViewModel : ViewModelBase
{
    readonly Dao<Livro> _dao = new();
    readonly Livro _livro;

    public List<Autor> Autores { get; }               // opções do Picker
    public bool Editando => _livro.Id != 0;
    public string TituloTela => Editando ? "Editar livro" : "Novo livro";

    string _titulo = "", _paginas = "", _preco = "", _genero = "Ficção";
    bool _lido;
    Autor? _autorSelecionado;
    public string Titulo { get => _titulo; set => Set(ref _titulo, value); }
    public string Paginas { get => _paginas; set => Set(ref _paginas, value); }
    public string Preco { get => _preco; set => Set(ref _preco, value); }
    public string Genero { get => _genero; set => Set(ref _genero, value); }   // RadioButton
    public bool Lido { get => _lido; set => Set(ref _lido, value); }           // CheckBox
    public Autor? AutorSelecionado { get => _autorSelecionado; set => Set(ref _autorSelecionado, value); }

    public Command SalvarCommand { get; }
    public Command ExcluirCommand { get; }

    public LivroFormViewModel(Livro? livro)
    {
        _livro = livro ?? new Livro();
        Autores = new Dao<Autor>().Listar();

        _titulo = _livro.Titulo;
        _genero = _livro.Genero;
        _lido = _livro.Lido;
        if (Editando)
        {
            _paginas = _livro.Paginas.ToString();
            _preco = _livro.Preco.ToString("F2", CultureInfo.InvariantCulture);
        }
        _autorSelecionado = Autores.FirstOrDefault(a => a.Id == _livro.AutorId);

        SalvarCommand = new Command(Salvar);
        ExcluirCommand = new Command(Excluir);
    }

    void Salvar()
    {
        if (string.IsNullOrWhiteSpace(Titulo)) { Mensagem.Erro("Informe o título."); return; }
        if (AutorSelecionado == null) { Mensagem.Erro("Selecione um autor (cadastre um autor antes, se necessário)."); return; }
        if (!int.TryParse(Paginas, out int paginas) || paginas <= 0) { Mensagem.Erro("Páginas deve ser um número maior que zero."); return; }
        if (!double.TryParse((Preco ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double preco) || preco < 0)
        { Mensagem.Erro("Preço inválido. Exemplo: 49.90"); return; }

        _livro.Titulo = Titulo.Trim();
        _livro.AutorId = AutorSelecionado.Id;
        _livro.Paginas = paginas;
        _livro.Preco = preco;
        _livro.Genero = Genero;
        _livro.Lido = Lido;
        _dao.Salvar(_livro);

        Mensagem.Mostrar("Livro salvo!");
        Fechar();
    }

    async void Excluir()
    {
        if (new Dao<Emprestimo>().Listar().Any(e => e.LivroId == _livro.Id))
        { await Mensagem.Erro("Este livro possui empréstimos e não pode ser excluído."); return; }

        if (!await Mensagem.Confirmar($"Deseja excluir {_livro.Titulo}?")) return;

        _dao.Excluir(_livro);
        Mensagem.Mostrar("Livro excluído!");
        Fechar();
    }
}
