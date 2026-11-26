namespace Biblioteca.Helpers;

public static class Navegacao
{
    // Coloca um botão "Menu" na barra superior que abre o menu lateral (Flyout)
    public static void AdicionarBotaoMenu(Page pagina)
    {
        pagina.ToolbarItems.Add(new ToolbarItem("Menu", null, () =>
        {
            if (Application.Current!.Windows[0].Page is FlyoutPage flyout)
                flyout.IsPresented = true;
        }));
    }
}
