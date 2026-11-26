namespace Biblioteca.Views;

public partial class MenuPage : ContentPage
{
    readonly Action<Page> _abrir;

    public MenuPage(Action<Page> abrir)
    {
        InitializeComponent();
        _abrir = abrir;
    }

    void OnInicio(object? s, EventArgs e) => _abrir(new HomePage());
    void OnAutores(object? s, EventArgs e) => _abrir(new AutoresPage());
    void OnLivros(object? s, EventArgs e) => _abrir(new LivrosPage());
    void OnEmprestimos(object? s, EventArgs e) => _abrir(new EmprestimosTabbedPage());
}
