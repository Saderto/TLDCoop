# JellyfishByEMPEROR

Медузы северного моря для The Long Dark: живой декор для дома. Медузу не поймать на крючок, но иногда она всплывает в
новой лунке на морском льду. Её можно зачерпнуть банкой и держать в банке или в аквариуме: там она плавает и светится.
Ни еды, ни наживки, ни выгоды от неё нет, это просто красивая вещь.

Jellyfish of the northern sea for The Long Dark: living decoration for your base. A jellyfish never takes the hook, but sometimes
one floats up in a freshly cut hole on sea ice. Scoop it up with a jar and keep it in the jar or in an aquarium, where it swims
and glows. It gives no food, bait or other benefit: it is just a beautiful thing.

![Медузы в банках и в аквариуме / Jellyfish in jars and an aquarium](preview.jpg)

![Аквариум и банки с медузами в игре / The aquarium and jellyfish jars in the game](screenshot.jpg)

## Версия 0.2.16 / Version 0.2.16

- Исправлено повторное появление пустых банок при загрузке локаций и в красных ящиках забытых вещей. Теперь банка может появиться только при первом обыске подходящего обычного контейнера; шанс не изменён (около 2,7%, на побережье 6,7%). Уже найденные банки и сохранения остаются нетронутыми.
- Исправлена совместимость с The Long Dark 2.61. Проверено в игре.

- Fixed repeated empty-jar spawning during scene loading and in red lost-and-found boxes. A jar can now spawn only on the first search of an eligible normal container; chances are unchanged (about 2.7%, 6.7% on the coast). Existing jars and saves are left intact.
- Fixed compatibility with The Long Dark 2.61. Tested in-game.

[Скачать / Download 0.2.16](https://github.com/Saderto/TLDCoop/releases/download/v1.0/JellyfishByEMPEROR-0.2.16.zip) · [0.2.15 (TLD 2.60)](https://github.com/Saderto/TLDCoop/releases/download/v1.0/JellyfishByEMPEROR.zip)

## Как поймать / How to catch one

- Только на морском льду: Coastal Highway, Desolation Point, Bleak Inlet, Forsaken Airfield. В озёрах и реках медуз нет.
- В новой лунке медуза всплывает с шансом 30% и держится 3–7 секунд. Внизу экрана окно: «Зачерпнуть банкой» (1, нужна пустая
  банка в рюкзаке) или «Отпустить» (2).
- Чтобы зачерпнуть, надо нажать показанные клавиши W A S D по порядку и вовремя. У обычной медузы их 3, у самой редкой 7 и времени
  меньше. Ошибся или не успел: медуза уходит на дно.
- Ночью бывает редкая шлемовидная медуза.
- Пустые банки лежат в контейнерах (около 2,7%, на побережье 6,7%).

- Only on sea ice: Coastal Highway, Desolation Point, Bleak Inlet, Forsaken Airfield. Lakes and rivers have none.
- A new hole gets a jellyfish with a 30% chance; it stays for 3–7 seconds. A panel at the bottom of the screen offers
  "Scoop with a jar" (1, needs an empty jar in the pack) or "Let go" (2).
- To scoop it up, press the shown W A S D keys in order and in time: 3 keys for a common jellyfish, 7 and less time for the
  rarest. A wrong key or too slow, and the jellyfish sinks.
- At night a rare helmet jellyfish can come up.
- Empty jars are found in containers (about 2.7%, 6.7% on the coast).

## Банка и аквариум / Jar and aquarium

- Банку с медузой ставят из рюкзака кнопкой «Поставить». Медуза плавает, ночью и в помещении светится (светятся до 6 ближайших).
- Аквариум делается на верстаке: 4 пустые банки, 8 металлолома, 4 старые доски, 8 часов. В нём до 3 медуз; переливают из банки
  и забирают обратно банкой в окне аквариума. Забрать или сдвинуть аквариум можно только пустым.
- Ниже −5° вода замерзает, и медуза теряет состояние: с полного погибает за 90 игровых минут. В тепле (выше +2°) восстанавливается,
  в рюкзаке ей всего на 2° теплее, чем вокруг тебя, костры и печи рядом греют. Погибшая медуза пропадает, банка остаётся пустой.
- Что плавает в аквариумах, хранится по мирам в `Mods/JellyfishByEMPEROR/saves`.

- Place a jar with a jellyfish from the pack with "Place". The jellyfish swims and glows at night and indoors (the 6 nearest glow).
- The aquarium is made at a workbench: 4 empty jars, 8 scrap metal, 4 reclaimed wood, 8 hours. It holds up to 3 jellyfish;
  pour them in from a jar and take them back with an empty jar in the aquarium window. Only an empty aquarium can be picked up or moved.
- Below −5° the water freezes and the jellyfish loses condition: from full it dies in 90 game minutes. In warmth (above +2°) it
  recovers; in the pack it is only 2° warmer than the air around you, and nearby fires and stoves count. A dead jellyfish disappears and the jar is left empty.
- What swims in which aquarium is saved per world in `Mods/JellyfishByEMPEROR/saves`.

Шесть видов, 20 окрасов, у каждого своя иконка / Six species, 20 colourings, each with its own icon: ушастая аурелия / moon
jellyfish, львиная грива / lion's mane, северная морская крапива / sea nettle, хрустальная медуза / crystal jelly, морской крыжовник /
comb jelly, шлемовидная медуза / helmet jellyfish (только ночью / night only).

## Настройки / Settings

`UserData/MelonPreferences.cfg`, раздел / section `[JellyfishByEMPEROR]`:

| Настройка / Setting | По умолчанию / Default | Что делает / What it does |
|---|---|---|
| `Chance` | 30 | Шанс медузы в новой лунке на море, % / Chance of a jellyfish in a new sea hole, % |
| `AnyWater` | false | Медузы и в озёрах / Jellyfish in lakes too |
| `DebugLog` | true | Подробный лог / Detailed log |
| `TestKeys` | false | Тест: Ctrl+Shift+F8 банки и медузы в рюкзак, Ctrl+Shift+F9 медуза перед тобой / Test: Ctrl+Shift+F8 jars and jellyfish into the pack, Ctrl+Shift+F9 a jellyfish in front of you |

Консоль разработчика / developer console: `add jf_jar`, `add jf_aquarium`, `add jf_jelly_lionsmane_amber`.

## Файлы / Files

`Mods/JellyfishByEMPEROR.dll` и папка / and the folder `Mods/JellyfishByEMPEROR` (`meshes`, `textures`, `icons`; `saves` создаётся игрой / is created during gameplay).
Все модели и текстуры сделаны с нуля кодом (`tools/models.py`, `tools/render.py`), из игры ничего не взято. Тексты на русском и английском.
All models and textures are made from scratch by code (`tools/models.py`, `tools/render.py`); nothing is taken from the game. Russian and English texts.
