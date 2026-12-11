# CREDITS — использованные файлы оригинала

Эта сборка использует файлы самой игры Timber and Stone (Early Access Beta v1.71)
с собственного компьютера владельца. Все файлы взяты из папки
`/home/ma39ks/Загрузки/t/game/` (копия игры, установленная владельцем).

## Исходный код (рассеанблированный C# оригинала)
- `/home/ma39ks/Загрузки/t/game/decompiled/csharp/Assembly-CSharp/` → `app/Assets/Scripts/Assembly-CSharp/`
  — весь игровой код: мир, chunk-менеджер, сущности, ИИ, крафт, интерфейс, сохранение.
- `/home/ma39ks/Загрузки/t/game/decompiled/csharp/CoherentNoise/` → `app/Assets/Scripts/CoherentNoise/`
  — библиотека шума для генерации мира.

## Сцена и ассеты (экспорт Unity-ассетов оригинала)
- `/home/ma39ks/Загрузки/t/game/decompiled/assets/rip/ExportedProject/Assets/0.7.unity` → `app/Assets/Scenes/0.7.unity`
  — главная сцена игры.
- Там же: `AnimationClip/`, `AudioClip/`, `Font/`, `Material/`, `Mesh/`, `MonoBehaviour/`, `Prefab/`, `Shader/`, `Texture2D/` → одноимённые папки `app/Assets/`.
- `/home/ma39ks/Загрузки/t/game/tiles/` (и `extracted/Timber and Stone/tiles/`) → `app/Assets/tiles/` — тайлы игры.
- `/home/ma39ks/Загрузки/t/game/extracted/Timber and Stone/tiles/` → `app/Tiles/` — те же тайлы без
  мусора (.import/Thumbs.db); при сборке копируются в `Build/tiles/`, потому что оригинал читает их
  с диска относительно рабочего каталога (`TextureManager.path = "tiles"`).

## Добавленный код (НЕ оригинал, написан для этой сборки)
- `app/Assets/Scripts/Compat/CraftDriver.cs` — режимы `--screenshot` и `--self-test`.
- `app/Assets/Editor/CraftBuild.cs` — скрипт сборки билда и починка ссылок на шрифты.
- `app/Packages/manifest.json`, `app/ProjectSettings/` — настройки проекта Unity 6 (оригинал был под Unity 4.x/5.x).

## Служебные компоненты сборки (НЕ файлы игры)
- `app/compat-lib/` → `app/Build/compat/lib/` — рантайм системных библиотек glibc 2.43
  (Debian, лицензия LGPL) с компьютера сборки. Нужен, потому что игрок Unity 6000.6
  требует glibc >= 2.34 (Ubuntu 22.04+), а на старых системах (например Ubuntu 20.04)
  его системных библиотек не хватает; лаунчер `Game` при запуске на старой системе
  стартует игрока через этот bundled-рантайм. На новых системах он не используется.
- `app/Build/Game.so` (создаётся лаунчером при первом запуске на старой системе) —
  копия bundled-загрузчика `ld-linux-x86-64.so.2`; имя `Game.so` выбрано потому, что
  игрок Unity ищет папку данных как `<каталог запускаемого файла>/<имя без расширения>_Data`.

## Минимальные compatibility-правки под Unity 6 (в рассекреченном коде)
- `Timber_and_Stone.Event/EventInvoker.cs` — старый mono связывал instance-методы как open-instance
  делегаты через `CreateDelegate(null, ...)`; Unity 6-монo отказывает, поэтому все обработчики
  событий молча не регистрировались (поселенцы не попадали в отряд, ложный "Game Over").
  Делегат теперь строится expression-деревом — то же поведение, современный runtime.
- `Timber_and_Stone.Event/EventExecutor.cs` — guard в catch-блоке: GUIManager может ещё не
  существовать при регистрации событий (иной порядок инициализации в Unity 6); оригинал писал
  ошибку в GUI, теперь ошибка просто пропускается, если GUI ещё нет.
- Ссылки на шрифты в сцене `0.7.unity` переведены с битых 4.x-ассетов на те же TTF-шрифты
  (`Assets/Font/*.ttf`) автоматически при сборке (FixFonts).
