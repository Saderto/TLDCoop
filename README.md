# The Long Dark: моды EMPEROR / EMPEROR's mods

Моды для The Long Dark (MelonLoader 0.7, игра 2.60). Все бесплатные.
Mods for The Long Dark (MelonLoader 0.7, game 2.60). All free.

**Discord:** https://discord.gg/ezT7PRZmuS — вопросы, баги, поиск напарника / questions, bugs, finding a partner.

**Проще всего / Easiest:** скачайте [TLDModsLauncher.exe](https://github.com/Saderto/TLDCoop/releases/latest/download/TLDModsLauncher.exe),
запустите, отметьте нужные моды и нажмите «Установить». Он сам поставит MelonLoader и библиотеки.
Download the launcher, tick the mods and press "Install"; it sets up MelonLoader and the libraries itself.

До 11.2026 моды назывались по-старому (`TLDTrainer`, `...BySeagull`).
Новая версия сама переносит сохранения и настройки из старой папки при первом запуске и убирает старый dll; лаунчер 1.0.6
делает это при обновлении. Сохранения в игре не теряются: их ключи остались прежними.
Until 11.2026 the mods had their old names (`TLDTrainer`, `...BySeagull`).
The new version moves your saves and settings from the old folder on its first start and puts the old dll aside; launcher 1.0.6
does it when updating. Game saves are kept: their keys did not change.

| Папка / Folder | Что это / What it is |
|---|---|
| `SmokesByEMPEROR` | Сигареты, сигары, сигариллы, трубки, зажигалки (0.1.177, основные функции проверены на TLD 2.61) / Cigarettes, cigars, cigarillos, pipes, lighters (0.1.177, core functions tested on TLD 2.61) |
| `SmokehouseByEMPEROR` | Коптильня, котёл для консервов и стол для колбас (0.4.44, основные функции проверены на TLD 2.61) / Smokehouse, canning kettle and sausage table (0.4.44, core functions tested on TLD 2.61) |
| `FeatsByEMPEROR` | Новые подвиги (проверено на TLD 2.61) / New feats (tested on TLD 2.61) |
| `JellyfishByEMPEROR` | Медузы северного моря: банка, аквариум, свечение (0.2.16, исправлен повторный спавн банок, проверено на TLD 2.61) / Jellyfish of the northern sea: jar, aquarium, glow (0.2.16, fixed repeated jar spawning, tested on TLD 2.61) |
| `MatchboxesByEMPEROR` | Спичечные коробки: 120 этикеток для коллекции (0.3.6, проверено на TLD 2.61) / Matchboxes: 120 collectible labels (0.3.6, tested on TLD 2.61) |
| `SnacksByEMPEROR` | Снеки: 1546 видов от 159 марок, свои эффекты / Snacks: 1546 kinds from 159 brands, own effects |
| `NoodlesByEMPEROR` | Лапша: 280 видов от 92 марок, свои эффекты / Noodles: 280 kinds from 92 brands, own effects |
| `TeaCoffeeByEMPEROR` | Чай и кофе: 283 напитка в своей посуде, свои эффекты (0.5.10, основные функции проверены на TLD 2.61) / Tea and coffee: 283 drinks in their own vessels, own effects (0.5.10, core functions tested on TLD 2.61) |
| `TrainerByEMPEROR` | Трейнер: окно + модуль в игре (2.5.29, основные функции проверены на TLD 2.61) / Trainer: window + in-game module (2.5.29, core functions tested on TLD 2.61) |
| `SmokehouseByEMPEROR` | плагин `SmokesAudioOnByEMPEROR.dll` в папке `Plugins` для звука кипения котла (лаунчер ставит его сам) / the `SmokesAudioOnByEMPEROR.dll` plugin in `Plugins` for the kettle's boiling sound (the launcher installs it) |
| `FoodPackByEMPEROR` | Новая еда и напитки с эффектами (1.1.15, основные функции проверены на TLD 2.61) / New food and drinks with effects (1.1.15, core functions tested on TLD 2.61) |
| `FoodBalanceByEMPEROR` | Ползунки: сколько еды разных модов на картах и в контейнерах (1.0.8, основные функции проверены на TLD 2.61) / Sliders: how much food of each food mod spawns on maps and in containers (1.0.8, core functions tested on TLD 2.61) |
| `ContainerLabelsByEMPEROR` | Подписи на контейнерах / Labels on containers. Проверено на TLD 2.61: переименование, цвета и сохранение / Tested on TLD 2.61: renaming, colours and persistence. |
| `InventorySearchByEMPEROR` | Поиск в инвентаре (проверено на TLD 2.61) / Inventory search (tested on TLD 2.61) |
| `MarkersByEMPEROR` | Метки на тропах, дальность 10–5000 м (0.4.7, проверено на TLD 2.61) / Trail markers, range 10–5000 m (0.4.7, tested on TLD 2.61) |
| `TLDAssets` | Лаунчер, список модов для него и автообновление / The launcher, its mod list and the auto update |

## Файлы из игры / Game files

Копий файлов игры в репозитории и в архивах нет.
Часть картинок FoodPack, копчёное мясо и рыба Smokehouse и фон значков Feats нарисованы поверх игровых текстур.
Оформление лаунчера (рамки, кнопки, шрифты) он тоже берёт из установленной у игрока игры.

There are no copies of game files in this repository or in the archives. Some FoodPack images, the Smokehouse smoked meat and fish and the Feats badge background
are painted over game textures. The launcher also takes its look (frames, buttons, fonts) from the player's installed game.

Код FoodPack, FoodBalance, ContainerLabels, InventorySearch и Markers восстановлен из готовых dll (исходники были потеряны):
он собирается и работает так же, но без комментариев, и часть имён в нём машинные.
The code of FoodPack, FoodBalance, ContainerLabels, InventorySearch and Markers was recovered from the built dlls (the
original sources were lost): it builds and works the same, but has no comments and some names are machine-generated.

## Что нужно для работы / Requirements

Всем модам нужен MelonLoader 0.7 и игра 2.60. Кроме того / All mods need MelonLoader 0.7 and game 2.60. In addition:

| Мод / Mod | Нужно / Needs |
|---|---|
| `SmokesByEMPEROR` | AfflictionComponent (+ ComplexLogger, ModData и ModSettings, их требует сам AfflictionComponent / required by AfflictionComponent itself); плагин `SmokesAudioOnByEMPEROR.dll` в папке `Plugins` (есть в архиве) / the `SmokesAudioOnByEMPEROR.dll` plugin in `Plugins` (included in the archive) |
| `FoodPackByEMPEROR` | AfflictionComponent, ModData, ComplexLogger, ModSettings, AlcoholMod (+ ModComponent, его требует сам AlcoholMod / required by AlcoholMod itself); с AlcoholMod напитки пьянят / with AlcoholMod drinks make you drunk |
| `FoodBalanceByEMPEROR` | ModSettings |
| `SnacksByEMPEROR` | AfflictionComponent (+ ComplexLogger, ModData и ModSettings, их требует сам AfflictionComponent / required by AfflictionComponent itself) |
| `NoodlesByEMPEROR` | AfflictionComponent (+ ComplexLogger, ModData и ModSettings, их требует сам AfflictionComponent / required by AfflictionComponent itself) |
| `TeaCoffeeByEMPEROR` | AfflictionComponent (+ ComplexLogger, ModData и ModSettings, их требует сам AfflictionComponent / required by AfflictionComponent itself) |
| `ContainerLabelsByEMPEROR` | ModData |
| `MarkersByEMPEROR` | ModSettings |
| остальные / the rest | ничего / nothing |

`TLDCompat258.zip` (папка `UserLibs`, код в `TrainerByEMPEROR/Compat`): прослойка для старых чужих модов (ComplexLogger, FoodPackByTKG,
Personality), которые я починил под игру 2.58+. Моим модам и моему ComplexLogger 1.0.9 не нужна.
`TLDCompat258.zip` (`UserLibs`, source in `TrainerByEMPEROR/Compat`): a shim for older third-party mods (ComplexLogger, FoodPackByTKG,
Personality) I patched for game 2.58+. My mods and my ComplexLogger 1.0.9 don't need it.

Плагин `SmokesAudioOnByEMPEROR` (исходник в `SmokesByEMPEROR/audioon`): игра выключает встроенный звук Unity, а SmokesByEMPEROR играет
свои звуки через него. Плагин перед запуском игры включает его (меняет один байт в `globalgamemanagers`, копию оригинала
оставляет рядом как `globalgamemanagers.smokes_bak`).
The `SmokesAudioOnByEMPEROR` plugin (source in `SmokesByEMPEROR/audioon`): the game switches Unity's own audio off, and SmokesByEMPEROR
plays its sounds through it. Before the game starts the plugin switches it on (one byte in `globalgamemanagers`; the original
is kept next to it as `globalgamemanagers.smokes_bak`).

### Библиотеки / Libraries

В папке `Libraries` и в релизе / in `Libraries` and in the release:
- `ComplexLogger.zip`: ComplexLogger 1.0.10, исправлен для игры 2.58+ и MelonLoader 0.7 (EMPEROR); оригинал The Illusion,
  https://github.com/Arkhorse/Complex-Logger, MIT / fixed for game 2.58+ and MelonLoader 0.7; original by The Illusion, MIT.

ModSettings ([официальный релиз / official release v2.2.6](https://github.com/DigitalzombieTLD/ModSettings/releases/tag/v2.2.6), проверен для TLD 2.61 / tested with TLD 2.61), AfflictionComponent (https://github.com/TLD-Mods/AfflictionComponent), ModData (https://github.com/dommrogers/ModData), ModComponent
(https://github.com/dommrogers/ModComponent) и AlcoholMod (https://github.com/No3371/AlcoholMod, версия 3.0.1 / version 3.0.1)
берите у авторов; лаунчер скачивает их оттуда сам и не трогает библиотеку, поставленную вами вручную /
get them from their authors; the launcher downloads them from there and never replaces a library you installed yourself.

`ModSettings.dll` скачивается непосредственно из официального релиза `v2.2.6`; при ручной установке положите его в `Mods`. Старый `ModSettings.zip` оставлен в релизе только для совместимости со встроенными каталогами старых лаунчеров. /
`ModSettings.dll` is downloaded directly from official release `v2.2.6`; for manual installation, place it in `Mods`. The legacy `ModSettings.zip` remains in the release only for compatibility with older launchers' embedded catalogs.

## Лаунчер / Launcher

`TLDModsLauncher.exe`: выберите моды галочками, он скачает их из релиза и поставит нужные библиотеки и MelonLoader /
tick the mods; it downloads them from the release and installs the libraries and MelonLoader it needs.

- Обновления: при запуске он читает список модов `TLDAssets/catalog.json` отсюда и показывает «есть обновление».
  Updates: on start it reads the mod list `TLDAssets/catalog.json` from here and shows "update available".
- Кнопка «Автообновление: вкл» ставит плагин `Plugins\AutoUpdateByEMPEROR.dll` (код в `TLDAssets/autoupdate`). При каждом
  запуске игры он до загрузки модов сверяется с тем же списком и обновляет моды, поставленные лаунчером, тем же способом
  (с проверкой `SHA256SUMS.txt`). Без интернета игра просто запускается с теми модами, что есть. Выключается той же кнопкой.
  The "Auto update: on" button puts the `Plugins\AutoUpdateByEMPEROR.dll` plugin in (source in `TLDAssets/autoupdate`). Each time
  the game starts, before the mods load, it checks the same list and updates the mods the launcher installed the same way
  (checked against `SHA256SUMS.txt`). Offline the game just starts with the mods it has. The same button turns it off.
- «Удалить» убирает только файлы, которые поставил сам лаунчер; сохранения и настройки остаются. Что он поставил,
  записано в `Mods\EMPERORMods.json`. / "Remove" deletes only the files the launcher installed (listed in
  `Mods\EMPERORMods.json`); saves and settings stay.
- В сеть он ходит только на GitHub (этот репозиторий и страницы авторов библиотек). Картинки и шрифты для окна хранит в
  `%LOCALAPPDATA%\EMPERORMods\ui`. / It only connects to GitHub (this repository and the library authors' pages); the
  window art cache is in `%LOCALAPPDATA%\EMPERORMods\ui`.
- Exe не подписан, поэтому Windows может показать «Система Windows защитила ваш компьютер»: нажмите «Подробнее» →
  «Выполнить в любом случае». Код лаунчера лежит в `TLDAssets`. / The exe is unsigned, so Windows SmartScreen may warn:
  press "More info" → "Run anyway". The launcher's source is in `TLDAssets`.
- Каждый скачанный архив лаунчер сверяет с `SHA256SUMS.txt` из релиза и не ставит файл, который не совпал. /
  Every archive it downloads is checked against `SHA256SUMS.txt` of the release; a file that does not match is not installed.

### Как проверить exe / How to check the exe

`TLDModsLauncher.exe` собирает не автор у себя на ПК, а GitHub на своей чистой машине из открытого кода
этого репозитория ([Build exe](.github/workflows/build-exe.yml), настройки сборки `TLDAssets/TLDModsLauncher.spec`, точные версии
`TLDAssets/requirements-build.txt`). GitHub записывает, из какого коммита и какой сборкой получен файл.
The exe is built not on the author's PC but by GitHub on its own clean machine from the public source here
([Build exe](.github/workflows/build-exe.yml), `TLDAssets/TLDModsLauncher.spec`, exact versions in `TLDAssets/requirements-build.txt`);
GitHub records which commit and which run produced each file.

1. Контрольная сумма / checksum: PowerShell `Get-FileHash TLDModsLauncher.exe` → сравните с `SHA256SUMS.txt` в релизе / compare with `SHA256SUMS.txt` in the release.
2. Происхождение / provenance: `gh attestation verify TLDModsLauncher.exe --repo Saderto/TLDCoop` (GitHub CLI) — должно
   ответить, что файл собран в этом репозитории / must say the file was built in this repository.
3. Антивирусы / antivirus: https://www.virustotal.com — загрузите файл или вставьте его SHA-256 / upload the file or paste its SHA-256.
   Отчёт для лаунчера 1.0.7 / report for launcher 1.0.7:
   https://www.virustotal.com/gui/file/7e3d96ea74e97acec20ca5a3b44159d593c6bee5277f16cc5937cef765e6d6c9
4. Без лаунчера / without the launcher: всё ставится и вручную, см. «Установка» ниже / everything can be installed by hand, see "Install" below.

## Установка / Install

1. MelonLoader 0.7.2 в папке игры (https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2, `MelonLoader.x64.zip`), 0.7.3 тоже подходит /
   MelonLoader 0.7.2 in the game folder (0.7.3 works too).
2. Распакуйте нужные архивы из Releases в папку игры (в них папка `Mods`) / Extract the archives you want from Releases into the game folder (they contain `Mods`).

## Сборка / Build

Моды: .NET 6 SDK, `dotnet build -c Release -p:RefsDir=<папка со сборками игры>` в папке `src` мода. В `RefsDir` нужны
сборки, которые MelonLoader создаёт у вас в `MelonLoader/Il2CppAssemblies` и `MelonLoader/net6`. Они здесь не лежат.
Mods: .NET 6 SDK, `dotnet build -c Release -p:RefsDir=<folder with the game assemblies>` in the mod's `src`. `RefsDir`
needs the assemblies MelonLoader generates in your `MelonLoader/Il2CppAssemblies` and `MelonLoader/net6`; they are not included.

Лаунчер / the launcher: Python 3.13, в папке `TLDAssets` / in `TLDAssets`:
`pip install -r requirements-build.txt`, затем / then `pyinstaller TLDModsLauncher.spec`
(без exe / without an exe: `python launcher.py`).

## Лицензия / License

Код модов: MIT (файл `LICENSE`), автор EMPEROR. Игра и всё, что из неё взято, к лицензии не относятся.
Mod code: MIT (`LICENSE`), by EMPEROR. The game and anything derived from it are not covered.

## Благодарности / Credits

- Звуки SmokesByEMPEROR: Freesound (CC0), список в `CREDITS.txt` мода / SmokesByEMPEROR sounds: Freesound (CC0), see the mod's `CREDITS.txt`.
- Гравировки зажигалок нарисованы по иконкам game-icons.net (CC BY 3.0) / Lighter engravings drawn from game-icons.net icons (CC BY 3.0).
- The Long Dark © Hinterland Studio. Моды не связаны с Hinterland / These mods are not affiliated with Hinterland.
