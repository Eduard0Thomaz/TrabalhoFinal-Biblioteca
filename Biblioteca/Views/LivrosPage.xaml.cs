using Biblioteca.Helpers;
using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class LivrosPage : ContentPage
{
    readonly LivrosViewModel _vm = new();

    public LivrosPage()
    {
        InitializeComponent();
        BindingContext = _vm;
        Navegacao.AdicionarBotaoMenu(this);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Carregar();
    }

    void OnNovo(object? s, EventArgs e) => AbrirFormulario(null);

    void OnSelecionou(object? s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Livro livro) return;
        lista.SelectedItem = null;
        AbrirFormulario(livro);
    }

    // MODAL: o formulário abre por cima de tudo (PushModalAsync)
    async void AbrirFormulario(Livro? livro)
    {
        var form = new LivroFormPage(livro);
        form.Disappearing += (s, e) => _vm.Carregar();   // quando o modal fecha, recarrega a lista
        await Navigation.PushModalAsync(form);
    }
}
