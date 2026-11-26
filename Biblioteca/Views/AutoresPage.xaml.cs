using Biblioteca.Helpers;
using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class AutoresPage : ContentPage
{
    readonly AutoresViewModel _vm = new();

    public AutoresPage()
    {
        InitializeComponent();
        BindingContext = _vm;
        Navegacao.AdicionarBotaoMenu(this);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Carregar();       // recarrega ao voltar do formulário
    }

    async void OnNovo(object? s, EventArgs e) => await Navigation.PushAsync(new AutorFormPage(null));

    async void OnSelecionou(object? s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Autor autor) return;
        lista.SelectedItem = null;
        await Navigation.PushAsync(new AutorFormPage(autor));   // tela de edição
    }
}
