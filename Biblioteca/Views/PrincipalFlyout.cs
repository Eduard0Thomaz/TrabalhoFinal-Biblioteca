namespace Biblioteca.Views;

// FLYOUT PAGE: menu lateral (Flyout) + área de conteúdo (Detail)
public class PrincipalFlyout : FlyoutPage
{
    public PrincipalFlyout()
    {
        Flyout = new MenuPage(Abrir);
        Detail = new NavigationPage(new HomePage());   // NAVIGATION PAGE: permite empilhar telas
    }

    // Chamado pelo menu: troca a tela do centro e fecha o menu
    void Abrir(Page pagina)
    {
        Detail = new NavigationPage(pagina);
        IsPresented = false;
    }
}
