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
    /// Raz przy starcie: tytuł każdego okna Avalonii i każdy zasób tekstowy klas <c>Strings</c> podanych zestawów
    /// pokazuje nazwę marki zamiast nazwy ShareX.
    /// </summary>
    public static void Zainstaluj(IEnumerable<Assembly> zestawy)
    {
        Window.TitleProperty.Changed.AddClassHandler<Window>((okno, _) =>
        {
            string? tytul = okno.Title;
            if (tytul != null && tytul.Contains(NazwaBazowa, StringComparison.Ordinal))
            {
                okno.Title = ZamienNazwe(tytul);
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
            return tekst == null ? null : ZamienNazwe(tekst);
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
