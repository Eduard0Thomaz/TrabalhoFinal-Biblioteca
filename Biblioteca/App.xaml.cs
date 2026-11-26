using Biblioteca.Views;

namespace Biblioteca;

public partial class App : Application
{
    public App() { InitializeComponent(); }

    // A primeira tela do app é o menu lateral (FlyoutPage)
    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new PrincipalFlyout());
}
