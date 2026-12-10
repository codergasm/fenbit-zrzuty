#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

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

using Avalonia.Controls;
using Avalonia.Input;
using ShareX.AvaloniaUI.Theming;
using ShareX.HelpersLib;
using ShareX.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;
using DrawingBitmap = SkiaSharp.SKBitmap;

namespace ShareX;

public partial class AboutWindow : Window
{
    private readonly AvaloniaBitmap _logoBitmap;
    // fenbit Zrzuty (D14 c planu toru wrzut, WJ30k.3): gra pod logo wycięta, logo nic nie robi po kliknięciu.
    private UpdateChecker? _updateChecker;
    private bool _updateChecked;

    public AboutWindow()
    {
        InitializeComponent();
        RequestedThemeVariant = ThemeManager.GetCurrentTheme();

        using DrawingBitmap logo = ShareXResources.Logo;
        using Stream logoStream = logo.GetStream();
        logoStream.Position = 0;
        _logoBitmap = new AvaloniaBitmap(logoStream);
        LogoImage.Source = _logoBitmap;
        // fenbit Zrzuty: marka, pochodzenie z ShareX, licencja, źródło z commitem i lista zmian (GPL-3.0).
        BrandText.Text = ShareX.Fenbit.Marka.Nazwa;
        BrandText.FontSize = 34;
        ProductNameText.Text = ApplicationInfo.Title;
        CopyrightText.Text = FenbitInformacja();
        SectionsControl.ItemsSource = CreateSections();

#if STEAM
        BuildText.Text = Strings.AboutWindow_SteamBuild;
        BuildText.IsVisible = true;
#elif MicrosoftStore
        BuildText.Text = Strings.AboutWindow_MicrosoftStoreBuild;
        BuildText.IsVisible = true;
#else
        if (!SystemOptions.DisableUpdateCheck)
        {
            UpdatePanel.IsVisible = true;
            UpdateStatusText.Text = Strings.AboutWindow_CheckingForUpdates;
        }
#endif

        Opened += OnOpened;
        Closed += (_, _) =>
        {
            _logoBitmap.Dispose();
        };
        KeyDown += OnWindowKeyDown;
    }

    private async void OnOpened(object? sender, EventArgs e)
    {
        Activate();

        if (!UpdatePanel.IsVisible || _updateChecked)
        {
            return;
        }

        _updateChecked = true;
        _updateChecker = ApplicationState.UpdateManager.CreateUpdateChecker();
        await _updateChecker.CheckUpdateAsync();

        UpdateProgress.IsVisible = false;

        switch (_updateChecker.Status)
        {
            case UpdateStatus.UpdateCheckFailed:
                UpdateStatusText.Text = Strings.AboutWindow_UpdateCheckFailed;
                break;
            case UpdateStatus.UpdateAvailable:
                UpdateStatusText.IsVisible = false;
                UpdateAvailableButton.Content = Strings.AboutWindow_NewVersionAvailable;
                UpdateAvailableButton.IsVisible = true;
                break;
            case UpdateStatus.UpToDate:
                UpdateStatusText.Text = Strings.AboutWindow_UpToDate;
                break;
        }
    }

    private async void OnUpdateAvailableClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_updateChecker == null)
        {
            return;
        }

        await UpdateMessageWindow.StartAsync(_updateChecker);
    }

    private void OnLinkClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is HyperlinkButton { DataContext: AboutLinkItem item })
        {
            URLHelpers.OpenURL(item.Uri.AbsoluteUri);
        }
    }

    // fenbit Zrzuty: zamiast odnośników do serwisów ShareX źródło forka, lista zmian, licencja i projekt bazowy.
    private static string FenbitCommit => string.IsNullOrEmpty(ShareX.Fenbit.Marka.Commit) ? "fenbit/glowna" : ShareX.Fenbit.Marka.Commit;

    private static string FenbitInformacja()
    {
        string commit = string.IsNullOrEmpty(ShareX.Fenbit.Marka.Commit) ? "build lokalny" : "commit " + ShareX.Fenbit.Marka.Commit[..Math.Min(12, ShareX.Fenbit.Marka.Commit.Length)];
        return $"Na podstawie programu ShareX (ShareX Team, Copyright (c) 2007-2026), licencja GNU GPL 3.0. " +
            $"Kod źródłowy: {ShareX.Fenbit.Marka.Zrodlo} ({commit}), lista zmian w pliku ZMIANY-FENBIT.md.";
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private static IReadOnlyList<AboutSection> CreateSections()
    {
        string zrodlo = ShareX.Fenbit.Marka.Zrodlo;
        string repo = new Uri(zrodlo).AbsolutePath.Trim('/');
        string commit = FenbitCommit.Length == 40 ? FenbitCommit[..12] : FenbitCommit;
        return
        [
            new AboutSection("Źródło i licencja",
            [
                new AboutLinkItem("Kod źródłowy", $"{repo} ({commit})", new Uri($"{zrodlo}/tree/{FenbitCommit}")),
                new AboutLinkItem("Lista zmian", "ZMIANY-FENBIT.md", new Uri($"{zrodlo}/blob/{FenbitCommit}/ZMIANY-FENBIT.md")),
                new AboutLinkItem("Licencja", "GNU GPL 3.0", new Uri($"{zrodlo}/blob/{FenbitCommit}/LICENSE.txt")),
                new AboutLinkItem("Licencje bibliotek", "Licenses", new Uri($"{zrodlo}/tree/{FenbitCommit}/Licenses"))
            ]),
            new AboutSection("Projekt bazowy",
            [
                new AboutLinkItem("ShareX (ShareX Team)", "ShareX/ShareX", new Uri("https://github.com/ShareX/ShareX"))
            ])
        ];
    }

    private static AboutLinkItem Link(string label, string url) => new(label, url, new Uri(url));
}

public sealed record AboutSection(string Title, IReadOnlyList<AboutLinkItem> Items);

public sealed record AboutLinkItem(string Label, string DisplayText, Uri Uri);
