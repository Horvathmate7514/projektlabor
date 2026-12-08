using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Leltarkezelo.Client.Szolgaltatasok;
using LeltarKezelo.Kozos.Auth;
using Leltarkezelo.Client.Views.Kezeles;

namespace Leltarkezelo.Client.ViewModels;

public sealed record MenuPont(string Cim, OldalViewModel Oldal, bool Kesobb = false);

/// <summary>
/// A főablak: bejelentkezés előtt a belépő képernyőt, utána az oldalsó menüt és a kiválasztott oldalt mutatja.
/// Az oldalak bejelentkezésenként újra létrejönnek, így egy másik felhasználó nem látja az előző adatait.
/// </summary>
public sealed partial class FoAblakViewModel : ObservableObject
{
    private readonly ApiKliens _api;
    private readonly Func<LeltarozasViewModel> _leltarozas;
    private readonly Func<EszkozokViewModel> _eszkozok;
    private readonly Func<ImportViewModel> _import;
    private readonly Func<IdoszakokViewModel> _idoszakok;
    private readonly Func<LeolvasasiNaploViewModel> _naplo;
    private readonly DispatcherTimer _allapotFigyelo = new() { Interval = TimeSpan.FromSeconds(30) };

    public FoAblakViewModel(
        ApiKliens api,
        Munkamenet munkamenet,
        BejelentkezesViewModel bejelentkezes,
        Func<LeltarozasViewModel> leltarozas,
        Func<EszkozokViewModel> eszkozok,
        Func<ImportViewModel> import,
        Func<IdoszakokViewModel> idoszakok,
        Func<LeolvasasiNaploViewModel> naplo)
    {
        _api = api;
        _leltarozas = leltarozas;
        _eszkozok = eszkozok;
        _import = import;
        _idoszakok = idoszakok;
        _naplo = naplo;
        Munkamenet = munkamenet;
        Bejelentkezes = bejelentkezes;

        Bejelentkezes.Belepett += (_, valasz) => Belepes(valasz);
        var dispatcher = Dispatcher.CurrentDispatcher;
        _api.MunkamenetLejart += (_, _) => dispatcher.InvokeAsync(() =>
        {
            if (Munkamenet.Bejelentkezve)
                Kilepes("A bejelentkezés lejárt. Jelentkezz be újra.");
        });

        _allapotFigyelo.Tick += async (_, _) => await AllapotEllenorzesAsync();
        _allapotFigyelo.Start();
        _ = AllapotEllenorzesAsync();
    }

    public Munkamenet Munkamenet { get; }

    public BejelentkezesViewModel Bejelentkezes { get; }

    public ObservableCollection<MenuPont> Menu { get; } = [];

    [ObservableProperty]
    private MenuPont? _kivalasztottMenu;

    [ObservableProperty]
    private OldalViewModel? _aktualisOldal;

    /// <summary><c>null</c>: még nem ellenőriztük.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SzerverAllapotSzoveg))]
    private bool? _szerverElerheto;

    public string SzerverAllapotSzoveg => SzerverElerheto switch
    {
        true => "Online",
        false => "A szerver nem érhető el",
        null => "Kapcsolódás…",
    };

    partial void OnKivalasztottMenuChanged(MenuPont? value)
    {
        AktualisOldal = value?.Oldal;
        if (value is not null)
            _ = value.Oldal.MegjelenitesAsync();
    }

    private void Belepes(BejelentkezesValasz valasz)
    {
        Munkamenet.Belepes(valasz);

        Menu.Clear();
        Menu.Add(new MenuPont("Áttekintés / riportok", new FunkcioViewModel("Leltáreredmények és riportok", () => new EredmenyekOldal(_api, Munkamenet))));
        var leltarozas = new MenuPont("Leltározás", _leltarozas());
        Menu.Add(leltarozas);
        Menu.Add(new MenuPont("Leltáridőszakok", new FunkcioViewModel("Leltáridőszakok", () => new IdoszakokOldal(_api, Munkamenet))));
        if (Munkamenet.Leltarozhat)
            Menu.Add(new MenuPont("Leolvasási napló", new FunkcioViewModel("Leolvasási napló", () => new LeolvasasiNaploOldal(_api, Munkamenet))));
        var eszkozok = new MenuPont("Eszközök", _eszkozok());
        Menu.Add(eszkozok);
        Menu.Add(new MenuPont("Időszakok összevetése", new FunkcioViewModel("Leltáridőszakok összevetése", () => new OsszevetesOldal(_api, Munkamenet))));
        Menu.Add(new MenuPont("Import", _import()));
        if (Munkamenet.Importalhat)
        {
            Menu.Add(new MenuPont("Törzsadatok", new FunkcioViewModel("Törzsadatok kezelése", () => new TorzsadatOldal(_api, Munkamenet))));
            Menu.Add(new MenuPont("Címkenyomtatás", new FunkcioViewModel("Címkeív nyomtatása", () => new CimkeOldal(_api, Munkamenet))));
            Menu.Add(new MenuPont("Auditnapló", new FunkcioViewModel("Adatmódosítások naplója", () => new AuditOldal(_api, Munkamenet))));
        }

        KivalasztottMenu = Munkamenet.Leltarozhat ? leltarozas : eszkozok;
    }

    [RelayCommand]
    private void Kijelentkezes() => Kilepes(null);

    private void Kilepes(string? uzenet)
    {
        KivalasztottMenu = null;
        Menu.Clear();
        Munkamenet.Kilepes();
        Bejelentkezes.Tajekoztatas = uzenet;
    }

    private async Task AllapotEllenorzesAsync()
    {
        try
        {
            var allapot = await _api.AllapotAsync();
            SzerverElerheto = allapot.AdatbazisElerheto;
        }
        catch (ApiHiba)
        {
            SzerverElerheto = false;
        }
    }
}
