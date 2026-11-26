using Biblioteca.Helpers;

namespace Biblioteca.Views;

// TABBED PAGE: duas abas (Em aberto / Devolvidos)
public class EmprestimosTabbedPage : TabbedPage
{
    public EmprestimosTabbedPage()
    {
        Title = "Empréstimos";
        Children.Add(new EmprestimosPage(false));   // aba "Em aberto"
        Children.Add(new EmprestimosPage(true));    // aba "Devolvidos"
        Navegacao.AdicionarBotaoMenu(this);
    }
}
