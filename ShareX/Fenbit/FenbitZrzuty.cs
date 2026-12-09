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

using ShareX.Fenbit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace ShareX;

/// <summary>
/// fenbit Zrzuty: start marki i lista funkcji wyciętych, bo wysyłają do sieci (D13 planu toru wrzut). Funkcje
/// zostają w kodzie ShareX (mniejsza łatka przy scalaniu wydań), a ten plik zabiera je z menu, list zadań i przebiegu.
/// </summary>
internal static class FenbitZrzuty
{
    /// <summary>Zadania (skróty, przyciski, polecenia), które wysyłają albo łączą się z siecią.</summary>
    private static readonly HashSet<HotkeyType> ZadaniaWyciete =
    [
        HotkeyType.FileUpload,
        HotkeyType.FolderUpload,
        HotkeyType.ClipboardUpload,
        HotkeyType.ClipboardUploadWithContentViewer,
        HotkeyType.UploadText,
        HotkeyType.UploadURL,
        HotkeyType.DragDropUpload,
        HotkeyType.ShortenURL,
        HotkeyType.StopUploads,
        HotkeyType.AnalyzeImage,
        HotkeyType.NetworkMonitor
    ];

    /// <summary>Zadania po zrzucie, które wysyłają obraz (do hosta albo do usługi analizy obrazu).</summary>
    private static readonly HashSet<AfterCaptureTasks> ZadaniaPoZrzucieWyciete =
    [
        AfterCaptureTasks.AnalyzeImage,
        AfterCaptureTasks.ShowBeforeUploadWindow,
        AfterCaptureTasks.UploadImageToHost
    ];

    internal static bool CzyWyciete(HotkeyType zadanie) => ZadaniaWyciete.Contains(zadanie);

    internal static bool CzyWyciete(AfterCaptureTasks zadanie) => ZadaniaPoZrzucieWyciete.Contains(zadanie);

    /// <summary>
    /// Karta zastępowania strony nazewnictwa plików w zadaniu skrótu: zasób ShareX mówi o ustawieniach przesyłania, a z
    /// sekcji wysyłki zostaje tylko nazewnictwo plików. Tłumaczenia ShareX tego tekstu nie mają, więc polski albo angielski.
    /// </summary>
    internal static string ZastapNazewnictwo =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pl" ? "Zastąp ustawienia nazewnictwa plików" : "Override file naming settings";

    /// <summary>Ustawienia zaawansowane zadania, które dotyczą wyłącznie wysyłki (kategorie wysyłki i opcje przy wysyłce plików).</summary>
    private static readonly HashSet<string> UstawieniaWysylki = new(StringComparer.Ordinal)
    {
        nameof(TaskSettingsAdvanced.ProcessImagesDuringFileUpload),
        nameof(TaskSettingsAdvanced.ProcessImagesDuringClipboardUpload),
        nameof(TaskSettingsAdvanced.ProcessImagesDuringExtensionUpload),
        nameof(TaskSettingsAdvanced.UseAfterCaptureTasksDuringFileUpload),
        nameof(TaskSettingsAdvanced.TextTaskSaveAsFile),
        nameof(TaskSettingsAdvanced.AutoClearClipboard)
    };

    internal static bool CzyUstawienieWysylki(PropertyInfo wlasciwosc)
    {
        string kategoria = wlasciwosc.GetCustomAttribute<System.ComponentModel.CategoryAttribute>()?.Category ?? string.Empty;
        return kategoria.Contains("upload", StringComparison.OrdinalIgnoreCase) || UstawieniaWysylki.Contains(wlasciwosc.Name);
    }

    /// <summary>Raz na początku Main: tytuły okien i zasoby tekstowe wszystkich zestawów programu z nazwą marki.</summary>
    internal static void Zainstaluj()
    {
        Marka.Zainstaluj(ZestawyProgramu());
    }

    private static List<Assembly> ZestawyProgramu()
    {
        Assembly glowny = typeof(FenbitZrzuty).Assembly;
        List<Assembly> zestawy = [glowny];
        HashSet<string> odwiedzone = new(StringComparer.Ordinal) { glowny.GetName().Name ?? string.Empty };

        for (int i = 0; i < zestawy.Count; i++)
        {
            foreach (AssemblyName nazwa in zestawy[i].GetReferencedAssemblies())
            {
                if (nazwa.Name == null || !nazwa.Name.StartsWith(Marka.NazwaBazowa + ".", StringComparison.Ordinal) || !odwiedzone.Add(nazwa.Name))
                {
                    continue;
                }

                try
                {
                    zestawy.Add(Assembly.Load(nazwa));
                }
                catch (Exception)
                {
                    // Zestaw nieobecny w wydaniu: jego teksty nie są pokazywane.
                }
            }
        }

        return zestawy;
    }
}
