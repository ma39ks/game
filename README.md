This build contains the original game's own files, for the private use of the person who owns the game, on their own computer. It must not be shared or published.

# Timber and Stone — модифицируемый исходный код

Полный исходный код игры (рассеанблированный C# + все её ассеты: сцены,
модели, текстуры, звуки, анимации, шрифты) в проекте Unity 6, готовый к
изменениям. Правила и числа игры — в `MECHANICS.md` и `mechanics.json`;
источники ассетов — в `CREDITS.md`.

## Как запустить игру
- **Windows:** скопируйте папку `Build.Windows` на любой компьютер с Windows 10/11
  и запустите файл `Game.exe` двойным щелчком. Ничего устанавливать не нужно.
  Также лежит архивом: `TimberAndStone-win.zip` (распаковать, запустить `Game.exe`).
- **Linux (этот компьютер):** запустите `app/Build/Game` (или `Game.x86_64`) —
  двойным щелчком в файловом менеджере или из терминала: `app/Build/Game`.
- **Linux (машина 141, Ubuntu 20.04):** скопируйте туда папку `Build` целиком и
  запустите `./Game`. Unity 6 требует более новые системные библиотеки, чем есть
  на 141, поэтому рядом с игрой лежит папка `compat` с новыми системными
  библиотеками: лаунчер `Game` сам замечает старую систему и запускает игру
  через них. Вручную ничего делать не нужно.
- **Из Craft Anything:** кнопка запуска игры (она запускает `app/Build/Game.x86_64`).
- Папку `Build` (и `Build.Windows`) можно переносить на другие компьютеры ЦЕЛИКОМ:
  внутри лежат и сама игра, и её данные (`Game_Data`, `tiles`, `saves`, `compat`).

## Режимы запуска
- `--screenshot <файл.png>` — рисует кадр без перехвата фокуса и сохраняет картинку.
- `--self-test <файл.json>` — самопроверка: движение / действие / интерфейс.
- `--full-test <файл.json>` — полный тур: все подсистемы плюс загрузка сейва
  через меню «Load Game» главного меню (14 шагов).
  Отладочные режимы (--screenshot / --self-test) открывают окно на 4-й рабочей
  области, чтобы не мешать работе; обычный запуск игры — на текущей.

## Сборка
- Редактор: `/home/ma39ks/Unity/Hub/Editor/6000.6.12f1/Editor/Unity`, проект: `app/`
- Linux-билд: `Unity -batchmode -quit -nographics -projectPath app -executeMethod CraftBuild.Build -logFile app/Logs/build.log`
- Windows-билд: то же, но `-executeMethod CraftBuild.BuildWindows` (оба сразу: `CraftBuild.BuildAll`)

## Правила деплоя (после каждой правки)
1. Пересобрать ОБА игрока из одного состояния исходников: `CraftBuild.BuildAll`
   (Linux → `Build/`, Windows → `Build.Windows/`). Не оставлять одну платформу
   собранной из старого кода — именно это поймано 10.12: Windows-билд отстал на
   сутки от правок Linux-билда.
2. Проверить Linux-сборку: `--self-test` (move/act/hud) и `--screenshot`;
   платформа прогоняет то же самое после каждого хода (rebuild-check).
3. Обновить архив для распространения: `zip -r TimberAndStone-win.zip Build.Windows`.
4. Правку считать «отправленной», только когда оба игрока и архив собраны из
   одного и того же кода; иначе — пересобрать ещё раз.

## Как модифицировать
- Весь игровой код: `app/Assets/Scripts/Assembly-CSharp/` (мир, сущности, ИИ, крафт, UI).
- Числа игры собраны в `MECHANICS.md` со ссылками на файлы и строки исходников.
- Ассеты оригинала лежат в одноимённых папках `app/Assets/` (Texture2D, Mesh, AudioClip и т.д.).
