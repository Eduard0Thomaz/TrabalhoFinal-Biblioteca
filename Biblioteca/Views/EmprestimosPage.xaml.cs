using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class EmprestimosPage : ContentPage
{
    readonly EmprestimosViewModel _vm;

    public EmprestimosPage(bool devolvidos)
    {
        InitializeComponent();
        Title = devolvidos ? "Devolvidos" : "Em aberto";   // título da aba
        _vm = new EmprestimosViewModel(devolvidos);
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Carregar();
    }

    async void OnNovo(object? s, EventArgs e) => await Navigation.PushAsync(new EmprestimoFormPage(null));

    async void OnSelecionou(object? s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Emprestimo emp) return;
        lista.SelectedItem = null;
        await Navigation.PushAsync(new EmprestimoFormPage(emp));
    }
}
