#region License Information (GPL v3)

/*
    fenbit Zrzuty: fork ShareX (https://github.com/ShareX/ShareX)
    Copyright (c) 2007-2026 ShareX Team
    Zmiany fenbit (c) 2026, lista w ZMIANY-FENBIT.md w korzeniu repozytorium

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

#nullable enable

using Avalonia;
using Avalonia.Controls;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace ShareX.Fenbit;

/// <summary>
/// Marka forka jako dana z buildu: nazwa, adres źródła i commit przychodzą z właściwości MSBuild
/// <c>FenbitNazwa</c>, <c>FenbitZrodlo</c> i <c>FenbitCommit</c> (Directory.build.props), a nie z kodu.
/// Nazwa ShareX zostaje w przestrzeniach nazw, projektach i plikach źródłowych (mniejsza łatka), znika z tekstów,
/// które widzi człowiek: tytułów okien i zasobów tekstowych.
/// </summary>
public static class Marka
{
    public const string NazwaBazowa = "ShareX";

    public static string Nazwa { get; } = Odczytaj("FenbitNazwa") ?? "fenbit Zrzuty";

    public static string Zrodlo { get; } = Odczytaj("FenbitZrodlo") ?? "https://github.com/codergasm/fenbit-zrzuty";

    /// <summary>Commit forka, z którego zbudowano program (pusty w buildzie bez skryptu zrzuty-build.ps1).</summary>
    public static string Commit { get; } = Odczytaj("FenbitCommit") ?? string.Empty;

    public static string ZamienNazwe(string? tekst)
    {
        if (string.IsNullOrEmpty(tekst)) return tekst ?? string.Empty;
        return tekst.Contains(NazwaBazowa, StringComparison.Ordinal) ? tekst.Replace(NazwaBazowa, Nazwa, StringComparison.Ordinal) : tekst;
    }

    /// <summary>
    /// Tytuł z literałem nazwy ShareX na początku („ShareX” albo „ShareX - …”, np. w powiadomieniach); dalsza część
    /// tytułu (np. nazwa pliku) zostaje bez zmian.
    /// </summary>
    public static string ZamienTytul(string? tytul)
    {
        if (string.IsNullOrEmpty(tytul)) return string.Empty;
        if (tytul == NazwaBazowa) return Nazwa;
        return tytul.StartsWith(NazwaBazowa + " - ", StringComparison.Ordinal) ? Nazwa + tytul[NazwaBazowa.Length..] : tytul;
    }

    /// <summary>
    /// Tekst bez długiego myślnika (zasada właściciela, D14 b planu toru wrzut, WJ30k.3): przedrostek marki
    /// z myślnikiem („fenbit Zrzuty \u2014 Edytor”) daje dwukropek, każdy inny długi myślnik albo półpauza ze spacjami
    /// daje przecinek; półpauza bez spacji (zakresy 2007\u20132026, kierunki) zostaje.
    /// </summary>
    public static string BezMyslnika(string tekst)
    {
        if (tekst.IndexOf('\u2014') < 0 && tekst.IndexOf('\u2013') < 0) return tekst;
        return MyslnikZeSpacjami.Replace(BezMyslnikaPrzedrostka(tekst), ", ");
    }

    /// <summary>Wyłącznie przedrostek marki z myślnikiem („fenbit Zrzuty \u2014 X” = „fenbit Zrzuty: X”).</summary>
    public static string BezMyslnikaPrzedrostka(string tekst)
    {
        foreach (char kreska in "\u2014\u2013")
        {
            string przedrostek = Nazwa + " " + kreska + " ";
            if (tekst.StartsWith(przedrostek, StringComparison.Ordinal)) return Nazwa + ": " + tekst[przedrostek.Length..];
        }
        return tekst;
    }

    /// <summary>
    /// Tekst zasobu w programie: wyjątki zamiany marki i brzmienia z nawiasem (WJ30k.3, spis w dzienniku toru wrzut),
    /// inaczej zamiana nazwy i reguła <see cref="BezMyslnika"/>. Prawa autorskie (<c>AboutWindow_Copyright</c>) bez
    /// zamiany marki: należą do zespołu ShareX (okno „O programie” pokazuje informację forka, a nie ten tekst).
    /// </summary>
    public static string TekstZasobu(string nazwa, string tekst)
    {
        if (nazwa == "AboutWindow_Copyright") return tekst;
        if (Brzmienia.TryGetValue(tekst, out string? brzmienie)) return brzmienie;
        return BezMyslnika(ZamienNazwe(tekst));
    }

    private static readonly System.Text.RegularExpressions.Regex MyslnikZeSpacjami =
        new(@"\s+[\u2014\u2013]\s+", System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>
    /// Brzmienia per tekst dla pl i en (klucz: tekst oryginalny tłumaczenia, więc wyjątek dotyczy dokładnie tego
    /// tłumaczenia; inne języki według reguły). Mechaniczna zamiana marki dawała tu zdania typu „Dziękujemy za pobranie
    /// fenbit Zrzuty” albo nazwę „fenbit Zrzuty Photo Editor”, a reguła myślnika przecinek tam, gdzie lepszy jest nawias.
    /// Przy aktualizacji ShareX klucze sprawdza się z zasobami nowego wydania (tekst zmieniony w ShareX = wpis martwy).
    /// </summary>
    private static readonly Dictionary<string, string> Brzmienia = UtworzBrzmienia();

    private static Dictionary<string, string> UtworzBrzmienia()
    {
        Dictionary<string, string> wzory = new(StringComparer.Ordinal)
        {
            // EditorCommands_FormatDoesNotSupportLayers (pl)
            ["„{0}” nie obsługuje warstw. Zapisać spłaszczoną kopię w tym formacie czy zapisać jako projekt ShareX Photo Editor, aby zachować warstwy?"] = "„{0}” nie obsługuje warstw. Zapisać spłaszczoną kopię w tym formacie czy zapisać jako projekt edytora zdjęć {marka}, aby zachować warstwy?",
            // EditorCommands_FormatDoesNotSupportLayers (en)
            ["\"{0}\" does not support layers. Save a flattened copy in this format, or save as a ShareX Photo Editor project to keep the layers?"] = "\"{0}\" does not support layers. Save a flattened copy in this format, or save as a {marka} photo editor project to keep the layers?",
            // ImageIO_InvalidProject (pl)
            ["Nie można otworzyć „{0}”, ponieważ nie jest to prawidłowy projekt ShareX Photo Editor lub plik jest uszkodzony."] = "Nie można otworzyć „{0}”, ponieważ nie jest to prawidłowy projekt edytora zdjęć {marka} lub plik jest uszkodzony.",
            // ImageIO_InvalidProject (en)
            ["Could not open \"{0}\" because it is not a valid ShareX Photo Editor project or the file is damaged."] = "Could not open \"{0}\" because it is not a valid {marka} photo editor project or the file is damaged.",
            // ImageIO_ProjectFormat (pl)
            ["Projekt ShareX Photo Editor"] = "Projekt edytora zdjęć {marka}",
            // ImageIO_ProjectFormat (en)
            ["ShareX Photo Editor Project"] = "{marka} photo editor project",
            // StartScreen_Welcome (pl)
            ["Witamy w ShareX"] = "Witamy w programie {marka}",
            // StartScreen_ThankYou (pl, ShareX 22.5)
            ["Dziękujemy za pobranie ShareX"] = "Dziękujemy za pobranie programu {marka}",
            // File_Project edytora pikseli (pl, ShareX 22.5)
            ["Sprite edytora pikseli ShareX"] = "Sprite edytora pikseli {marka}",
            // File_Project edytora pikseli (en, ShareX 22.5)
            ["ShareX Pixel editor sprite"] = "{marka} pixel editor sprite",
            // IndexerText_Generated_by (pl)
            ["Wygenerowano przez ShareX Directory Indexer w dniu {0:yyyy-MM-dd 'at' HH:mm:ss 'UTC'}. Najnowszą wersję można pobrać z: {1}"] = "Wygenerowano narzędziem indeksowania katalogów {marka} w dniu {0:yyyy-MM-dd 'at' HH:mm:ss 'UTC'}. Najnowszą wersję można pobrać z: {1}",
            // AutoCaptureWindow_Status (pl)
            ["Pozostały czas: {0} s ({1}%) \u2014 Łącznie: {2}"] = "Pozostały czas: {0} s ({1}%), łącznie: {2}",
            // AutoCaptureWindow_Status (en)
            ["Time left: {0} s ({1}%) \u2014 Total: {2}"] = "Time left: {0} s ({1}%), total: {2}",
            // TaskSettingsWindow_WatchFolderSummary (pl)
            ["{0} \u2014 {1} \u2014 Uwzględnij podfoldery: {2}"] = "{0} ({1}), uwzględnij podfoldery: {2}",
            // TaskSettingsWindow_WatchFolderSummary (en)
            ["{0} \u2014 {1} \u2014 Include subfolders: {2}"] = "{0} ({1}), include subfolders: {2}",
            // SwatchesPanel_SwatchTip (pl)
            ["#{0} \u2014 kliknięcie: kolor narzędzia, Alt/Ctrl+klik: tło, prawy przycisk: usuń"] = "#{0} (kliknięcie: kolor narzędzia, Alt/Ctrl+klik: tło, prawy przycisk: usuń)",
            // SwatchesPanel_SwatchTip (en)
            ["#{0} \u2014 click: foreground, Alt/Ctrl-click: background, right-click: delete"] = "#{0} (click: foreground, Alt/Ctrl-click: background, right-click: delete)",
            // MetadataViewModel_Window_title_file (pl)
            ["ShareX \u2014 metadane \u2014 {0}"] = "{marka}: metadane ({0})",
            // BoxShareAccessLevel_Collaborators (pl)
            ["Współpracownicy \u2014 tylko zaproszone osoby"] = "Współpracownicy (tylko zaproszone osoby)",
            // BoxShareAccessLevel_Company (pl)
            ["Firma \u2014 osoby w Twojej firmie"] = "Firma (osoby w Twojej firmie)",
            // BoxShareAccessLevel_Open (pl)
            ["Publiczne \u2014 osoby mające łącze"] = "Publiczne (osoby mające łącze)",
        };
        Dictionary<string, string> wynik = new(StringComparer.Ordinal);
        foreach (KeyValuePair<string, string> wzor in wzory) wynik[wzor.Key] = wzor.Value.Replace("{marka}", Nazwa, StringComparison.Ordinal);
        return wynik;
    }

    /// <summary>
    /// Raz przy starcie: tytuł każdego okna Avalonii i każdy zasób tekstowy klas <c>Strings</c> podanych zestawów
    /// pokazuje nazwę marki zamiast nazwy ShareX, bez długiego myślnika (w tytule okna wyłącznie przedrostek marki:
    /// dalsza część tytułu bywa nazwą pliku człowieka).
    /// </summary>
    public static void Zainstaluj(IEnumerable<Assembly> zestawy)
    {
        Window.TitleProperty.Changed.AddClassHandler<Window>((okno, _) =>
        {
            string? tytul = okno.Title;
            if (tytul == null) return;
            string nowy = BezMyslnikaPrzedrostka(ZamienNazwe(tytul));
            if (!string.Equals(nowy, tytul, StringComparison.Ordinal))
            {
                okno.Title = nowy;
            }
        });

        foreach (Assembly zestaw in zestawy)
        {
            PodmienZasoby(zestaw);
        }
    }

    private static void PodmienZasoby(Assembly zestaw)
    {
        Type[] typy;
        try
        {
            typy = zestaw.GetTypes();
        }
        catch (ReflectionTypeLoadException wyjatek)
        {
            typy = wyjatek.Types.OfType<Type>().ToArray();
        }

        foreach (Type typ in typy)
        {
            if (typ.Name != "Strings") continue;

            FieldInfo? pole = typ.GetField("resourceMan", BindingFlags.NonPublic | BindingFlags.Static);
            PropertyInfo? wlasciwosc = typ.GetProperty("ResourceManager", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (pole == null || wlasciwosc?.GetValue(null) is not ResourceManager obecny || obecny is ZasobyMarki) continue;

            pole.SetValue(null, new ZasobyMarki(obecny.BaseName, typ.Assembly));
        }
    }

    private static string? Odczytaj(string klucz)
    {
        string? wartosc = typeof(Marka).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(atrybut => atrybut.Key == klucz)?.Value;
        return string.IsNullOrWhiteSpace(wartosc) ? null : wartosc;
    }

    private sealed class ZasobyMarki(string nazwaBazowa, Assembly zestaw) : ResourceManager(nazwaBazowa, zestaw)
    {
        public override string? GetString(string name, CultureInfo? culture)
        {
            string? tekst = base.GetString(name, culture);
            return tekst == null ? null : TekstZasobu(name, tekst);
        }
    }
}

/// <summary>
/// Bez wysyłki i bez sieci (decyzja D13 planu toru wrzut): każde połączenie HTTP programu idzie przez klienta,
/// którego gniazdo odmawia połączenia, a FTP, SFTP i SMTP odmawiają przed utworzeniem klienta. Zrzut trafia do row-er
/// wyłącznie przez program Wrzut (akcja po zrzucie uruchamia Wrzut.exe z plikiem).
/// </summary>
public static class BezSieci
{
    /// <summary>Zawsze prawda; właściwość, nie stała, żeby warunki z nią nie dawały ostrzeżeń o martwym kodzie.</summary>
    public static bool Wlaczone { get; } = true;

    public static ValueTask<Stream> OdmowPolaczenia(SocketsHttpConnectionContext kontekst, CancellationToken anulowanie)
    {
        return ValueTask.FromException<Stream>(new HttpRequestException(Komunikat("połączenie z " + kontekst.DnsEndPoint.Host)));
    }

    /// <summary>Klient HTTP dla miejsc, które tworzyły własny <see cref="HttpClient"/>: każde żądanie kończy się błędem.</summary>
    public static HttpClient NowyKlient()
    {
        return new HttpClient(new SocketsHttpHandler
        {
            ConnectCallback = OdmowPolaczenia,
            UseProxy = false,
            UseCookies = false
        });
    }

    public static void Odmow(string co)
    {
        throw new InvalidOperationException(Komunikat(co));
    }

    private static string Komunikat(string co) => $"{Marka.Nazwa} nie łączy się z siecią ({co}).";
}
