using Biblioteca.Helpers;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class HomePage : ContentPage
{
    readonly HomeViewModel _vm = new();

    public HomePage()
    {
        InitializeComponent();
        BindingContext = _vm;                 // liga a tela (View) à ViewModel
        Navegacao.AdicionarBotaoMenu(this);
    }

    // Toda vez que a tela aparece, atualiza os números
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Carregar();
    }

    // PushAsync = navegação empilhada (aparece a seta de voltar)
    async void OnAutores(object? s, EventArgs e) => await Navigation.PushAsync(new AutoresPage());
    async void OnLivros(object? s, EventArgs e) => await Navigation.PushAsync(new LivrosPage());
    async void OnEmprestimos(object? s, EventArgs e) => await Navigation.PushAsync(new EmprestimosTabbedPage());
}
