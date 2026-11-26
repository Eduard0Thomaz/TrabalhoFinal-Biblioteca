using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class AutorFormPage : ContentPage
{
    public AutorFormPage(Autor? autor)
    {
        InitializeComponent();
        var vm = new AutorFormViewModel(autor);
        vm.Concluido += async () => await Navigation.PopAsync();   // quando salvar/excluir, volta
        BindingContext = vm;
    }
}
