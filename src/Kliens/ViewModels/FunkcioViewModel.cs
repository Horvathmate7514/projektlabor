using Leltarkezelo.Client.Views.Kezeles;

namespace Leltarkezelo.Client.ViewModels;

/// <summary>A főablak MVVM navigációjába illesztett, bejelentkezésenként létrejövő kezelőoldal.</summary>
public sealed class FunkcioViewModel(string cim, Func<ApiOldal> letrehozas) : OldalViewModel
{
    private ApiOldal? _nezet;
    public override string Cim => cim;
    public ApiOldal Nezet => _nezet ??= letrehozas();
}
