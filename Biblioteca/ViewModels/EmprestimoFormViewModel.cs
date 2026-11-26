using Biblioteca.Data;
using Biblioteca.Helpers;
using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class EmprestimoFormViewModel : ViewModelBase
{
    readonly Dao<Emprestimo> _dao = new();
    readonly Emprestimo _emprestimo;

    public List<Livro> Livros { get; }
    public bool Editando => _emprestimo.Id != 0;
    public string TituloTela => Editando ? "Editar empréstimo" : "Novo empréstimo";

    string _pessoa = "";
    DateTime _data;
    bool _devolvido;
    Livro? _livroSelecionado;
    public string Pessoa { get => _pessoa; set => Set(ref _pessoa, value); }
    public DateTime Data { get => _data; set => Set(ref _data, value); }
    public bool Devolvido { get => _devolvido; set => Set(ref _devolvido, value); }
    public Livro? LivroSelecionado { get => _livroSelecionado; set => Set(ref _livroSelecionado, value); }

    public Command SalvarCommand { get; }
    public Command ExcluirCommand { get; }

    public EmprestimoFormViewModel(Emprestimo? emprestimo)
    {
        _emprestimo = emprestimo ?? new Emprestimo();
        Livros = new Dao<Livro>().Listar();

        _pessoa = _emprestimo.Pessoa;
        _data = _emprestimo.DataEmprestimo;
        _devolvido = _emprestimo.Devolvido;
        _livroSelecionado = Livros.FirstOrDefault(l => l.Id == _emprestimo.LivroId);

        SalvarCommand = new Command(Salvar);
        ExcluirCommand = new Command(Excluir);
    }

    void Salvar()
    {
        if (LivroSelecionado == null) { Mensagem.Erro("Selecione um livro (cadastre um livro antes, se necessário)."); return; }
        if (string.IsNullOrWhiteSpace(Pessoa)) { Mensagem.Erro("Informe o nome da pessoa."); return; }
        if (Data.Date > DateTime.Today) { Mensagem.Erro("A data não pode ser futura."); return; }

        // Regra: um livro não pode ser emprestado duas vezes ao mesmo tempo
        bool jaEmprestado = _dao.Listar().Any(e => e.LivroId == LivroSelecionado.Id && !e.Devolvido && e.Id != _emprestimo.Id);
        if (!Devolvido && jaEmprestado) { Mensagem.Erro("Este livro já está emprestado."); return; }

        _emprestimo.LivroId = LivroSelecionado.Id;
        _emprestimo.Pessoa = Pessoa.Trim();
        _emprestimo.DataEmprestimo = Data.Date;
        _emprestimo.Devolvido = Devolvido;
        _dao.Salvar(_emprestimo);

        Mensagem.Mostrar("Empréstimo salvo!");
        Fechar();
    }

    async void Excluir()
    {
        if (!await Mensagem.Confirmar("Deseja excluir este empréstimo?")) return;

        _dao.Excluir(_emprestimo);
        Mensagem.Mostrar("Empréstimo excluído!");
        Fechar();
    }
}
