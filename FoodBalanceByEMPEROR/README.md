# FoodBalanceByEMPEROR

Баланс еды для The Long Dark. Ползунки в настройках: сколько еды разных модов лежит на картах и в контейнерах.

Food balance for The Long Dark. Settings sliders: how much food of each food mod spawns on maps and in containers.

![Настройки Food Balance / Food Balance settings](screenshot.jpg)

Версия пакета / Package version: **1.0.8** (DLL 1.0.7). Игра 2.60, проверка API и таблицы спавна на 2.61 пройдена / Game 2.60; API and spawn-table checks passed on 2.61. MelonLoader 0.7.2 (0.7.3 тоже подходит / works too).

1.0.8: удалены 35 некорректных записей из `food_sources.json`; сохранены все 189 защищённых записей. DLL без изменений. Реальный спавн на 2.61 ещё требует дополнительной игровой проверки. / Removed 35 invalid entries from `food_sources.json`; all 189 protected entries preserved. DLL unchanged. In-game spawning on 2.61 still needs additional testing.

## Ползунки / Sliders

- «Overall»: вся еда сразу. / All food at once.
- «Food Pack by TKG», «Foods by Calorie Waltz», «Retro Food», «Autumn Comforts»: паки еды других авторов, если они стоят. /
  Food packs by other authors, when installed.
- «Food Pack by EMPEROR»: мой [FoodPackByEMPEROR](../FoodPackByEMPEROR). / My food pack.
- «Drinks by EMPEROR», «Snacks by EMPEROR», «Noodles by EMPEROR», «Tea & Coffee by EMPEROR», «Smokes by EMPEROR»: находки моих
  модов на напитки, снеки, лапшу, чай и кофе, табак (у табака только в контейнерах). / Finds of my drinks, snacks, noodles,
  tea and coffee and smokes mods (smokes: in containers only).
- «In containers», «On maps»: еда самой игры. / The game's own food.

100 = как без мода, 0 = нет совсем, 200 = примерно вдвое больше. / 100 = as without the mod, 0 = none, 200 = about twice as much.

## Скачать и установить / Download and install

**Проще всего:** лаунчер [TLDModsLauncher.exe](https://github.com/Saderto/TLDCoop/releases/latest/download/TLDModsLauncher.exe). Отметьте **Баланс еды** и нажмите «Установить / обновить»: он сам
поставит MelonLoader, нужные библиотеки и будет обновлять мод.

**Вручную:** скачайте архив [FoodBalanceByEMPEROR-1.0.8.zip](https://github.com/Saderto/TLDCoop/releases/download/v1.0/FoodBalanceByEMPEROR-1.0.8.zip) и распакуйте его в папку игры `TheLongDark` с заменой файлов.

**Easiest:** the launcher [TLDModsLauncher.exe](https://github.com/Saderto/TLDCoop/releases/latest/download/TLDModsLauncher.exe). Tick **Food balance** and press "Install / update": it sets up
MelonLoader and the libraries needed, and keeps the mod updated.

**By hand:** download [FoodBalanceByEMPEROR-1.0.8.zip](https://github.com/Saderto/TLDCoop/releases/download/v1.0/FoodBalanceByEMPEROR-1.0.8.zip) and unpack it into the game folder `TheLongDark`, replacing files.

## Что нужно / Needs

- ModSettings.
- ModSettings.

## Вопросы и баги / Questions and bugs

Discord: https://discord.gg/ezT7PRZmuS (раздел / category «🧩 Mods / Моды»).

## Сборка / Build

`src/` собирается как остальные моды репозитория (net6.0, MelonLoader, ссылки на игру).
`src/` builds like the other mods of the repo (net6.0, MelonLoader, game refs).
