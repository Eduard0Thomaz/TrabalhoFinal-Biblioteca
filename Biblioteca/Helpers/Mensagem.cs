using CommunityToolkit.Maui.Alerts;

namespace Biblioteca.Helpers;

// Mensagens para o usuário
public static class Mensagem
{
    static Page Pagina => Application.Current!.Windows[0].Page!;

    // Toast: mensagem rápida que some sozinha
    public static void Mostrar(string texto) => Toast.Make(texto).Show();

    // Alerta de erro de validação
    public static Task Erro(string texto) => Pagina.DisplayAlert("Atenção", texto, "OK");

    // Pergunta Sim/Não (usada antes de excluir)
    public static Task<bool> Confirmar(string texto) => Pagina.DisplayAlert("Confirmar", texto, "Sim", "Não");
}
