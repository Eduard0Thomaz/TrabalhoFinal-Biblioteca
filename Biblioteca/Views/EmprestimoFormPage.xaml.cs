using Biblioteca.Models;
using Biblioteca.ViewModels;

namespace Biblioteca.Views;

public partial class EmprestimoFormPage : ContentPage
{
    public EmprestimoFormPage(Emprestimo? emprestimo)
    {
        InitializeComponent();
        var vm = new EmprestimoFormViewModel(emprestimo);
        vm.Concluido += async () => await Navigation.PopAsync();
        BindingContext = vm;
    }
}
