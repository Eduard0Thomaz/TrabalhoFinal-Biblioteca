using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class LivroFormPage : ContentPage
{
    public LivroFormPage(Livro? livro)
    {
        InitializeComponent();
        var vm = new LivroFormViewModel(livro);
        vm.Concluido += async () => await Navigation.PopModalAsync();   // fecha o modal
        BindingContext = vm;
    }

    async void OnCancelar(object? s, EventArgs e) => await Navigation.PopModalAsync();
}
