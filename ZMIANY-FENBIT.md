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
przypięcie tagu ShareX i commitu tego repozytorium w `zasoby/zrzuty/wersja.json`). Pełny przepis budowania rozdawanego
pliku jest niżej, w sekcji „Budowanie”, więc samo to repozytorium wystarcza do odtworzenia programu.

## Budowanie

Rozdawany program powstaje z czystego drzewa jednego commitu gałęzi `fenbit/glowna` (np. `git archive <commit>`),
bez plików spoza commitu:

1. W korzeniu drzewa plik `global.json` przypinający .NET SDK builda (dziś 11.0.100; tag celuje w .NET 11):
   `{ "sdk": { "version": "11.0.100", "rollForward": "disable" } }`.
2. Publikacja samodzielna dla Windows x64 bez symboli debugowania, z commitem w metadanych (okno „O programie”):
   `dotnet publish "ShareX\ShareX.csproj" -c Release -p:Platform=x64 -r win-x64 --self-contained true -p:DebugType=none "-p:FenbitCommit=<commit>" -o <katalog wyniku>`.
3. Z wyniku usunięte pliki `*.pdb` (symbole paczek NuGet); dołożone `LICENSE.txt`, katalog `Licenses`, ten plik oraz
   `ZRODLO.txt` (nazwa programu, licencja, adres źródła `https://github.com/codergasm/fenbit-zrzuty/tree/<commit>`,
   tag ShareX i wersja SDK).
4. Sprawdzenia: plik `fenbitZrzuty.exe` w wyniku, brak hosta Native Messaging (`ShareX_NativeMessagingHost.exe`),
   pliki wykonywalne wyłącznie `fenbitZrzuty.exe` i `createdump.exe` (narzędzie zrzutu pamięci .NET), bez plików
   projektów `ShareX.Steam`, `ShareX.Setup` i `ShareX.ImageEditor.App`; tag ShareX z przypięcia jest najbliższym tagiem
   wydania commitu (`git describe`), a wersja zestawu `fenbitZrzuty.dll` jest wersją tego tagu.

Program Wrzut robi te kroki skryptem `zrzuty-build.ps1` (z manifestem SHA-256 każdego pliku wyniku), a przed
publikacją sprawdza drzewo strażnikiem połączeń sieciowych: każdy klient sieci poza miejscami z listy niżej (z liczbą
trafień na plik), paczka NuGet spoza listy paczek tagu bazowego i projekt „poza buildem” w odwołaniach
`ShareX\ShareX.csproj` to błąd.

## Baza i scalanie nowych wydań ShareX

- Baza: tag ShareX `v22.5.0` (commit `706503d26ebbbfc9d3b5a1130693c9c2733eaad5`, wydanie 2026-11-26; scalony
  2026-12-10, poprzednio `v22.4.0` z 2026-11-08). Bierzemy
  najnowsze stabilne wydanie ShareX opublikowane co najmniej 14 dni wcześniej; wiek liczymy od późniejszej z dwóch
  dat: daty tagu i dnia, w którym tag pierwszy raz pojawił się w naszym klonie (datę tagu ustawia jego autor).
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
| `ShareX.Avalonia/Fenbit/Fenbit.cs` (nowy) | `Marka`: nazwa, źródło i commit z metadanych, zamiana nazwy w tytułach okien i zasobach tekstowych, tytuł z nazwą ShareX na początku (powiadomienia); `BezSieci`: gniazdo odmawiające połączeń, klient HTTP bez sieci, odmowa FTP, SFTP, SMTP i pingu | marka, bez sieci | 2026-12-08, 2026-12-09 |
| `ShareX/Fenbit/FenbitZrzuty.cs` (nowy) | lista zadań i zadań po zrzucie wyciętych (wysyłka, skracanie adresów, analiza obrazu w usługach, monitor sieci), lista ustawień zaawansowanych wysyłki, tekst karty zastępowania nazewnictwa plików (polski albo angielski), start marki | bez sieci, marka | 2026-12-08, 2026-12-09 |
| `ShareX/Program.cs` | start marki na początku `Main` | marka | 2026-12-08 |
| `ShareX/ShareX.csproj` | plik `fenbitZrzuty.exe` (`AssemblyName`), opis pliku z marki, bez hosta Native Messaging, jego manifestów i ikony skojarzenia `.sxcu` w wyniku; prekompilacja ReadyToRun także pliku programu (warunek ShareX 22.5 bierze tylko zestawy o nazwie zaczynającej się od „ShareX”) | marka, izolacja, czas startu | 2026-12-08, 2026-12-10 |
| `ShareX/ShareX_Icon.ico`, `ShareX.HelpersLib/Resources/ShareX_Icon.ico`, `ShareX_Icon_White.ico`, `ShareX_Logo.png` | znak fenbit Zrzuty zamiast logo ShareX (te same nazwy plików) | marka | 2026-12-08 |
| `ShareX/Infrastructure/ApplicationInfo.cs` | nazwa z marki (katalog osobisty `Dokumenty\fenbit Zrzuty`, kanał, tytuły), własny muteks jednej instancji; wersja bez dopisku „Dev” (pole tylko do odczytu zamiast stałej, bez ostrzeżeń o martwym kodzie) | marka, izolacja | 2026-12-08, 2026-12-09 |
| `ShareX/SystemOptions.cs` | klucz rejestru `SOFTWARE\fenbit Zrzuty`; `DisableUpdateCheck` i `DisableUpload` zawsze włączone | izolacja, bez aktualizacji i wysyłki | 2026-12-08 |
| `ShareX/IntegrationHelpers.cs` | sprawdzanie i tworzenie wpisów powłoki (menu kontekstowe, „Wyślij do”, skojarzenia `.sxcu` i `.sxie`, hosty Native Messaging, Steam) i odinstalowanie wyłączone | izolacja od zwykłego ShareX | 2026-12-08 |
| `ShareX/Infrastructure/FileTypeRegistration.cs` | bez rejestrowania skojarzeń plików przy starcie | izolacja | 2026-12-08 |
| `ShareX/StartupManager.cs` | bez własnego autostartu (start daje program Wrzut) | izolacja | 2026-12-08 |
| `ShareX/CleanupManager.cs` | sprząta własny katalog tymczasowy zamiast `%TEMP%\ShareX` | izolacja | 2026-12-08 |
| `ShareX.HelpersLib/HttpClientFactory.cs` | gniazdo każdego klienta HTTP odmawia połączenia (wysyłka, aktualizacje, pobieranie); bez pośrednika, także systemowego (ShareX 22.5 wrócił do pośrednika systemowego, a jego wyszukiwanie przez WPAD i plik PAC biegnie poza gniazdem, które odmawia) | bez sieci | 2026-12-08, 2026-12-10 |
| `ShareX.UploadersLib/FileUploaders/FTP.cs`, `SFTP.cs`, `Email.cs` | odmowa przed utworzeniem klienta FTP, SFTP i SMTP | bez sieci | 2026-12-08 |
| `ShareX.HelpersLib/PingHelper.cs`, `ShareX.HelpersLib/Helpers/Helpers.cs`, `ShareX.Tools/Tools/NetworkMonitor/NetworkMonitorProbe.cs` | odmowa przed pingiem ICMP (monitor sieci wycięty z menu i zadań, `SendPing` bez wywołań; odmowa pilnuje przyszłych wywołań) | bez sieci | 2026-12-09 |
| `ShareX.Tools/Tools/OCR/OCRWindow.axaml`, `OCRViewModel.cs` | okno OCR bez usług w sieci (wyszukiwarki i tłumacze dostawały rozpoznany tekst w adresie): wiersz usług (lista, otwarcie, edycja listy) ukryty, polecenie otwarcia usługi nic nie robi; rozpoznawanie lokalne zostaje (od ShareX 22.5 PaddleOCR z modelami w paczce) | bez sieci | 2026-12-09, 2026-12-10 |
| `ShareX/Presentation/Notification/NotificationWindow.cs` | tytuł powiadomienia z nazwą marki, gdy wywołanie podaje „ShareX” albo „ShareX - …” (literał w kodzie, nie zasób) | marka | 2026-12-09 |
| `ShareX/Presentation/ActionsToolbar/ActionsToolbarWindow.axaml.cs`, `ActionsToolbarEditorWindow.axaml.cs` | zadania wycięte usuwane z listy paska działań także z zapisanych ustawień | bez wysyłki | 2026-12-09 |
| `ShareX.Tools/Tools/AnalyzeImage/GeminiProvider.cs`, `OpenRouterProvider.cs`, `ShareX.ImageEditor/Presentation/Views/EditorView.axaml.cs`, `ShareX.HistoryLib/Views/HistoryWindow.axaml.cs` | własne klienty HTTP zastąpione klientem bez sieci (analiza obrazu, wczytanie obrazu z adresu w edytorze, podgląd pozycji historii z adresu) | bez sieci | 2026-12-08, 2026-12-09 |
| `ShareX/TaskHelpers.cs` | zadania wycięte nie wykonują się (skróty, polecenia, menu); bez przeglądarki magazynów zdalnych; bez okna „Administrator systemu wyłączył funkcję przesyłania” przy każdym pliku (wysyłki nie ma z założenia); okna historii bez wysyłki pliku i analizy obrazu; obraz z okna statystyk z nazwą procesu programu zamiast „ShareX”; edytor pikseli (nowy w ShareX 22.5) bez usługi wysyłki | bez sieci, marka | 2026-12-08, 2026-12-09, 2026-12-10 |
| `ShareX.PixelEditor/UI/Commands/EditorCommands.cs` (projekt nowy w ShareX 22.5) | edytor pikseli bez polecenia wysyłki obrazu (menu „Plik” i paleta poleceń) | bez wysyłki | 2026-12-10 |
| `ShareX.PhotoEditor/UI/Commands/EditorCommands.File.cs`, `EditorCommands.View.cs` | edytor zdjęć bez polecenia wysyłki obrazu „file.upload” (podmenu udostępniania w menu „Plik” i lista poleceń) | bez wysyłki | 2026-12-12 |
| `ShareX.ImageEditor/Presentation/Views/EditorBuiltInToolbars.axaml`, `EditorView.axaml.cs` | edytor obrazów bez przycisku wysyłki obrazu na dolnym pasku i bez skrótu Ctrl+U | bez wysyłki | 2026-12-12 |
| `ShareX/TaskHelpers.cs` (edytory obrazów i zdjęć) | edytor obrazów bez obsługi `UploadImageRequested`, edytor zdjęć bez usługi `UploadImage` (jak edytor pikseli od 2026-12-10) | bez wysyłki | 2026-12-12 |
| `ShareX/Presentation/MainWindow/MainWindow.axaml.cs` | przeciągnięcie plików albo tekstu nad okno główne bez nakładki „Zwolnij, aby przesłać pliki” i bez wysyłki, Ctrl+V bez wysyłki schowka, menu zadania bez analizy obrazu | bez wysyłki | 2026-12-09 |
| `ShareX/Presentation/AfterCapture/AfterCaptureWindow.axaml.cs` | okno po przechwyceniu bez wyciętych zadań (analiza obrazu w usługach sieciowych) | bez sieci | 2026-12-09 |
| `ShareX.Tools/Tools/Metadata/TiffMetadataReader.cs` | okno metadanych bez pozycji „Map” (odnośnik niósł współrzędne GPS zdjęcia do openstreetmap.org); pozycja GPS zostaje jako tekst | bez sieci | 2026-12-09 |
| `ShareX/Presentation/ApplicationSettings/ApplicationSettingsWindow.axaml.cs` | nazwa pliku kopii ustawień z nazwy marki | marka | 2026-12-09 |
| `ShareX.HelpersLib/Presentation/Error/ErrorWindow.axaml.cs` | okno błędu bez przycisku zgłoszenia na liście zgłoszeń ShareX (błędy forka nie należą do ShareX) | marka | 2026-12-09 |
| `ShareX/WorkerTask.cs` | bez analizy obrazu po zrzucie | bez sieci | 2026-12-08 |
| `ShareX/ApplicationConfig.cs` | środkowy przycisk na ikonie w zasobniku: nagranie ekranu zamiast wysyłki ze schowka; domyślny pasek działań bez przycisków wysyłki; bez okna wyboru ikon przy pierwszym oknie głównym (jego opis odnosi się do wersji ShareX) | bez wysyłki, marka | 2026-12-08, 2026-12-09 |
| `ShareX/Presentation/MainWindow/MainMenuBuilder.cs` | bez darowizn, X i Discorda; bez analizy obrazu, przeglądarki magazynów zdalnych i monitora sieci w narzędziach; zadania po zrzucie bez wyciętych | bez sieci, marka | 2026-12-08 |
| `ShareX/Presentation/HotkeySettings/HotkeySettingsAvaloniaService.cs`, `ActionsToolbar/ActionsToolbarEditorWindow.axaml.cs`, `TaskSettings/TaskSettingsPageBuilder.cs`, `ApplicationSettings/ApplicationSettingsViewModel.cs` | listy zadań bez wyciętych; w zadaniu skrótu bez kart zadań po wysyłce, miejsc docelowych i kont | bez wysyłki | 2026-12-08 |
| `ShareX/Presentation/TaskSettings/TaskSettingsViewModel.cs` | z sekcji wysyłki zostaje nazewnictwo plików zapisu pod jego nazwą; bez strony monitorowanych folderów (wysyła nowe pliki z folderu) | bez wysyłki | 2026-12-08, 2026-12-09 |
| `ShareX/Presentation/TaskSettings/TaskSettingsPageBuilder.cs` | nazewnictwo plików: wzorzec zrzutów pod nazwą „Przechwytywanie”, podgląd z nazwą procesu programu zamiast „ShareX”, bez opcji wysyłki plików i zastępowania adresu wyniku; OCR bez opcji odnośnika usługi; strona „Zaawansowane” bez ustawień wysyłki; strona nadrzędna nazewnictwa plików pod tą nazwą, a jej karta zastępowania w zadaniu skrótu „Zastąp ustawienia nazewnictwa plików” zamiast „Zastąp ustawienia przesyłania” | bez wysyłki, marka | 2026-12-09 |
| `ShareX/Presentation/ApplicationSettings/ApplicationSettingsViewModel.cs`, `ApplicationSettingsWindow.axaml` | bez stron integracji, wysyłki i pośrednika sieci; na stronie „Zaawansowane” bez karty wysyłki (karta poza wyszukiwarką ustawień, która inaczej pokazuje każdy panel strony) i bez konfiguracji usług przesyłania | bez sieci, izolacja | 2026-12-08, 2026-12-09 |
| `ShareX/Presentation/LanguageFlags.cs` | flagi języków z zasobów zestawu `fenbitZrzuty` (do ShareX 22.4 w `ApplicationSettingsViewModel.cs` i `StartScreenViewModel.cs`, od ShareX 22.5 w tym pliku) | plik programu | 2026-12-08, 2026-12-10 |
| `ShareX/Presentation/About/AboutWindow.axaml.cs` | „O programie”: marka, informacja „na podstawie ShareX (ShareX Team)”, GPL 3.0, adres źródła z commitem, lista zmian, licencje bibliotek, projekt bazowy (krótkie opisy odnośników); bez odnośników do serwisów ShareX | GPL 3.0, marka | 2026-12-08, 2026-12-09 |
| `ShareX/Presentation/ActionsToolbar/ActionsToolbarWindow.axaml` | nazwa w pasku działań z marki | marka | 2026-12-08 |
| `ShareX.HelpersLib/ShareXResources.cs`, `ShareX.HelpersLib/Native/WindowsNativeWindow.cs`, `ShareX.ScreenCaptureLib/Presentation/ScreenRecording/ScreenRecordWindow.axaml.cs` | nazwa z marki (identyfikator klienta, tytuły okien natywnych, podpowiedź ikony nagrywania) | marka | 2026-12-08 |
| `ShareX.Avalonia/Fenbit/Fenbit.cs` | teksty bez długiego myślnika w miejscu odczytu zasobu (`ZasobyMarki`, `Marka.TekstZasobu`): przedrostek marki z myślnikiem daje dwukropek („fenbit Zrzuty: Edytor obrazów”), inny myślnik ze spacjami przecinek, półpauza bez spacji (zakresy) zostaje; brzmienia per tekst dla pl i en (nawias zamiast myślnika, zdania po zamianie marki: „projekt edytora zdjęć fenbit Zrzuty”, „Witamy w programie fenbit Zrzuty”, od ShareX 22.5 także „Dziękujemy za pobranie programu fenbit Zrzuty” i „fenbit Zrzuty pixel editor sprite”; wpis „Kolorowe ikony z wcześniejszych wersji.” usunięty, bo ShareX 22.5 zmienił ten tekst); prawa autorskie (`AboutWindow_Copyright`) bez zamiany marki; w tytule okna wyłącznie przedrostek marki (dalsza część bywa nazwą pliku) | zasada „bez długiego myślnika” właściciela, marka | 2026-12-10 |
| `ShareX/Presentation/TaskSettings/TaskSettingsPageBuilder.cs`, `TaskSettingsWindow.axaml.cs`, `ShareX.Tools/Tools/InspectWindow/InspectWindowService.cs`, `ShareX.HistoryLib/Views/StatsWindow.axaml.cs` | literały z długim myślnikiem: ścieżka akcji w nawiasie, symbol argumentu z dwukropkiem, badanie okna „tytuł (proces)”, pusta wartość statystyk „-” | zasada „bez długiego myślnika” | 2026-12-10 |
| `ShareX/Presentation/About/AboutWindow.axaml.cs` | bez gry pod logo (`ShareX/EasterEggs` niepodpięte, logo nic nie robi po kliknięciu) | decyzja właściciela (D14 c planu toru wrzut) | 2026-12-10 |
| `ShareX/Infrastructure/ApplicationSettingsRuntime.cs` | menedżer obserwacji folderów nie startuje: folder z ustawień zadania (także z ręcznie zmienionego pliku ustawień) nie uruchamia zadań | bez wysyłki (obserwacja wysyłała nowe pliki z folderu) | 2026-12-10 |
| `ShareX/Presentation/DisplayDiagnostics/DisplayDiagnosticsWindow.axaml.cs` (okno nowe w ShareX 22.5, menu debugowania) | raport diagnostyki ekranów z nazwą marki i plikiem programu zamiast „ShareX” i „ShareX.exe”; proponowana nazwa pliku raportu z pliku programu | marka | 2026-12-10 |

## Świadomie bez zmian

- Nazwy ShareX w przestrzeniach nazw, projektach, plikach źródłowych, bibliotekach `ShareX.*.dll`, klasie okien
  natywnych `ShareX.NativeOverlay` i nazwie pliku dziennika w katalogu osobistym (człowiek ich nie widzi w interfejsie).
- Odnośniki pomocy do dokumentacji ShareX (otwiera je przeglądarka, program sam się nie łączy).
- Odnośnik w oknie metadanych pliku, gdy sama wartość metadanych zawiera adres `https://` (np. strona autora
  zdjęcia): otwiera go przeglądarka po kliknięciu człowieka, a adres pochodzi z pliku, nie z programu. Adres mapy
  ze współrzędnych GPS zdjęcia, który ShareX dopisywał jako pozycję „Map”, jest wycięty (lista zmian wyżej).
- Strona „Formaty schowka” w ustawieniach aplikacji (wzorce tekstu kopiowanego z zadań), podpowiedź strony kopii
  zapasowej o historii przesyłania i opcja historii „Zapisuj tylko wtedy, gdy adres URL nie jest pusty”: teksty bez
  działania sieciowego.
- Zamiana nazwy w tekstach jest mechaniczna („ShareX” na „fenbit Zrzuty”) poza brzmieniami per tekst dla pl i en
  (lista zmian wyżej); w innych językach zdania z nazwą programu mogą brzmieć nienaturalnie. Długi myślnik
  zamienia reguła także w innych językach. Zaślepki z długim myślnikiem w wyciętym monitorze sieci i w tytułach wyciętych filtrów
  wysyłki zostają (człowiek ich nie widzi).
- Projekty `ShareX.Setup`, `ShareX.Steam`, `ShareX.NativeMessagingHost` i `ShareX.ImageEditor.App` zostają w
  rozwiązaniu, ale build fenbit (publikacja `ShareX/ShareX.csproj`) ich nie buduje ani nie rozdaje.
- Odnośnik w tekście odczytanym z kodu QR (od ShareX 22.5 podświetlony): otwiera go przeglądarka po kliknięciu
  człowieka, a adres pochodzi z kodu, nie z programu.
- Edytor pikseli (nowy w ShareX 22.5, lokalny): nazwa „ShareX Pixel Editor” w metadanych zapisanego pliku obrazka
  (człowiek jej nie widzi w interfejsie) i katalog kopii odzyskiwania `%TEMP%\ShareX` wyłącznie w trybie piaskownicy
  (program Wrzut nie uruchamia forka w tym trybie; poza nim kopie leżą w katalogu osobistym).
- Rozpoznawanie tekstu PaddleOCR (od ShareX 22.5): modele są w paczce, program ich nie pobiera.
- Nagrywanie przez FFmpeg (poza domyślnym nagrywaniem natywnym) zapisuje ustawienia sterownika `screen-capture-recorder`
  w rejestrze jak ShareX; FFmpeg nie jest w paczce i fork go nie pobiera.
