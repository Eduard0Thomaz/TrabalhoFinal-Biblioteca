using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Biblioteca.ViewModels;

// Base de todas as ViewModels.
// INotifyPropertyChanged avisa a tela quando uma propriedade muda (é o que faz o Binding funcionar).
public class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // Guarda o valor novo e avisa a tela
    protected void Set<T>(ref T campo, T valor, [CallerMemberName] string? nome = null)
    {
        campo = valor;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
    }

    // A ViewModel avisa "terminei" e a tela decide fechar (voltar)
    public event Action? Concluido;
    protected void Fechar() => Concluido?.Invoke();
}
