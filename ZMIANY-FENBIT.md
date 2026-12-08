# fenbit Zrzuty: zmiany względem ShareX

fenbit Zrzuty to program do zrzutów i nagrań ekranu zbudowany z kodu **ShareX** (https://github.com/ShareX/ShareX,
ShareX Team, licencja GNU GPL 3.0, plik `LICENSE.txt`). To repozytorium (https://github.com/codergasm/fenbit-zrzuty)
jest forkiem ShareX; zmiany fenbit leżą na gałęzi `fenbit/glowna`, a gałęzie i tagi ShareX zostają bez zmian. Zgodnie
z GPL 3.0 §5 a ten plik wymienia każdy zmieniony plik z powodem i datą. Licencje bibliotek ShareX są w katalogu
`Licenses` i zostają.

## Po co ten fork

- Marka „fenbit Zrzuty” zamiast nazwy i logo ShareX w interfejsie i w pliku programu (nazwa i logo ShareX to znak
  towarowy, który nie przechodzi z licencją).
- Bez wysyłki i bez sieci: zrzut i nagranie trafiają do row-er wyłącznie przez osobny program Wrzut (akcja po zrzucie
  uruchamia `Wrzut.exe wrzuc --plik`), więc fork nie ma żadnego celu wysyłki ani połączenia sieciowego.
- Obok zwykłego ShareX: własny katalog osobisty, klucz rejestru, muteks i kanał, bez wpisów powłoki i bez autostartu.

Program buduje i przypina repozytorium fenbit (skrypty `zrzuty-build.ps1` i `zrzuty-aktualizuj.ps1` programu Wrzut,
przypięcie tagu ShareX i commitu tego repozytorium w `zasoby/zrzuty/wersja.json`).

## Baza i scalanie nowych wydań ShareX

- Baza: tag ShareX `v22.4.0` (commit `08bfff15e748a945944e609aca7faffbe888c7af`, wydanie 2026-11-08). Bierzemy
  najnowsze stabilne wydanie ShareX opublikowane co najmniej 14 dni wcześniej.
- Nowe wydanie: `fenbit/glowna` dostaje tag ShareX zwykłym `git merge` na gałęzi roboczej `fenbit/scalenie-<tag>`
  (skrypt `zrzuty-aktualizuj.ps1`: wybór tagu, scalenie, build, próba sieci, lista konfliktów). Scalamy przy wydaniu
  ShareX z poprawkami bezpieczeństwa i raz na kwartał; konflikt rozwiązuje sesja toru `wrzut`, a każde miejsce zmiany
  zostaje na liście niżej.
- Zasada łatki: jak najmniej miejsc. Nazwy ShareX w przestrzeniach nazw, projektach i plikach źródłowych zostają;
  funkcje sieciowe zostają w kodzie, a fork zabiera je z menu, list zadań i przebiegu (plik `ShareX/Fenbit/FenbitZrzuty.cs`)
  i odmawia połączeń w jednym miejscu (`ShareX.Avalonia/Fenbit/Fenbit.cs`).

## Lista zmian

| Plik | Zmiana | Powód | Data |
|---|---|---|---|
| `ZMIANY-FENBIT.md` | ten plik | GPL 3.0 §5 a, reguła scalania | 2026-12-08 |
| `Directory.build.props` | właściwości `FenbitNazwa`, `FenbitPlik`, `FenbitZrodlo`, metadane zestawów (nazwa, źródło, commit z buildu), `Company`, `Product`, `Copyright` z zachowaniem praw ShareX Team | marka jako jedna dana builda | 2026-12-08 |
| `ShareX.Avalonia/Fenbit/Fenbit.cs` (nowy) | `Marka`: nazwa, źródło i commit z metadanych, zamiana nazwy w tytułach okien i zasobach tekstowych; `BezSieci`: gniazdo odmawiające połączeń, klient HTTP bez sieci, odmowa FTP, SFTP i SMTP | marka, bez sieci | 2026-12-08 |
| `ShareX/Fenbit/FenbitZrzuty.cs` (nowy) | lista zadań i zadań po zrzucie wyciętych (wysyłka, skracanie adresów, analiza obrazu w usługach, monitor sieci), start marki | bez sieci, marka | 2026-12-08 |
| `ShareX/Program.cs` | start marki na początku `Main` | marka | 2026-12-08 |
| `ShareX/ShareX.csproj` | plik `fenbitZrzuty.exe` (`AssemblyName`), opis pliku z marki, bez hosta Native Messaging, jego manifestów i ikony skojarzenia `.sxcu` w wyniku | marka, izolacja | 2026-12-08 |
| `ShareX/ShareX_Icon.ico`, `ShareX.HelpersLib/Resources/ShareX_Icon.ico`, `ShareX_Icon_White.ico`, `ShareX_Logo.png` | znak fenbit Zrzuty zamiast logo ShareX (te same nazwy plików) | marka | 2026-12-08 |
| `ShareX/Infrastructure/ApplicationInfo.cs` | nazwa z marki (katalog osobisty `Dokumenty\fenbit Zrzuty`, kanał, tytuły), własny muteks jednej instancji | marka, izolacja | 2026-12-08 |
| `ShareX/SystemOptions.cs` | klucz rejestru `SOFTWARE\fenbit Zrzuty`; `DisableUpdateCheck` i `DisableUpload` zawsze włączone | izolacja, bez aktualizacji i wysyłki | 2026-12-08 |
| `ShareX/IntegrationHelpers.cs` | sprawdzanie i tworzenie wpisów powłoki (menu kontekstowe, „Wyślij do”, skojarzenia `.sxcu` i `.sxie`, hosty Native Messaging, Steam) i odinstalowanie wyłączone | izolacja od zwykłego ShareX | 2026-12-08 |
| `ShareX/Infrastructure/FileTypeRegistration.cs` | bez rejestrowania skojarzeń plików przy starcie | izolacja | 2026-12-08 |
| `ShareX/StartupManager.cs` | bez własnego autostartu (start daje program Wrzut) | izolacja | 2026-12-08 |
| `ShareX/CleanupManager.cs` | sprząta własny katalog tymczasowy zamiast `%TEMP%\ShareX` | izolacja | 2026-12-08 |
| `ShareX.HelpersLib/HttpClientFactory.cs` | gniazdo każdego klienta HTTP odmawia połączenia (wysyłka, aktualizacje, pobieranie) | bez sieci | 2026-12-08 |
| `ShareX.UploadersLib/FileUploaders/FTP.cs`, `SFTP.cs`, `Email.cs` | odmowa przed utworzeniem klienta FTP, SFTP i SMTP | bez sieci | 2026-12-08 |
| `ShareX.Tools/Tools/AnalyzeImage/GeminiProvider.cs`, `OpenRouterProvider.cs`, `ShareX.ImageEditor/Presentation/Views/EditorView.axaml.cs` | własne klienty HTTP zastąpione klientem bez sieci (analiza obrazu, wczytanie obrazu z adresu w edytorze) | bez sieci | 2026-12-08 |
| `ShareX/TaskHelpers.cs` | zadania wycięte nie wykonują się (skróty, polecenia, menu); bez przeglądarki magazynów zdalnych | bez sieci | 2026-12-08 |
| `ShareX/WorkerTask.cs` | bez analizy obrazu po zrzucie | bez sieci | 2026-12-08 |
| `ShareX/ApplicationConfig.cs` | środkowy przycisk na ikonie w zasobniku: nagranie ekranu zamiast wysyłki ze schowka | bez wysyłki | 2026-12-08 |
| `ShareX/Presentation/MainWindow/MainMenuBuilder.cs` | bez darowizn, X i Discorda; bez analizy obrazu, przeglądarki magazynów zdalnych i monitora sieci w narzędziach; zadania po zrzucie bez wyciętych | bez sieci, marka | 2026-12-08 |
| `ShareX/Presentation/HotkeySettings/HotkeySettingsAvaloniaService.cs`, `ActionsToolbar/ActionsToolbarEditorWindow.axaml.cs`, `TaskSettings/TaskSettingsPageBuilder.cs`, `ApplicationSettings/ApplicationSettingsViewModel.cs` | listy zadań bez wyciętych; w zadaniu skrótu bez kart zadań po wysyłce, miejsc docelowych i kont | bez wysyłki | 2026-12-08 |
| `ShareX/Presentation/TaskSettings/TaskSettingsViewModel.cs` | z sekcji wysyłki zostaje nazewnictwo plików zapisu pod jego nazwą | bez wysyłki | 2026-12-08 |
| `ShareX/Presentation/ApplicationSettings/ApplicationSettingsViewModel.cs`, `ApplicationSettingsWindow.axaml` | bez stron integracji, wysyłki i pośrednika sieci, bez opcji wyłączenia wysyłki | bez sieci, izolacja | 2026-12-08 |
| `ShareX/Presentation/ApplicationSettings/ApplicationSettingsViewModel.cs`, `StartScreen/StartScreenViewModel.cs` | flagi języków z zasobów zestawu `fenbitZrzuty` | plik programu | 2026-12-08 |
| `ShareX/Presentation/About/AboutWindow.axaml.cs` | „O programie”: marka, informacja „na podstawie ShareX (ShareX Team)”, GPL 3.0, adres źródła z commitem, lista zmian, licencje bibliotek, projekt bazowy (krótkie opisy odnośników); bez odnośników do serwisów ShareX | GPL 3.0, marka | 2026-12-08, 2026-12-09 |
| `ShareX/Presentation/ActionsToolbar/ActionsToolbarWindow.axaml` | nazwa w pasku działań z marki | marka | 2026-12-08 |
| `ShareX.HelpersLib/ShareXResources.cs`, `ShareX.HelpersLib/Native/WindowsNativeWindow.cs`, `ShareX.ScreenCaptureLib/Presentation/ScreenRecording/ScreenRecordWindow.axaml.cs` | nazwa z marki (identyfikator klienta, tytuły okien natywnych, podpowiedź ikony nagrywania) | marka | 2026-12-08 |

## Świadomie bez zmian

- Nazwy ShareX w przestrzeniach nazw, projektach, plikach źródłowych, bibliotekach `ShareX.*.dll`, klasie okien
  natywnych `ShareX.NativeOverlay` i nazwie pliku dziennika w katalogu osobistym (człowiek ich nie widzi w interfejsie).
- Odnośniki pomocy do dokumentacji ShareX (otwiera je przeglądarka, program sam się nie łączy).
- Zamiana nazwy w tekstach jest mechaniczna („ShareX” na „fenbit Zrzuty”), więc kilka zdań brzmi nienaturalnie
  (np. okno wyboru ikon wspomina „fenbit Zrzuty 21”).
- Projekty `ShareX.Setup`, `ShareX.Steam`, `ShareX.NativeMessagingHost` i `ShareX.ImageEditor.App` zostają w
  rozwiązaniu, ale build fenbit (publikacja `ShareX/ShareX.csproj`) ich nie buduje ani nie rozdaje.
- Nagrywanie przez FFmpeg (poza domyślnym nagrywaniem natywnym) zapisuje ustawienia sterownika `screen-capture-recorder`
  w rejestrze jak ShareX; FFmpeg nie jest w paczce i fork go nie pobiera.
