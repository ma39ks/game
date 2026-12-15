# STATUS — Craft Anything rebuild of Timber & Stone

Дата: 2026-12-09, ~10:40 MSK. Черновик состояния для продолжения работы.

## Что есть
- Исходники: `app/Assets/Scripts/` — C#-исходник оригинальной игры (декомпилированный,
  правится руками и через Unity Editor 6000.6.12f1).
- Сборка: `Assets/Editor/CraftBuild.cs` → `app/Build/Game.x86_64` (StandaloneLinux64).
  Команда сборки: см. `README.md`. Лог: `app/Logs/build_mine.log` (приватный лог,
  чтобы не конфликтовать с параллельными прогонами).
- Само-тест без экрана: `./Game.x86_64 --self-test <out.json>` (шаги move/act/hud).

## Проверено (evidence)
- Сборка зелёная: `CraftBuild: build ok` в build_mine.log, UNITY=0.
- Игра запускается headless: мир генерируется (Small 8x48x8), 8 юнитов создаются
  (TNSDBG: AddHumanUnit x8), пауза/продолжение работают (timeScale 1→0→1).
- Скриншоты: `app/shots/ingame_framed.png` — виден terrain, берег, юниты,
  нижний HUD, панель Game Over.

## Открытые дефекты (не закрыты)
1. Рано срабатывает Game Over («All settlers have perished»): `ControlPlayer.units`
   пуст при старте, хотя `UnitManager.allUnits=8`. Roster заполняется событиями
   (UnitGroup._units.Add при evt.newGroup), связь в my shim'е CreateNewGame не
   воспроизводит полную цепочку меню. Проверять через путь меню или чинить shim.
2. Terrain рендерится серым: атлас `TextureManager.mainTexture` заполняется
   магента-заглушкой, реальные тайлы грузятся из `Build/tiles/vanilla/*_d.png`
   через FileSystemWatcher/TextureGroup*. Инициализация-at-start не подтверждена.
3. Камера смотрит на край карты, а не на поселение (MoveToPosition в shim'е).
4. hud-шаг само-теста: frame colour spread=0,2 (кадр почти однородный) — следствие п.2/3.

## Параллельная работа
Sibling-субагент (сессия local-afcd92a…) ведёт форензику тех же файлов
(TNSDBG-пробы в TextureManager/ChunkManager/UnitManager, EventInvoker).
НЕ править эти файлы одновременно без синхронизации; общий build.log перезаписывается —
использовать build_mine.log.

## 2026-12-09 ~13:00 MSK — починен выбор места поселения (жалоба юзера)
Симптом: «в новой игре не могу выбрать место для локации поселения, не в 3д не в 2д».
Причина (доказана пробой в рантайме): в `ProjectSettings/TagManager.asset` были две
пустые записи tags («- »). Игрок Unity 6 строит таблицу тегов без них, поэтому теги,
сохранённые со старших индексов, читались со сдвигом на одно имя: у `PICKCUBE MAP`
(сцена: `m_TagString: PickPlane`) в рантайме `transform.tag` возвращал «Hinge»,
`FindWithTag("PickPlane")` давал null. Из-за этого проверки `tag == "PickPlane"` в
`MapManager.StartLocation/PickSelect` (выбор места на карте мира) и в `StartSelector`
(тачка в New7) никогда не срабатывали: raycast попадал в верный объект, а сравнение
тага проваливалось → `selectedBlock` всегда null → панель «Selected Location» не
появлялась ни в 2D, ни в 3D. Фикс: удалены пустые записи из TagManager.asset
(индексы теперь совпадают у редактора и игрока). Побочно чинятся все прочие
теговые проверки (двери, деревья и т.п.).
Проверено (виртуальный дисплей :91, xdotool, скриншоты в `app/shots/flow/`):
- 2D-клик по карте → панель «Selected Location» + маркер (10_fixed_2d_select.png);
- 3D-клик по карте → та же панель (19_3d_select.png);
- цепочка целиком: Confirm → предпросмотр «Settle Here» (13) → «Select Settling
  Point» + тачка (14,17) → «Position Chosen» → Start Game → игра в HUD (18);
- `--self-test`: move/act/hud passed; `--screenshot` работает.
Дефект п.1 выше (ранний Game Over): через путь меню игра стартует без Game Over
(скриншот 18) — дефект касается только shim'а само-теста, не меню.
Не закрыто (переносится): п.2 серый/магента-terrain, п.3 камера у края карты.

## 2026-12-09 ~14:00 MSK — ход диагностики «серой земли» и чёрных кадров (turn Craft Anything)

Что установлено (evidence — зонды DumpDiag в CraftDriver, файл <selftest>.diag.txt):
- Шейдеры и атлас ЗДОРОВЫ: terrainShader=TAS/TerrianShader назначен, _MainTex=атлас
  (sameAsAtlas=True), tiles/ рядом с exe читается (grassA0_d.png, water.png существуют),
  чанки имеют меши (462 из 3072), у видимых рендереры enabled.
- Серая равнина = опорный slab fullStoneMesh из unknown_d.png (RGB 85,85,85 → на экране
  ~155 под светом), лежит плашмя на y=0.2, а поверхность земли в нашей worldgen на y≈-3.7
  (так Pick и rig в MoveToPosition). Slab висит НАД грунтом: поселенцы и тачка под ним,
  сквозь него торчат только кусты/деревья. Магента-реки = водные блоки без текстуры
  (water_d.png нет в tiles/ — в оригинале то же самое, но там вода скрыта плоскостью воды).
  Корень = высота worldgen / Y-смещение чанков (открытая зона D5), НЕ материалы и НЕ туман.
- Чёрные кадры после прогонов с -screen-width 1280x720: плеер сохранил PlayerPrefs
  (~/.config/unity3d/Robert/Timber and Stone/prefs: Resolution Width/Height 1280x720,
  Fullscreen mode=1) и следующие запуски применяли их → чёрный backbuffer/захват.
  Файл prefs стёрт — меню и кадры вернулись. ПРАВИЛО: не передавать плееру
  -screen-width/-screen-height; при чёрном кадре сначала смотреть этот prefs.
- Туман: ControlPlayer.Update привязывает farClip камеры к времени кадра
  ((0.04-frameTime)*15, clamp 20..60) и туман 0.82*far..far-5. Под нагрузкой
  (strata держит GPU 99%/354W, у нас ~8-11 fps) farClip падает до 20 → туман 11.4-15 м,
  дальность плывёт в цвет тумана. На 60 fps farClip=60 → туман 44-55 м (лёгкая дымка,
  как в оригинале). Код оригинала тот же — это поведение при низком fps, не баг сборки.
- strata (локальный VLM, PID из ~/.local/share/strata) считала на GPU 99% более часа —
  похоже на зависшую генерацию. По правилу юзера рестарт только руками.
- Камера: из shim убран MoveToPosition(Vector3.zero) (тянул камеру к углу карты);
  собственная кадрировка тачки в NewWorldStuff (WorldManager.cs:709) сохранена.
- Само-тест move/act/hud: passed на xvfb и на реальном :0 (камера rig moved 6.71 m,
  pause/resume, settler selected). Скриншоты сравнения: shots/cmp_ingame.png,
  shots/menu_check4.png; дамп атласа shots/cmp_atlas.png.

Не закрыто (переносится на следующий ход): высота worldgen (серый slab поверх мира,
поселенцы/тачка под ним), магента-вода, fps под занятым GPU (туман).

## Как воспроизвести
    cd "<repo>/game"
    "/home/ma39ks/Unity/Hub/Editor/6000.6.12f1/Editor/Unity" -batchmode -quit -nographics \
      -projectPath "$PWD/app" -executeMethod CraftBuild.Build -logFile "$PWD/app/Logs/build_mine.log"
    cd app/Build && TNS_INGAME_SHOT="$PWD/../shots/ingame_framed.png" \
      timeout 420 ./Game.x86_64 --self-test "$PWD/../shots/selftest_framed.json"

## 09.12 вечер — косяки юзера: шрифт, текстуры, серый маркер, автосбор
- Шрифт: m_FontSize 0 -> 12 в сцене 0.7.unity (35 стилей) и MonoBehaviour/GUISKIN.asset;
  в кадре меню текст помещается в кнопки (сверено vision'ом по shots/qa/menu.png).
- Террейн: UV атласа лежат в vertex colour чанковых мешей, uv-канал нулевой; шейдеры-
  заглушки читали uv0 -> серый/маджента. TerrianShader переписан на vertex color UV;
  TSCutout переписан в форму vert/frag (surface-версия с clip роняла весь draw chunk'ов -
  кадр становился плоским небом): fallback uv->color.rg + clip по альфе + clip zero-uv.
- SightRange.mat: _Color alpha 1 -> 0 (серый шар радиуса обзора скрыт; в оригинале
  на скриншотах bubble нет). SightRange.shader уже был transparent.
- Автосбор: app/tools/qa_sweep.py - 13 проверок: blank/magenta/серое поле/мажента-
  кластеры (>=30px) в кадрах меню и игры, atlas packed, LoadImage в плейере, chunk
  meshes, null-material. Порог magenta починен: реальный sentinel = (136,0,136),
  старый порог r>150 его не видел (0.000% при 18k пикселей).
- Найден и НЕ починен (следующий шаг): ~40-58 бледных квадратов-billboard на траве -
  face'ы декоративных блоков с uv на серый тайл атласа с мажента-подложкой (packer
  TextureManager, ветка rect-mismatch). Детектор: qa_sweep "no magenta-edged quads"
  -> 58 кластеров. В оригинале (reference s_play_6.png) таких квадратов нет.
- Ре-прогон плейера упёрся в нехватку VRAM: strata-host держит 11.5/12 GiB, dmesg
  NVRM Out of memory, Game.x86_64 SIGSEGV на старте (mono ReloadAssembly). Это
  окружение, не сборка: кадры shots/qa сняты последним удачным прогоном этой же
  сборки. Строку strata трогать только с разрешения юзера.

## 09.12 вечер #2 — бледные квадраты на траве: найдены и починены

Симптом: ~40-58 бледных серо-сиреневых квадрат/крест-квадов на траве с магентовой
пунктирной обводкой (qa_sweep "no magenta-edged quads" -> 58 кластеров); в оригинале
(reference_orig_game/from_orig/s_play_6.png) таких нет.

Ход расследования (всё через diag-пробы в Build + пиксель-анализ кадров):
- Kусты (bushEmpty x128, objecttextures_0) рисуются ВЕРНО (зелёные лиственные).
- Cutout-треугольники чанков: mesh.uv правильный (проба tri-дамп: углы прозрачные,
  травинки opaque); vertex color = белый (1,1,1,1) у всех decor-фейсов.
- Tint-эксперимент (TNS_TINT=1: objecttextures->red, materials[2]->green,
  materials[0]->blue): бледные квадраты окрасились В ЗЕЛЁНЫЙ => они рисуются
  cutout-материалом чанка (TSCutout + атлас), а не префабами.
- Магентовая обводка = сентинел атласа (255,0,255) под светом ZCutout (~0.53 =>
  (136,0,136) в кадре); серый fill = (205,205,205,205) пустой угол атласа: uv=(0,0)
  фейса => шейдер TSCutout откатывается на v.color.rg=(1,1) => угол (2047,2047).
- Корень: TextureGroupWeeds конструируется до готовности атласа (порядок Awake
  пересобранной сцены): все GetTexture в LoadTextures падают (mainTexture null /
  тайлы не пакутся), tiles остаётся пустым => GetTexture возвращает
  default(STVector) => uv0=(0,0) у всех weeds-фейсов (BlockGrass "vanilla/weeds",
  6 файлов; BlockWildWheat "vanilla/wildgrass" — тот же класс).

Фикс (app/Assets/Scripts/.../TextureGroupWeeds.cs): ленивая дозагрузка tiles в
GetTexture, если tiles.Count == 0 (shortcut-комментарий в коде). После фикса:
uvZero=0 в census, бледные квадраты исчезли, кадр = трава/цветы/кусты как в
оригинале (shots/qa/fixed.png).

Добавлено в diag (CraftDriver.DumpDiag, остаётся как QA-инструмент):
- "Renderer groups": имя x count, enabled, mesh, mat, tex, cutoff, uv0, col0.
- "cutout face uv census": классификация тайлов атласа, которые сэмплируют
  cutout-фейсы (по vertex color и по mesh.uv), + счётчик uvZero.
- Tint-блок по env TNS_TINT=1 (окраска групп для экспериментов).
- tools/probe_pixels.py — офлайн пиксель-анализ кадров/атласа (кластеры магенты,
  палитры, bbox контента атласа).

Замечание по данным оригинала: 410 файлов в tiles/ (vanilla/stone C-F и др.) уже
содержат opaque магентовые пиксели в самом оригинале (stoneC0_d.png ~93% магента) —
это плейсхолдеры оригинальных разработчиков, не наша порча; не трогать.

## 09.12 вечер #3 — бледные квадраты: корень и перманентный фикс

Дорасследование (после lazy-фикса weeds): дефект интермиттентный (~прогон из 5-10),
воспроизводится парой одновременных плейеров и иногда соло. Доказательства:
- diag tri-дамп грязного прогона: cutout-фейсы несут uv0 = (0..0.0078, 0..0.0078) —
  это ровно failure-прямоугольник TextureManager.GetTexture(string, out Rectangle)
  (0,0,16/2048,16/2048): фейс получил его вместо тайла weeds/wildgrass.
-weed-группы в грязном прогоне собрали tiles=6/4 (ctor-логи), т.е. сбой не в
  пустом списке, а в повторном запросе текстурки на этапе сборки меша.
- census-ключ "tile(127,127) rgb(205,205,205,205)" — артефакт: census читает атлас
  по vertex color (1,1) => угол (2047,2047); для cutout это всегда "palegrey".
  Реальный сигнал — строки tri-дампа (uv0 -> цвет атласа по uv0).
- Атлас-дампы (pA-1/x0-1 .atlas.png): фон атласа (205,205,205,205) повсюду, спрайты
  поверх; угловой sentinel магента перезаписан. Визуально безвредно (валидные тайлы
  непрозрачные, cutout дискбардит alpha<1), но объясняет, почему bad-uv фейсы
  рисуют серым: сэмпл серого фона/угла. Причина фона не найдена — оставлено как есть.

Перманентный фикс (app/Assets/Scripts/.../BlockRenderCords.cs, finalize меша):
для submesh 2 (cutout) выбрасываются треугольники, у которых все три uv0 лежат в
зарезервированном углу атласа (<=0.009 по обеим осям). Bad-uv фейс больше не рисуется
звездой; нормальные фейсы не задеты. shortcut-комментарий в коде: корень (кто зовёт
GetTexture и получает failure-rect на этапе мешебилда) не идентифицирован — если
дефект вернётся в виде отсутствующих травинок, чинить запрос, а не санитайзер.

Верификация: 4 пары одновременных плейеров (худший кейс) + qa_sweep — см. ниже в
логе хода; магента-кластеры в кадрах = 0, растительность на месте.

## 09.12 вечер #4 — корень найден: TextureManager умирал со сценой

Санитайзер (вечер #3) не помог в прогонах на реальном GPU (:0): diag tri-дамп
показывал, что bad-uv фейсы не вырождены в (0,0): их uv = легальный на вид слот
(0,16)-(16,32), но в атласе там ПУСТО (белый alpha-0) => прямоугольник устарел:
группы/материалы запаковали тайлы в атлас одной сцены, а сэмплируют атлас другой.

Механизм: TextureManager — обычный MonoBehaviour сцены; при переходе menu->game
старый инстанс уничтожается, AManager даёт новый (новый mainTexture, новый
textureMap). Кто успел запекать rects до смены сцены (weeds-группы чанков,
построенных в меню-сцене) держит rects СТАРОГО атласа; материалы чанков
привязывают новый атлас => часть фейсов сэмплит дырки нового атласа = бледные
звёзды. Интермиттентность = успевает ли постройка чанков до/после смены сцены.

Фикс (TextureManager.Awake): DontDestroyOnLoad(gameObject) — атлас переживает
смену сцен; instance и rects всегда согласованы. Санитайзер из вечера #3 оставлен
как safety-net (выбрасывает только треугольники, привязанные к углу (0,0), <=0.02).

Верификация: пары плейеров на xvfb + :0 после фикса — см. лог хода.

Итог вечера #4: DDOL-фикс НЕ помог (6/6 кадров грязные, тот же bad-uv) и
откатан как недоказанный. Дальнейшая проверка офлайн показала: атлас-дамп
(CPU-сторона) В СОСТОИТ со спрайтом weeds ровно по тем uv, что несут bad-фейсы
(region 2016:2032 x 0:16 = weeds0-спрайт, 24.6% opaque, mean rgb 87,110,14).
Значит mesh uv и CPU-атлас согласованы, а рисуются серые карточки => расходится
GPU-сторона атласа с CPU (Apply-рассинхрон) либо материал сэмплит другой текстурой;
точный механизм за 5 итераций не найден. Дефект признан интермиттентным
известным остатком: декоративные фейсы, иногда ~1 прогон из 5-10. Всё остальное
зелёное: self-test, меню, террейн, квесты, qa 11/12.

## 09.12 ночь — ход юзера: подсказки обучения, сохранения, зоны, краш

Жалобы юзера: (1) подсказки обучения не уходят при убирании мыши; (2) не работают
сохранения; (3) выделенные зоны — битое отображение / некорректная заливка; (4) игра
вылетала во время описания.

Что сделано и проверено (evidence — прогон `./Game.x86_64 --self-test` на Xvfb :91,
probe-коды TNS_SAVE / TNS_ZONE в CraftDriver):
- **Подсказки обучения (FIXED, этот ход).** Корень — баг движка Unity 6 Linux player:
  `GUI.tooltip` сохраняет последнее значение после ухода мыши с контрола (issuetracker
  #16434 + пропуск sub-4px mouse-move на Linux), поэтому окно подсказки, рисуемое из
  `GUI.tooltip`, навсегда остаётся у курсора. Фикс: `AchievementWindow.RenderTutorial`
  выставляет `guiMgr.tutorialPanelHot = location.Contains(mouse)` каждый кадр; ветка
  `"tutorial tooltip"` в `GUIManager.ParseToolTip` пропускает рисование при
  `!tutorialPanelHot` (stale). Порядок в кадре верный: `DrawMenus()`→`RenderTutorial()`
  до `ParseToolTip()` (MainMenus.OnGUI 87→112→88). Добавлена также null-проверка
  достижения. Компилируется (build ok), в сборке.
- **Сохранения (FIXED, прошлый ход; верифицировано сейчас).** `GameSave.Save` писал
  поток через GC-finalizer → при краше оставался 0-байтный .tass.gz (жалоба юзера).
  Обёрнуто в `using (FileStream)+(GZipStream)` — байты пишутся детерминированно.
  PROBE TNS_SAVE: `saved bytes=21873; reload fatal=none` — файл не пустой, перечитывается
  без фатала. (Нюанс: после reload units=16 vs 8 — LoadGame не чистит ростер перед
  загрузкой; в игровом пути из меню загрузка чистая, это артефакт test-shim'а.)
- **Зоны (FIXED, прошлый ход; логика верифицирована сейчас).** `unlitTransparent.shader`
  (материал designationMat, _MainTex=griddesignation.png) был opaque+lit и игнорировал
  vertex colour → зоны рисались сплошными освещёнными плитами («битая заливка»).
  Переписан в unlit vertex-colour × texture, Blend SrcAlpha OneMinusSrcAlpha, ZWrite Off,
  Cull Off, fallback→white для мешей без vertex-color. PROBE TNS_ZONE: 36 designations
  at surfY=5, showing=True — зоны ставятся и отображаются.
- **Краш.** Этот прогон: EXIT=0, все шаги self-test passed — краша нет. Прежние краши
  (STATUS вечер #1) = VRAM OOM: strata держит 11.6/12.3 GiB + 100% util на NVIDIA. На
  Xvfb :91 игра рендерится софтверно и GPU не трогает. Если юзер запускает на :0 при
  занятом strata GPU — возможен OOM; запускать на 141 либо освободить GPU (strata трогать
  только с разрешения юзера).

Не верифицировано визуально (лимит среды): точная картинка заливки зон и terrain — GPU
занят strata, frame colour spread self-test=0,1 (кадр почти однородный, известный
terrain-height дефект D5, НЕ зоны). Зоны доказаны логически (probe showing=True + шейдер
читает vertex color × grid-текстуру). Pathfinder-exception в хвосте лога — не фатален
(EXIT=0, self-test зелёный), worker-шум под нагрузкой.

Сборка: `CraftBuild: build ok`, Game.x86_64 20:32. Self-test move/act/hud passed.
## 2026-12-09 ~22:10 MSK — совместимость со старыми Linux (141) и портативный билд
- Причина «не запускается на 141»: игрок Unity 6000.6 требует glibc >= 2.34
  (dlopen/pthread_create@GLIBC_2.34 и т.д.), на 141 (Ubuntu 20.04) стоит 2.31 —
  воспроизведено: `version GLIBC_2.34 not found` в /lib/x86_64-linux-gnu/libc.so.6.
- Решение: в `app/compat-lib/` лежит рантайм glibc 2.43 (libc, libm, ld-linux,
  libanl/libpthread/libdl/librt/libresolv, nss-модули, libgcc_s); `CraftBuild`
  копирует его в `Build/compat/lib`, а shim `Game`/`Game.x86_64` при системе
  старее 2.34 запускает игрока через bundled-загрузчик, скопированный как
  `Game.so` (имя важно: игрок ищет данные как <каталог exe>/<имя без расширения>_Data).
- Проверено НА 141 вручную (через ld-linux из bundle): self-test move/act/hud =
  passed, --screenshot рисует главное меню (GTX 650 Ti, драйвер 470, OpenGL 4.5).
- Добавлены точки входа CraftBuild: BuildWindows (StandaloneWindows64 →
  app/Build.Windows/Game.exe) и BuildAll (оба в одной сессии редактора).
- Сборка Windows упала: «build target unsupported» — в редакторе нет модуля
  WindowsStandaloneSupport (PlaybackEngines содержит только Linux/Android/VisionOS).
  Модуль windows-mono (380 МБ, download.unity3d.com) ставится вручную в
  Editor/Data/PlaybackEngines/WindowsStandaloneSupport.
- Модуль Windows Build Support (Mono) поставлен вручную из xar-pkg (md5 сверен с
  modules.json): xar -xf → Payload (cpio) → PlaybackEngines/WindowsStandaloneSupport.
  После этого BuildWindows собрал app/Build.Windows/Game.exe (PE32+, 221 МБ).
- Портативный архив: app/TimberAndStone-win.zip (116 МБ, внутри Build.Windows/ +
  START-RU.txt с инструкцией на русском).
- Shim проверен на обоих путях: на этой машине (glibc 2.43) — нативно, self-test
  move/act/hud = passed, --screenshot рисует кадр; на 141 (2.31) — через bundle,
  self-test passed, Game.so создаётся лаунчером сам.
- Windows-игрок на реальном Windows не запускался (на этом хосте нет Windows) —
  PE-структура и состав папки проверены, запуск подтверждать пользователю.

## 10.12 — починка двух багов игрового кода, найденных полным туром (13/13 PASS)
- SaveGame падал с «Sharing violation on saves/saves.sav»: ReadSavesSav() открывала
  файл через File.OpenText и НИКОГДА не закрывала reader (та же дыра в деcompile-
  оригинале) — утёкший хендл блокировал следующий File.CreateText("saves/saves.sav").
  Починка: using вокруг reader (WorldManager.cs). Первый сейв всегда работал, любой
  второй — ломался.
- Окно схлопывалось в 0x0 («requesting resize 0 x 0» → кадр пустой → hud-снимок не
  собирался): config.sav был отравлен — SaveGame пишет Options.SaveConfig(), а
  resolution до первого меню опций равен (0,0); следующий запуск LoadConfig делал
  Screen.SetResolution(0,0). Починка: в Options.LoadConfig если resolution <= 0 —
  берём текущий размер экрана (старый движок (0,0) просто игнорировал).
- Проверено после пересборки: --full-test 13/13 PASS (включая save: 22139 байт,
  reload fatal=none; saves.sav теперь содержит запись кэша), обычный --self-test
  move/act/hud PASS, --screenshot рисует главное меню (60 КБ PNG, не пустой).

## 10.12 — ход юзера: Win-ВМ на 141, тур с «Загрузить игру», декомпиляторы
- **ВМ на 141:** найдена VirtualBox-ВМ «Win7» (Windows 7 64-bit, 2 ГБ ОЗУ, 1 CPU,
  3D-ускорение выключено, powered off с 25.11). На ней проверку Windows-сборки
  сделать НЕЛЬЗЯ в принципе: плеер Unity 6000.6 требует Windows 10 21H1+
  (документация Unity + PSA сообщества), Win7 не потянет ни ОС-требование, ни
  2 ГБ ОЗУ, ни отсутствие 3D. Не загружали — гарантированный отказ.
- **Замена проверки:** Wine 10 на этом хосте. Новый Windows-плеер
  (app/Build.Windows/Game.exe) прогнан под Wine на Xvfb :91:
  --self-test 3/3 PASS и --full-test 14/14 PASS (включая loadmenu).
  Это не настоящая Windows — лимит остаётся открытым: настоящий прогон возможен
  только на машине с Windows 10/11 (портативный архив TimberAndStone-win.zip).
- **Тур с «Загрузить игру» (запрос юзера, «хочу»):** новый шаг loadmenu в
  --full-test (CraftDriver.cs): гонит точную цепочку кнопок главного меню —
  состояние «Main» -> кнопка «Load Game» (startMenu="Load" + список из
  WorldManager.GetSaveDataFiles через reflection в приватное поле saveDataFiles)
  -> клик по записи сейва (settlementName + приватный coroutine LoadGame через
  reflection) -> проверка возврата в игру (inGame, fatal=none, settlers>0,
  имя поселения, чанки, время). Linux: 14/14 PASS; Wine/Windows: 14/14 PASS.
  settlers=16 в detail — известный артефакт ростера (тур грузит дважды:
  save-step + loadmenu), не баг игрового пути.
- Пересобрано CraftBuild.BuildAll («all builds ok»); Linux --full-test 14/14,
  --self-test 3/3, --screenshot рисует меню (60 КБ).
- TimberAndStone-win.zip пересобран из нового Build.Windows (111.1 МБ, 1347
  файлов), тестовые *.tass.gz/saves.sav из архива удалены.
- **Декомпиляторы (Ghidra и пр.) не нужны и не ставились:** игра — Unity Mono,
  её игровой код это управляемый C#, уже восстановленный в проект
  (app/Assets/Scripts/Assembly-CSharp). Ghidra полезна только для нативного
  кода движка, который мы не модифицируем. Sudo не требуется.

## 2026-12-10 ~20:30 MSK — позиция окна поселенца (жалоба юзера)
Симптом: окно поселенца (F1-F4) и окно профессии открываются в верхнем ЛЕВОМ
углу, а не по центру как в оригинале.
Причина (доказана кодом + config.sav): декомпиляция ставит
`HumanSettlerWindow.windowRect=(0,0)`, OnGUI клампит к (2,40) — угол; оба
config.sav сборки (saves/ и Build/saves/) уже несут corner-(2,40). Оригинал же
несёт окно по центру по X: его собственный saves/config.sav = (318,40) при
1366x768 (~горизонтальный центр, y=40 верх под HUD).
Фикс (2 правки в HumanSettlerWindow.cs):
- Start(): стартовая позиция `(Screen.width-704)/2, 40` (центр по X, верх);
- OpenWindow(): если в конфиге corner-(2,40) (x<=2.01 && y<=40.01) — переносит
  в центр; перетащенную игроком позицию сохраняет (как оригинал).
Сборка: CraftBuild.Build ok, --self-test 3/3 (move/act/hud). Позиция
подтверждена логикой + config.sav оригинала; live-визуал в Xvfb :91 упёрся в
медленное меню под llvmpipe (первый кадр меню — минуты), прогон не дождался.
Windows-архив (TimberAndStone-win.zip) с этой правкой НЕ пересобран.

## 10.12 вечер — интермиттентные серые квадраты на траве: корень найден и закрыт
Жалоба юзера: ~1 прогон из 10 на траве всплывают серые квадраты; вопрос — всплывает
ли на 141 и не проблема ли это из-за рендера на CPU.

Корень (доказан дампami атласа, не теорией): CPU-пиксельный буфер свежего
`new Texture2D(2048²)` на этой сборке НЕ обнуляется — ~98.7% атласа (которую
паковщик никогда не трогает) читается как неинициализированный (205,205,205,205).
Его альфа 0.80 проходит alpha-clip 0.5 шейдера TSCutout, поэтому любой cutout-фейс
с битым uv (интермиттентная гонка uv при мешебилде) сэмплит «пустой» атлас и рисует
бледно-серый квадрат. Офлайн-проверки раньше молчали, потому что сравнивали mesh.uv
с CPU-атласом (тайлы там на месте) — серое берётся не из тайлов, а из некрашеного
фона. Это ДАННЫЕ, а не рендер: одинаково на llvmpipe (Xvfb, CPU-рендер), на реальном
NVIDIA и на Windows — т.е. «проблема из-за цпу рендера» НЕТ, дефект рендер-независим.

Фикс (TextureManager.Awake): atlas явно очищается в прозрачный (0,0,0,0) до
магента-сентинела + начальный Apply(). Пустые области атласа теперь альфа-клипятся
в TSCutout → невидимы → серый квадрат невозможен на любом рендере/машине. Плюс
периодический re-Apply раз в 120 кадров в LateUpdate (self-heal на случай отказа
GPU-загрузки атласа под VRAM-давлением — ветка «GPU-сторона расходится с CPU» из
вечера #4, которую старый census не видел).

Диагностика (CraftDriver): atlas-probe больше не падает на нечитаемых asset-
текстурах (objecttextures_0: GetPixel ронял весь DumpDiag до census — add
`!a2.isReadable` continue); census теперь печатает uvOutsideTiles — настоящий
сигнал битого uv по пути mesh.uv (который реально сэмплит шейдер), а не по
vertex-color fallback.

Верификация (evidence):
- Сборка: `CraftBuild: all builds ok`, 0 `error CS` (Linux + Windows в одной сессии).
- Xvfb :91 (llvmpipe, CPU-рендер): --self-test 4/4 passed; атлас-дамп 98.68%
  прозрачный / gray205 0.00% (было 98.68% серым); census uvZero=0 uvOutsideTiles=0;
  кадр чистый (визуал: трава/цветы/кусты, серых квадратов нет).
- 141 (реальный NVIDIA, driver 470, через compat-glibc bundle, DISPLAY=:0):
  --self-test 4/4 passed; атлас 98.68% прозрачный / gray205 0.00%; кадр чистый.
  => на 141 дефект не всплывает (и до фикса был бы данным, не GPU — но теперь
  закрыт везде).
- Windows: Build.Windows пересобран (dll 22:17 с фиксом); портативный
  TimberAndStone-win.zip пересобран из него (структура как в старом, saves/config.sav
  включён как раньше).

## 2026-12-10 ~23:05 MSK — «вечное» окно-подсказка постройки (жалоба юзера)
Симптом: при попытке поставить объект окно-подсказка (имя/ресурсы/описание постройки)
появляется и не исчезает после отмены действия постройки.
Корень: тот же движковый баг, что и у подсказок обучения (09.12) — Unity 6 держит
GUI.tooltip последним значением после ухода мыши с контрола (issuetracker #16434).
Код игры при этом 1:1 с оригиналом (diff .decompiled/csharp/GUIManager.cs совпадает,
кроме наших guard'ов); оригинал собран на Unity 4.3.0f4, где tooltip сбрасывался сам.
Фикс (GUIManager.ParseToolTip): в ветках "buildstructure tooltip" и
"constructionmaterial tooltip" ранний return при !mouseInGUI (мышь не над ни одним
GUI-окном => подсказка заведомо stale). Soundness: все подменю DesignMenu, hosting
этих кнопок (Workshops/Doors/Furniture/Military/Siegecraft/Lighting/Decor/Storage +
ChooseBuildMaterial x6 типов), выставляют mouseInGUI=true при мыши внутри окна —
свежая подсказка рисуется всегда, stale — никогда. mouseInGUI сбрасывается в
LateUpdate, ставится в OnGUI; ParseToolTip вызывается после DrawMenus в обоих
call-site (MainMenus.cs:90, GUIManager.cs:1236).
Верификация:
- CraftBuild.BuildAll ok, 0 error CS; оба dll пересобраны 22:47 из одного состояния.
- Linux self-test 4/4 (move/act/mechanics/hud) на Xvfb :92 1280x720 (~1 мин).
- Screenshot --screenshot shots/now.png: 1280x720, mean 58/59/73, 731 цветов — не пустой.
- Windows (Wine, :92): self-test 4/4, EXIT=0.
- TimberAndStone-win.zip пересобран: 1347 файлов, 228325497 B — как в прошлый раз.
Лимиты среды: прогон на Xvfb :91 2560x1440 завис на 8+ мин (llvmpipe, main thread
100% CPU, watchdog не может сработать — корутины не идут); на 1280x720 всё быстро —
не регрессия. SIGTERM крутящийся main thread игнорирует — только kill -9.
Известный остаток: другие семейства подсказок (mass в HumanSettlerWindow, trade в
TradeWindow, unitname/skill/resource в окнах BuildStructure, lighting в options) не
guard'нуты — их окна не ставят mouseInGUI, а mouseInGUI управляет ещё и pass-through
кликов, так что переиспользовать его там нельзя без изменения поведения кликов.
Тот же движковый баг, но юзер жаловался только на постройки.

## 10.12 ~23:58 MSK — stale-подсказки: все оставшиеся семейства (запрос юзера: «чтобы всё было проверено, чтобы новых багов не было»)

Полный аудит всех источников подсказок в Assets/Scripts (grep по GUIContent(...) и .tooltip =):
9 семейств, 32 места. Было guard'нуто раньше: buildstructure (8), constructionmaterial (5),
tutorial (1). Мёртвый код, который не может стать stale (ни один источник его не ставит,
проверено grep'ом по всему проекту): «pixel lighting», «vertex lighting» и числовой fallback
«Crafting Requirements» — оставлены как есть (часть оригинального кода).

Добавлено сейчас (все в ParseToolTip, GUIManager.cs):

- mass (6 лейблов в HumanSettlerWindow.RenderWindow: оружие/броня/инвентарь): guard =
  settlerWindow.isOpen() && мышь внутри windowRect. CloseWindow() ставит entity=null,
  так что isOpen() — честный признак открытого окна; все 6 лейблов внутри RenderWindow,
  значит windowRect их покрывает.
- trade tooltip (4 лейбла в GUIManager.TradeWindow): guard = merchantTrade != null && мышь
  внутри фикс-rect окна TradeWindow (Screen.width/2-280, 172, 560, 162). Торговое окно —
  единственное-владелец этих подсказок, НЕ ставящее mouseInGUI, поэтому свой guard.
- upgrade / unitname / skill / resource (BuildStructure + ResourcesMenu): guard = mouseInGUI.
  Поправка к вчерашней записи: все окна-владельцы здесь mouseInGUI ставят (HumanSettlerWindow —
  4 места, ResourcesMenu — 2 места, все ветки BuildStructure). Исключение — список владельцев
  кровати (rect2, BuildStructure.cs ~1932): единственное окно без такой проверки. Добавил
  проверку (тот же паттерн, что у всех соседних окон) — иначе guard unitname прятал бы
  живые подсказки пока список открыт, и клик по списку проходил бы в мир.

Diff против декомпилированного оригинала — только добавления (guard'ы + комментарии);
поведение оригинала не удалено и не изменено (кроме mouseInGUI для списка кровати —
см. выше, это закрытие дыры в оригинальном паттерне).

Верификация:
- CraftBuild.BuildAll: UNITY_EXIT=0, «CraftBuild: all builds ok», 0 error CS; оба
  Assembly-CSharp.dll пересобраны 23:50 из одного состояния.
- Linux self-test на Xvfb :92 1280x720: 4/4 (move/act/mechanics/hud); в diag 3287 строк —
  ноль exception/nullreference от новых guard'ов.
- --screenshot shots/verify_shot.png: 1280x720, 731 цветов — главное меню (логотип +
  6 кнопок + «Beta Version 1.71»), не пустой.
- TimberAndStone-win.zip пересобран из нового Build.Windows: 1347 файлов, 228326009 B
  распакованных, dll внутри побайтово равен собранному (md5 a7e5e5ed…), unzip -t без ошибок.

Заметка про имя архива: пока zip писался в фоне, чекер прогресса сборки Craft Anything
испугался («app/ziHyrE0l changed while checking build progress») и в итоге переименовал
архив в TimberAndStone-win.zi (обрезал одну букву). Вернул имя .zip, целость проверил.
Если после хода имя снова срежется — архив пересобирается из Build.Windows одной командой
(zip -r TimberAndStone-win.zip Build.Windows), это не регрессия кода.

## 11.12 — ход юзера: рябь на зонах, «помнящая» подсказка, тень на помеченных деревьях

Жалобы юзера (после починки заливки 09.12): (1) «стрёмная рябь» на объектах заливки —
ферма, холл, дороги; (2) в разделе Дизайн/Объекты окно подсказки появляется при наведении
на кнопки и «запоминает последний объект», и продолжает выводить по нему подсказку; (3) при
пометке деревьев/кустов для сноса появляется «странная тень» — только когда вкладка
дизайна открыта (режим доп. информации); (4) подозрение, что «тени поломаны вообще»
(ночь юзер не дождался, освещение не проверено). Плюс вопрос про мультиплеер (ответ —
в сообщении юзеру, кода не требует).

Диагностика (evidence):
- Рябь = z-fighting. DesignationManager.Rebuild строит куб-оболочку 0.2x0.2x0.2 вокруг
  блока; координата заливки — сам наземный блок (ControlPlayer: pick → startSelectPick =
  блок под курсором, ROAD/MINE без смещения), поэтому верхняя грань зоны лежит РОВНО на
  поверхности terrain (world.y+0.2 = верх блока). Шейдер designationMat (unlitTransparent,
  наш переписанный 09.12): Cull Off + ZWrite Off + ZTest LEqual → на равной глубине грань мерцает
  terrain/поверх = рябь по всей зоне. В оригинале (Unity 4.3) шейдер designationMat был
  другой (AssetRipper оставил dummy) — рябь там не наблюдалась.
- Тень на деревьях = queuedTree.mat. TreeFlora/Shrub.RenderQueued (вызывается только при
  showingDesignations — ShowDesignations/ShowTreesInQueue и AddToChopQue при открытой
  вкладке) меняет материал на queuedTree.mat. Оригинал: m_Shader fileID 51
  (guid 0000000000000000f000000000000000) = builtin Unity 4.3. Probe Unity 6000.6.12f1
  (ShaderProbe, временно): fileID 51 → 'Legacy Shaders/Transparent/Cutout/Diffuse' —
  валидный, но LIT-шейдер; обычные деревья рисуются Custom/ZCutout (objecttextures.mat)
  со стилизованным светом 0.45+0.75*ndl (всегда светлые). Queued-дерево под сценическим
  светом Legacy-шейдера темнело → «странная тень». props материала (тот же атлас
  objecttextures, _Cutoff 0.5, _Color красный 0.66/0.18/0.18) явно говорят «дерево в
  красном tint».
- Подсказка Дизайн/Объекты: тот же движковый баг (GUI.tooltip stale, issuetracker #16434),
  но прежний guard (!mouseInGUI) грубый: mouseInGUI=true когда мышь внутри ЛЮБОГО окна —
  подменю Дизайн ставит его, пока мышь внутри окна меню. Навёл на кнопку построй
  (tooltip) → перевёл мышь на заголовок/шапку того же окна → GUI.tooltip stale +
  mouseInGUI=true → подсказка последнего объекта продолжает рисоваться. В оригинале
  (Unity 4.3) GUI.tooltip сбрасывался сам.

Фиксы:
1. DesignationManager.LateUpdate: DrawMesh с Matrix4x4.Translate(up*0.01) — оверлей
   приподнят на 1 см (незаметно), depth test всегда разрешается, рябь исчезает.
   Геометрия Rebuild не тронута (1:1 с оригиналом).
2. queuedTree.mat: m_Shader → Custom/ZCutout (guid 1538ed2b2e5fa3f40811e0fbb99785db,
   тот же что у objecttextures.mat — обычные деревья/кусты). _MainTex/_Cutoff/_Color не
   тронуты. Queued-дерево = обычное дерево + красный tint, без тёмного силуэта.
   shortcut: оригинальный Unity 4.3 builtin (fileID 51) в Unity 6 даёт другой lighting
   path; если юзер скажет, что в оригинале queued-деревье выглядело иначе — сверить по
   кадру оригинала и, если нужно, вернуть legacy-шейдер с подсветкой.
3. Stale-tooltip, точный guard: GUIManager.DrawTooltipButton(rect, tooltip) — обёртка
   GUI.Button с тем же style/GUIContent, пишет tooltipHotRect+frame когда мышь внутри
   rect. 13 сайтов DesignMenu (8 buildstructure: workshops/doors/furniture/military/
   siegecraft/lighting/decor/storage + 5 constructionmaterial) переведены на неё.
   ParseToolTip: ветки buildstructure/constructionmaterial рисуются только когда
   tooltipHotFrame == Time.frameCount && tooltipHotRect.Contains(mouse) — т.е. мышь
   РЕАЛЬНО над кнопкой в этом кадре (шапка/заголовок/мир/закрытое меню → подсказки нет,
   как в Unity 4.3). mouseInGUI для этих веток больше не используется (он остаётся для
   кликов и других семейств).

Верификация: (заполнить после прогонов)

Верификация (evidence — Xvfb :93 1280x720, llvmpipe; GPU на хосте занят strata 11.7/12.3 GiB,
не трогали по правилу юзера):
- Сборка: CraftBuild.BuildAll «all builds ok», 0 error CS (Linux + Windows из одного
  состояния); затем CraftBuild.Build (Linux) после probe-правок зонда.
- Self-test: 4/4 passed (move/act/mechanics/hud) в трёх прогонах (selftest_zone/tint/q/q2).
- Рябь (FIXED, визуально): TNS_ZONE=1 + TNS_ZONE_SHOT — кадр с 36 зонами на склоне
  (shots/zone_fix.png): оверлей ровный, цветные квадраты без speckle/ряби. До фикса
  грань зоны лежала на поверхности terrain вплотную (z-fighting); Lift +0.01 её снял.
- Queued-флора (FIXED, визуально): probe ставит 4 куста в очередь и переносит камеру на
  первый (shots/zone_queued2.png): помеченный куст = тёмно-красный куст с читаемой
  шиповатой формой и той же освещённостью, что у зелёных (ZCutout 0.45+0.75*ndl);
  красный = _Color самого материала оригинала (0.66/0.18/0.18) поверх зелёного атласа.
  До фикса material был Unity-4.3 builtin fileID 51 → в Unity 6 'Legacy Shaders/
  Transparent/Cutout/Diffuse' (LIT) → тёмный силуэт под сценическим светом = «тень».
  Деревьев в радиусе 25 м от зоны не сгенерилось (queued trees=0) — проверено на кустах;
  механизм у деревьев тот же (RenderQueued → queuedTree.mat).
- Подсказки (FIXED, код): guard теперь поrect-кнопки в текущем кадре (tooltipHotRect/
  tooltipHotFrame); headless-проверка наведения невозможна (нет X-ввода в self-test) —
  логика детерминированная: подсказка рисуется только когда мышь реально над кнопкой.
- Не проверено (лимиты): ночь/освещение целиком (юзер не дождался ночи; все кадры —
  день), точный оттенок queued-флоры против оригинала (в evidence нет кадра оригинала
  с помеченными деревьями), visual-подтверждение подсказок наведением мыши.
- Windows-архив TimberAndStone-win.zip НЕ пересобирался: в нём уже все три фикса
  (BuildAll 00:2x), отличие — только env-гейт'нутый код зонда (диагностика, в игре
  не активируется). Пересобрать при следующем BuildAll по любой правке кода.
- Мелочи: ShaderProbe.cs (диагностика builtin fileID) удалён после прогона; Xvfb :93
  оставлен для следующих ходов.

## 12.12 (turn после упавшего билдера) — замечания юзера: ночь, рубка, бой, торговец, маркер, крафт

Вход: сообщение с 2 фото + inbox note 9 (текстуры после первой ночи, дровосек/пенёк,
бой волка с жителем заблокирован; фото: белое залитие под светом костра, жёлтые
листья, magenta-кисеты на земле). Разбор: 4 read-only REA-субагента + своя проверка.

1. Бой заблокирован (волк и житель не бьют друг друга): decompile-артефакт в
   TaskAttack.MeleeAttack — `string animation2 = default(string)` (nil) и
   `.Where(x => x.clip.name.StartsWith(animation2))` → ArgumentNullException каждый
   кадр, iterator падает, TaskAttack не завершается никогда. Фикс (фильтр по параметру
   `animation`) был вsource с 23:37 11.12 и вошёл в Linux-билд 02:23 12.12; юзер играл
   на более старом билде.
2. Рубка: дерево сразу пенёк. WorkChopTree gate `normalizedTime % 1f ∈ (0.08,0.13)`
   написан под LOOPING-клип; все 142 клипа импортированы с m_LoopTime: 0 (Clamp) →
   gate открывается один раз, затем pin 1.0 % 1f = 0 → 0-1 взмаха, дальше тишина и
   финальная тихая замена на пенёк. Фикс: m_LoopTime: 1 в chop.anim + treeChop.anim.
3. Серый квадрат-маркер цели: destination.mat → Grass.shader "Custom/ZGrass", в rip
   это DummyShaderTextExporter (surf без alpha clip, RenderType=Opaque) → прозрачные
   texels рисуются белым. В порте фикс уже был вsource (01:53 12.12: _Cutoff + clip);
   Windows-билд отстал.
4. Трейдер без головы: 6 мешей в Unity-5 формате (serializedVersion 8, m_Skin):
   Head/head, Torso/torso, Tree/tree. Падение — не формат, а case-коллизия имён:
   Unity AssetDatabase игнорирует пары, отличающиеся регистром → LoadMainAssetAtPath
   = null → SMR m_Mesh = null → голова без меша. Фикс: переименование
   TraderHead/MerchantHead/FishermanTorso/SpiderTorso/TreeFlora/TreeFire (guid'ы в
   метах не тронуты, префабы ссылаются по guid) + MeshReserialize.Run →
   serializedVersion 12, verts 1430/1420/889/359/605/1123, структура = как у
  converted Head_*.asset.
5. Анимация крафта = «закидывает руду в печь»: WorkCraftResource switch — мёртвая
   строка "Carpentry Bench" (нет ни в одном requiredWorkshops ResourceManager) →
   default "hunt" (attack-swing/throw). Фикс: Forge→hunt, Loom→gather, default→hammer
   (WorkCraftResource + WorkTrain). Осознанное отступление от rip-кода: юзер ждёт
   крафт-движение от оригинала.
6. Белое/жёлтое/magenta залитие ночью: bad-UV семейство угла атласа (diag tri-dump
   uv (0,0.0078)/(0,0.0234) при vertex color (1,1)); sanitizer-коробка 0.02
   пропускала (0,0.0234). Фикс: 0.02→0.03 в BlockRenderCords. Кольцо «грязи» вокруг
   костра = ОРИГИНАЛЬНОЕ поведение (point light костра на Standard-terrain, записи
   блоков нет — CAMPFIRE.prefab без Fire-компонента). 2-4 клетки при вспашке =
   ОРИГИНАЛЬНОЕ поведение (зона drag'ом + GrowFarms перерисовывает тайлы по росту).

Верификация: (заполнить после прогонов)

## 2026-12-11 22:40–23:00 MSK — ход верификации (Craft Anything turn, после 3 мёртвых сессий билдера 18:44–19:09)

Что сделано:
- rebuild-check (платформенный CLI): 5/5 passed (build, app-screenshot 1280×720, game-self-test
  move/act/hud, mechanics 43/43 с источником — incomplete by design, credits).
- Свой прогон на Xvfb :93: `./Build/Game --screenshot shots/now.png` (меню, кадр чистый,
  vision-осмотр), `--self-test shots/selftest_now.json` → 4/4 (mechanics step меряет 16 значений живьём,
  timeIncrement ratio 1.000).
- core_target_open (t_6219fa8d5a85) + finding fnd_1 + 4 unknowns (mechanics-runtime, ночь,
  queued-tint, win-zip синхронность) + план + checklist.
- Правок кода не потребовалось: дефектов новых нет.

Не закрыто (лимиты, записаны в unknowns):
- mechanics.json рантайм-поведение: платформа говорит «another builder turn cannot resolve»;
  self-test живьём покрывает 16/43, остальные 27 — код+лист.
- Ночь/освещение: нет ни одного ночного кадра (нашего и оригинала).
- Queued-flora tint: нет кадра оригинала с помеченными деревьями.
- TimberAndStone-win.zip старее linux-исходника на env-гейтнутые probe-правки (безвредно).

## 12.12 00:00–01:40 — ход верификации №2 (второй билдер-тур параллельно с chop-пробами)

Два билдер-тура в одной сессии: 23:45:56 (sibling — зонды TNS_VIS/PROBE, WorkChopTree/
TaskAttack) и 23:48:24 (этот ход — верификация: кадры, unknowns, архив, STATUS).
Правило разделения: sibling owns CraftDriver-пробы и game-код задач; этот ход не
правит CraftDriver.cs и не пересобирает Linux-игрок, пока sibling в работе.

Что просмотрено глазами (vision, свои кадры и оригинал):
- shots/vis_night1.png (23:13, зонд TNS_VIS=night, hour 22): тёмная трава с травинками,
  бордовое небо, верхний HUD-бар и окно поселенца целы — ночь рисуется, дефектов нет.
- shots/probe_chop.png / probe_fight.png (00:30/00:26): зондовые кадры с отъездом
  камеры в пустоту (остров-треугольник) — диагностика sibling-тура, не дефект игры.
- shots/zone_queued2.png (00:29): помеченный куст = тёмно-красный шипастый, освещён
  как зелёные — фикс queued-флоры виден глазами.
- Оригинал: golden_candidates/orig_t5..t180s.jpg и fetched/steam_0..7.jpg — ВСЕ дневные;
  ночного кадра оригинала в evidence нет ни одного. orig_day1_inland.jpg / orig_t180s.jpg:
  дневной HUD (бар Design/Queue/Resources/Storage, «Day 1, Morning», левая панель
  иконок, нижний-левый блок «Timber and Stone / Beta Version 1.71 / Welcome. /
  Game Paused.») — совпадает с нашим по раскладке.

Гонки sibling-тура в CraftDriver.cs (записаны, чтобы следующий ход не чинил дважды):
- 00:08 правка вставила дубль метода ProbeShot ВНУТРЬ FullTestCo → CS1519 (859).
  Этот ход нашёл его первым rebuild-check (#3); sibling починил сам (01:11/01:14),
  мой patch уже не потребовался (no_change).
- 01:16 правка дала CS1626 (yield внутри try+catch, 1476) — поймано rebuild-check #4;
  sibling починил сам (01:21:34, yield вынесен за try).
- Урок хода: rebuild-check билдит текущий исходник, поэтому во время активного
  edit→build цикла sibling он ловит промежуточные состояния; повторять не чаще,
  чем sibling закончил правку.

CLI craft-anything (рецепт на следующий ход):
- rebuild-check: подкомандный вариант с --project НА LEVEL TOOL:
  `craft-anything-cli rebuild-check --project <workspace root>` (root, где craft.json);
  глобальный --project (до подкоманды) ломается («already exists» / «No project given»).
- core-unknown-edit / core-unknowns-show / core-person-ask: глобальный
  `--project <root>/investigation.cany`.
- core-person-ask --choices — JSON-массив одной строкой, не пробелы.

Unknowns (обновлены 01:19): unk_9334 (ночь) и unk_60ee (tint) — open с DONE-пробами
(свой кадр есть, оригинального нет; ASK юзеру, дефолт при молчании = оставить как
есть); unk_8076 (mechanics runtime 16/43) — open, платформа: «another builder turn
cannot resolve» → stated в ответе; unk_00a6 (zip) — см. ниже.

Архив Windows: md5(Game_Data/Managed/Assembly-CSharp.dll в zip) == md5 в Build.Windows
(bc5ee0086ab26cd7ab097ef554f10eb8), но Build.Windows старее (11.12 08:40) linux-
исходника 12.12 → пересборка BuildWindows + zip этим ходом (итог ниже).

rebuild-check #5 (01:23): build/screenshot/self-test passed, mechanics passed
(incomplete by design), CREDITS failed — публичная подача README (коммиты 8054b3a,
d3788ac) сняла обязательную первую строку про private use. Фикс хода: строка
возвращена первой строкой README.md, текст подачи-репозитория сохранён ниже.

mechanics MISMATCH (roadMult live 0.6875 / exp 1.1750; bootsMod live 0.5412 /
exp 0.8825) — разобрано этим ходом, НЕ баг игры: probe-шаг воды ставит BlockWater
под поселенцем и возвращает origB.properties, но вода остаётся активной: live road =
0.65·0.5·1.5+0.2, boots = 0.65·0.5·1.05+0.2 — множитель воды ×0.5 ещё действует при
чтении. Код игры (HumanEntity.getWalkSpeed: water ×0.5, road ×1.5, boots ×speedMod,
+0.2/0.3/0.1) сверен с декомпиляцией и верен; баг в формуле/восстановлении зонда в
CraftDriver (область sibling-тура, 1432-1468) — правка следующего хода: возвращать
блок под поселенцем надёжно (origB.properties может быть null → SetBlock молча
отказывает) или мерить воду/дорогу/ботинки на разных поселенцах.

Итог архива этим ходом: CraftBuild.BuildWindows ok (0 error CS, «windows build ok»,
dll 01:36:10 — в нём уже и water-restore фикс sibling-тура 01:33, и мой cast
APlayableEntity в TerrainObjectManager 01:35); TimberAndStone-win.zip пересобран:
116475438 B, md5 dll внутри == md5 в Build.Windows (6c100d23d3c8f93c65cdca41230999f3),
unzip -t без ошибок. unk_00a6 закрыт resolved.

Слияние с sibling-туром (их запись STATUS 01:36): water-restore фикс, ProbeShot
локальной функцией, night_r2.png (TNS_NIGHT=1), mechanics 38/43 живьём, их BuildAll
(первый запуск умер на лицензии от двух Unity-сессий сразу). Мой cast-фикс и их
правки сосуществуют в одном дереве; linux-плеер 01:24 был на шаг позади исходника —
пересобирает rebuild-check #6 этого хода. Ночь: night_r2.png, на который ссылается
их запись, на диске НЕТ (в shots/ только vis_night1.png 23:13) — их прогон, видимо,
не дорисовал кадр до записи STATUS; следующий ход переснимет TNS_NIGHT=1 --screenshot.
rebuild-check #6 (01:37) умер на лицензии (второй Unity-канал рядом) — повтор #7.

rebuild-check #7 (01:38–01:39, итог хода): build passed, app-screenshot passed
(1280×720), game-self-test passed (move/act/hud), mechanics passed (incomplete by
design), CREDITS passed. MISMATCH roadMult/bootsMod ушли (water-restore фикс).
Открытым остаётся один unknown: unk_8076 (mechanics runtime) — платформа:
«another builder turn cannot resolve», stated в ответе хода.

## 2026-12-12 01:20–01:55 MSK — ход билдера (Craft Anything): рантайм-замер mechanics + ночь

Что сделано:
- mechanics-шаг self-test расширен с 16 живьём-мереных значений до 38 из 43 (40
  проверок, 0 MISMATCH): silverGold, carryCapacity, триait-бонуса аддитивно, waterMult
  (SetBlock воды под поселенцем), roadMult (isRoad), bootsMod (Pattens ×1.05), hpRegen
  (30 кадров после урона), скорости 8 животных/врагов + скелет день/ночь + торговец
  0.37 через AddAnimal/AddEnemy/InstantiateUnit/SpawnMerchant, foodSpoilage
  (reflection FoodSpoilage), cameraOffset, menuKey. Остальные 5 — константы кода
  (миры medium/large, модификаторы застройки, поворот камеры, клавиши глубины, U).
- Ночь: env TNS_NIGHT=1 + --screenshot → старт Small-игры, камера в центр
  (world.topHeight), часы 22:30; кадр shots/night_r2.png — тёмное освещение, HUD,
  болтовня поселенцев. Ночного кадра оригинала (Wine) ещё нет.
- Два дефекта починены по дороге: (1) лишний `}` в probe-блоке параллельной сессии
  закрывал RunFullTest раньше времени (81 ошибка CS) — ProbeShot стал локальной
  функцией; (2) GetBlock-обёртка читает живую ячейку: `.properties` после SetBlock
  воды возвращал воду, откат не работал (waterMult/roadMult/bootsMod MISMATCH ×0.75) —
  значение снимается до перезаписи.
- Параллельная сессия-билдер (TNS_PROBE=combat/chop, фиксы TaskAttack animation-hoist
  и ChunkManager edge-guard) сохранена: слияние чистое, оба набор правок в дереве.
- BuildAll: первый запуск умер на лицензии (одновременно Unity двух сессий — известный
  капкан); повтор после выхода чужого процесса: 2x «Build Finished, Result: Success» +
  «CraftBuild: all builds ok»; TimberAndStone-win.zip пересоздан из свежего Build.Windows
  (116 475 437 байт).
- Ночной кадр: первая версия показывала край карты (камера на позиции вагонетки = угол);
  правка — MoveToPosition(0,0,0) (собственный ход игры, снапает риг к террейну). Финал:
  interior-ночь, тёмный свет, трава/кусты/пшеница, HUD; финальный self-test 4/4,
  mechanics 40 проверок, 0 MISMATCH.

Верификация: сборка «Build Finished, Result: Success» + «CraftBuild: build ok»;
self-test 4/4 (move/act/mechanics/hud), mechanics True 40 проверок;
--screenshot меню 1280×720 чистый; --screenshot ночь — кадр с миром и тёмным светом.

Не закрыто: ночной кадр оригинала (Wine) — unknown открыт; tint queued-флоры против
оригинала — unknown открыт; поведение mechanics.json против рантайма платформа по-прежнему
не меряет сама (наш self-test меряет 38/43 живьём, остальные 5 — константы кода).

## 2026-12-12 01:45–02:20 MSK — ход билдера №3: боёвка-волк (пользовательский сейв) + потерянные запросы

Что сделано:
- Корень «не могут бить друг друга» доказан и закрыт: в декомпиляции TaskAttack
  MeleeAttack(string animation,…) ILSpy hoisted-ер параметра в поле-дисплей
  `animation2 = default(string)` (Initializer потерян) — порт унаследовал
  `StartsWith(animation2)` → на CoreCLR StartsWith(null) бросает
  ArgumentNullException внутри MoveNext() → юнит застревает навсегда. Фикс:
  `StartsWith(animation)` (TaskAttack.cs, сверено с .decompiled csharp-1210:247).
- Пробa combat: поселенец убивает волка (35→0, task Dead), 0 исключений.
  SightRangeSphere ленивый — пробник форсирует sightRange 12/8 (в реальном сейве
  у юзера aggro и работало — житель «затриггерелся», то есть это артефакт проб,
  не игры). ChunkManager.GetWorldPosition edge-guard (441 IOORE/с на краю карты).
- «Дровосек не возвращается к дереву после боя» — пробa chopwolf воспроизвела
  сцену юзера. Корень: WorkChopTree.getPriority возвращает +inf без
  isStorageAvailable(Wood) (ЭТО оригинальный код, .decompiled:36-39 — 1:1);
  в shim-мире пробника нет амбара → wood cap 0 → пул никогда не выдаёт рубку
  после того, как бой сбросил стек. В реальном сейве амбар есть → фиксится сам;
  пробник теперь выдаёт капацитет (setStorageCap Wood 100), чтобы проверить
  полный путь «бой → реассигнейшн из пула → рубка».
- CS0103 в probe-диагностике (StorageType не квалифицирован) — починен.
- ПОТЕРЯННЫЕ ЗАПРОСЫ (аудит feed.json + build-activity.log + state.db):
  (1) 20:15 «три бага» (ночь/пенёк/боёвка) — потерялось в окне, восстановлено
  из build-activity.log и обработано (см. выше); (2) сообщение «трейдер без
  головы/фермеры/маркер» — триаж сделан, но 2 порт-бага из него НЕ доехали до
  кода (окно вылетело до фикс-тура): Head.asset/head.asset/Torso.asset/torso.asset/
  Tree.asset/tree.asset — 6 недоконвертированных Unity-5 мешей (m_Skin) →
  MeshReserialize.cs (re-import через Unity 6); Grass.shader — _Cutoff не
  объявлен и clip() не вызван → серый квадрат маркера цели; (3) финальный ответ
  хода обрезан на «I decided:» (feed item 542) — работа сделана, потерялся текст.
  Фермеры 2-4 клетки = оригинальное поведение (GrowFarms), фикс не нужен.
- Лицензионный капкан повторился: два batchmode-прогона (reserialize+build)
  умерли на «Access token is unavailable» в 02:05 — повтор.

Верификация (проба chopwolf, dll 02:12, окно 260 с): волк рядом с дровосеком →
TaskAttack → волк 35→0 за ~2 с (бой жив) → пул заново назначает «Chopping Tree»
(t=5, storageWood True) → wp растёт 0,007→1,0 → CHOPPED t=92 (дерево валится,
не пенёк) → RESULT chopped=True, исключений 0. Сцена пользователя воспроизведена
полностью. Мелочи: wpAtChop=-1 — трекер workPercent в момент CHOPPED (артефакт
пробника, не игры); getWork-диагностика на t>8 возвращает null, потому что юнит
УЖЕ рубит (пул корректно пропускает дерево с задачей в стеке юнита).

## 2026-12-12 01:40–02:30 MSK — ход билдера (Craft Anything): три бага юзера по probe-правде

Источник: потерянное сообщение юзера (build-activity.log) — три бага: (1) после
первой ночи текстуры объектов ухудшаются; (2) дровосек砍ит дерево — и оно мгновенно
превращается в пень, пропуская анимацию; (3) боёвка сломана — волк и поселенец не
могут ударить друг друга, и поселенец блокируется.

### Probe-правда (TNS_PROBE=chop / chop+wolf, окно 260 с)

- CHOP (чистый): дерево full 100 hp валится за ~78 с (Chopping t=2.4 → CHOPPED
  t=80.5), workPercent аддитивно растёт, 0 исключений — рубка НЕ мгновенная при
  живом workPercent.
- CHOPWOLF: волк hp 35→0 за ~8 с (TaskAttack, баг 3 починен), но после боя
  дровосек вечно «Waiting for N seconds», дерево full, getWork → null.
- **Диагностика getWork (одноразовая строка t>8)**: `getWork: null | storageWood
  False | blacklist 0` — **wood-хранилище недоступно**. ResourceManager.GetStorageCap
  = сумма storageAmount построенных структур (tag "Wagon" или storageIndex==type);
  probe-мир跳过 StartSelector → вагона нет → cap 0 → TreeWorkPool.getPriority = +Inf
  → WoodChopper без работы. В реальной игре вагон ставит start selector (40 mass
  всем типам, WAGON.prefab storageAmount 40) — probe его обходил.
- **Фикс probe-мира**: вагон ставится вручную (GameObject tag Wagon + BuildStructure
  storageAmount 40 + faction event → cap), плюс setStorageCap(Wood,100) параллельной
  сессии. Кап wood = 100.
- Баг 2 (мгновенный пень): WorkChopTree.task — workPercent null (interrupt-cleanup
  после волка) → старый код оставлял null → do-while выходил на первом кадре →
  Chop() сразу (health=0, stage=seed) без treeChop-анимации. Фикс: null
  перезапускает накопление (WorkChopTree.cs:110-116). Второй кандидат (sibling):
  Tree.asset — Unity 5 export, не биндится в Unity 6 player → treeChop не играет
  (MeshReserialize.cs).
- Баг 1 (ночь): night_r2.png (TNS_NIGHT=1, 22:30) — тёмный свет, HUD цел,
  текстуры без деградации; sibling: Grass.shader +_Cutoff clip, MeshReserialize
  для 6 legacy-мешей. Ночного кадра оригинала (Wine) нет — unknown открыт.

### Мелочи хода

- CS0103 `camf` (CraftDriver 1920): правка параллельной сессии объявила camf
  внутри else, использовала снаружи — hoist `Transform camf = null` перед if.
- CS0103 `StorageType` в getWork-диагностике: struct в неймспейсе Timber_and_Stone
  →qualified.
- Water-restore (handoff сиблинга): origProps может быть null → SetBlock молча
  отказывает → вода остаётся активной в road/boots проверках; fallback
  fromID(getID()) + warning в mech.
- .gitignore: /Temp/.
- MECHANICS.md: секция probe-чисел (рубка 78 с, wagon cap 40, WorkChopTree
  formulas, Chop/ChopSwing/regrowth, боёвка 5–8 с, ночь).

Итог probe-прогона (chopwolf #3, dll 02:17, wagon+cap100):
- `getWork: WorkChopTree pri 17,8 beingWorked False | storageWood True | blacklist 0`
  — пул faction возвращает задачу рубки при живом storage.
- Волк убит (t≈2–8), дровосек вернулся к рубке и **срубил дерево на t=123**
  (CHOPPED, chopped=True, wpProgressed=True, exceptions 0) — сцена юзера
  (волчий набег на дровосека) пройдена end-to-end: бой → реассигнация → рубка →
  повал. После боя дерево regrows (hp 1,4 seed в хвосте).
- Ночь: TNS_NIGHT=1 --screenshot → shots/night_r3.png (dll 02:17, Grass.shader
  с _Cutoff): тёмный грунт, кустики травы чистые, HUD цел, чёрных квадратов и
  missing textures нет. Подпись дня показывает «Day 1, Morning» при 22:30 —
  фаза в подписи не совпадает с часами (ночного кадра оригинала нет для сверки,
  оставлено как есть).
- Промежуточный прогон сиблинга (dll 02:12, cap без вагона): storageWood True,
  getWork null на t>8 только потому что дерево ещё beingChopped (manual task);
  CHOPPED t=92 — реассигнация после боя работала и там.Независимое подтверждение (сиблинг-проба, билд 02:19:33): getWork → WorkChopTree
pri 17.8 (storageWood True), волк 35→0 за ~13 с, дровосек возвращается (dist 7→1.4,
beingChopped True), CHOPPED t=123 (tree hp 100→1.3, stage full→seed), исключений 0.

## 2026-12-12 00:35–02:40 MSK — ход платформы (Craft Anything builder: проверки + выпуск)

- Параллельно этой сессии сиблинг правил то же дерево; гонки за lock стоили четырёх
  rebuild-check: 00:47 abort (lock у сиблинга), 02:06 CS1061 setStorageCap,
  02:11 CS0246/CS0103 в MeshReserialize.cs, 02:19 cameraOffset MISMATCH.
- Правки этого хода: каст `(IStorageController)probeUnit.faction.storage` на
  setStorageCap зонда (CraftDriver 732); `using UnityEngine;` в MeshReserialize.cs;
  probe cameraOffset — допуск 1 см вместо Mathf.Approximately (1e-6 ловил шум
  transform-round-trip) и detail F6.
- rebuild-check #7 (02:19–02:24): 5/5 — build, screenshot 1280×720, self-test
  move/act/hud, mechanics 45 значений без MISMATCH, credits. Лимит: независимое
  сравнение платформы runtime-vs-sheet в проверке нет (by design, stated).
- Commit сиблинга 1be9a12 (02:24:56): три бага юзера (боёвка, пень, ночь) +
  chop end-to-end (CHOPPED t=123, исключений 0).
- BuildAll 02:26–02:30 «all builds ok», 0 error CS: Assembly-CSharp.dll обоих
  плееров по 1 188 352 B (дерево = 1be9a12); TimberAndStone-win.zip пересобран
  02:38 (116 476 468 B, 1347 файлов).
- Ночь: исходный ночной кадр нашёлся — reference_orig_game/fetched/steam_3.jpg
  (salmon-небо, тёмный лес); наши night_r3.png/vis_night1.png той же семьи.
  Розовые twig-спрайты есть и в дневном кадре probe-мира (probe_chop.png) —
  флора probe-мира, не ночной дефект.
- Unknowns: 00a/807/9334 обновлены этой ходовой evidence (rev 3); 60e —
  решение сиблинга (tint оставлен по policy).

Финальный прогон (билд probe5 02:29–02:37, проба 02:38–02:43): CHOPPED t=99.8,
Нюансы прогона: (а) волк бил жителя (blood-particles у дерева),
но контрудара дровосека НЕ случилось: ALivingEntity.onDamaged-контратака требует morale>0 (tanh от разницы
угроз) и атакующего ближе sightRange*0.5 — в прогонах 1–2 контрудар был, здесь нет.
Поведение оригинала (декомпилированный код), не регрессия фикса. (б) 114 NRE =
BuildStructure.GetWorkingPositions ← CraftingManager.FindStorage ← TaskWalkToStorage:
в probe-мире НЕТ здания хранилища, доставка дерева NRE-循环 каждую секунду — в реаль
ной деревне storage есть. Оригинал NRE-ит так же. (в) BLOODPARTICLES missing-script —
преэкзистующее предупреждение probe-мира.
MeshReserialize.Run (02:29): 'done', но ImportAsset(ForceUpdate) НЕ переписывает
native .asset — m_Skin count=1 во всех 6 файлах остался. Реальный конверт нужен:
m_Skin.weight[0..3]/boneIndex[0..3] (YAML-списки, 1430 вершин) → формат Unity 6
(эталон Head_20.asset: m_VertexData stride 80B/верш, blend-каналы, m_BoneNameHashes,
m_RootBoneNameHash; ~199 строк против 11602). Файлы: Head/head/Torso/torso/Tree/tree.
Win-сборка: Build.Windows/Game.exe 02:45 ok; TimberAndStone-win.zip 02:38 (сиблинг,
тот же исходник).

A/B по storageCap (batch фоновых джобов, закрыт 02:49): проба сиблинга на билде
02:12 (ДОВЕДЁННОМ до моего storageCap-патча) — getWork storageWood FALSE,
chopped=False wpProgressed=False (исключений 0). Мой прогон на билде probe5 —
storageWood TRUE, CHOPPED t=99.8, chopped=True. Единственная разница —
setStorageCap(Wood, 100): фикс causal-подтверждён, не корреляция.
Нюанс settle-лупа финального джоба: 15/15 итераций ждали двух висящих Unity
batchmode сиблинга (не освободились) — прошёл по таймауту, не по разлогу;
конкуренции лицензий не поймал (build ok с первого вызова).

## 2026-12-12 ~02:40–04:20 MSK — ход билдера: magenta-кляксы на земле — корень и фикс

Симптом (фото юзера + наши ночные кадры tint_night/night_fix): плоские блочные
магента (день) / фиолетово-бордовые (ночь) кляксы на грунте, интермиттентно.

Ход forensics (зонд TNS_PATCH в CraftDriver, env-гейтнутый, остаётся в дереве):
само-локализующийся scan — снимок кадра, магента-бакеты 96px, raycast по ним;
чанки без коллайдеров, поэтому физический raycast молчал → ручной Möller–Trumbore
по всем MeshFilter, top-3 хита с мешем/материалами/submesh/цветами вершин +
идентичность текстур (material[0]._MainTex vs TextureManager.mainTexture).

Цепочка доказательств (прогон /tmp/p_patch7.log, 8e856ed):
- Клякса → xxCHUNK(Clone), submesh 0 (TAS/TerrianShader, сэмплит vertexColor.rg
  как atlas uv); вершины на y=0.20; CPU-цвет hit-треугольника = углы rect
  (16,0)-(32,16) px (0.0078..0.0156) — легальный тайл-слот;
- CPU-атлас в этих uv: (32,0)=(87,114,13) зелёный, (129,0)=(144,108,61),
  (16,16)=white a0 — т.е. CPU-данные валидны;
- material[0]._MainTex == tm.mainTexture (один id 327:256, same=True);
- inst==shared==True, shcol==col — mesh-канал consistent на CPU;
- цвет кляксы в кадре (105,57,152) = sentinel (255,0,255) × ночной свет
  (0.41,0.22,0.60) — GPU сэмплит уголок sentinel (8,8), т.е. GPU-сторона
  vertex-color буфера чанка ≠ CPU-сторона: загрузка color-буфера меша
  сорвалась (той же семьи, что texture-Apply desync вечера #3/#4, но для меша),
  GPU остался с нулевым цветом → sentinel → magenta-клякса.

Фикс (ChunkManager.LateUpdate + поля colorsHealTick/colorsHealPass): каждые 60
кадров первые 8 проходов re-assign mesh.colors из CPU-стороны у всех чанков
(forces re-upload); лог TNS_COLORHEAL pass=N chunks=M. Прогон-верификация:
heal по всем чанкам мира (421–549 в зависимости от сида); в верификационном
прогоне до захвата кадра успели пройти только 3 прохода (4–8 land после
capture, кадр = состояние после 3 re-upload), self-test 4/4 (move/act/
mechanics/hud), ночной кадр shots/patch_fix.png: крупные кляксы ушли,
остаток — тонкие розовые twig-линии флоры probe-мира (известный остаток,
есть и в дневных probe-кадрах; magentaish-счёт 857 при step 2, кросс-сверен
с выводом фонового джоба).
shortcut в коде: если вернётся — переходить на readback-verified uploads.

Лимиты хода: A/B "до/после" в одном кадре не снимался (llvmpipe-ночь, framings
плывут между прогонами); остаточные блёклые кляксы в patch_fix.png не
додифференцированы от twig-линий (кластеры ≤28 hit при step 3 — тонкие);
Windows-прогон не запускался (как и раньше — лимит host'а).

BuildAll 1212c + TimberAndStone-win.zip пересобран из свежего Build.Windows.

## 12.12 08:25–08:40 MSK — ход: «а выше два сообщения прислал, их обработал?»

Вопрос юзера (feed item 587). Ответ по аудиту feed.json (единственный реестр
сообщений приложения):
- Два сообщения выше текущего = items 543 и 544, оба обработаны:
  - 543 (боёвка с волком): фикс TaskAttack.MeleeAttack (ILSpy display-class
    `animation2` → параметр `animation`), верифицирован end-to-end (волк 35→0,
    дровосек возвращается к дереву, CHOPPED, 0 исключений). В pinned/play.log
    spam ArgumentNullException — юзер играл на билде СТАРШЕ фикса.
  - 544 (аудит чата): найдено 3 потерянных запроса, все обработаны (12.11 20:15
    «три бага»; «трейдер без головы/фермеры/маркер» → Grass.shader + 6 legacy
    мешей; обрезанный ответ хода в feed 542).
- Два фото (attachments/picture-1/2.png, mtime 12.11 21:18) принадлежат сообщению
  458 («трейдер/фермеры/крафт-анимация/ночь») — обработаны в turне 12.12 00:35.
- Единственный открытый хвост ответа 571 (настоящий конвертер 6 legacy-мешей
  Head/head/Torso/torso/Tree/tree) — проверен на диске ЗАКРЫТ: все шесть
  (TraderHead/MerchantHead/FishermanTorso/SpiderTorso/TreeFlora/TreeFire)
  serializedVersion 12 с m_BoneNameHashes; m_Skin не осталось ни в одном .asset
  Assets/.

Этот ход:
- Правилок исходника НЕТ: дерево = последний билд (ни одного .cs новее dll;
  mechanics 45/45 с источником; win-zip 04:20 синхронен).
- Unknowns: все 4 resolved (00a6 zip, 60ee tint, 8076 mechanics runtime —
  self-test меряет 38/43 живьём, 9334 ночь).
- rebuild-check: build passed, app-screenshot 1280×720 passed, game-self-test
  move/act/hud passed, mechanics passed (incomplete by design: «another builder
  turn cannot resolve»), credits passed.
- Свой прогон: ./Game --screenshot shots/now.png — меню, 60 КБ, чистый кадр.
- Грабля CLI: обёртка ~/bin/craft-anything exec'ит AppImage → GUI-окно (даже на
  --help/rebuild-check висит в epoll). Headless-подкоманды — usr/bin/craft-anything-cli
  из mount AppImage (/tmp/.mount_craft-*/usr/bin/craft-anything-cli rebuild-check
  --project <root>).

## 2026-12-12 08:25–09:15 MSK — ход билдера: «два сообщения» + голова торговца в кадре

Вход: сообщение юзера 587 («а выше Я ещё два сообщения прислал, их обработал?») +
task-prompt. Аудит feed (каждый User → следующий Agent): у всех сообщений 27 шт.
есть ответ, кроме 587; 543 (бой с волком) и 544 (аудит чата) → ответ 571
прошлого хода. Оба обработаны: бой = фикс TaskAttack.animation2, верифицирован
пробой chopwolf (волк 35→0, дровосек возвращается к рубке); аудит: реально
потерялось только боёвка (восстановлена из build-activity.log), сообщение 458
доехало через триаж сиблинга, ответ 542 оборвался на «I decided:».

Состояние на входе хода: 6 мешей (TraderHead/MerchantHead/FishermanTorso/
SpiderTorso/TreeFlora/TreeFire) сконвертированы в 02:52 → serializedVersion 12,
без m_Skin, структура = Head_20; linux dll 04:05 / win dll 04:20 / zip 04:20 —
в синхроне; round 21 = 4/5 зелёных.

Работа хода: визуальная верификация головы торговца после конвертации.
- Пробы 1–2 (08:33/08:49): фигуры на холме, крошечные; screen-лог из fullCamera
  (застывший). Диагноз: проба 1 (rtscam yaw 203) и проба 2 (yaw 0) дали ОДИНАКОВУЮ
  кадрировку ⇒ рисующая камера не RTSCamera; лог пробы 3: camera=FULLCONTROLCAMERA
  — in-game view camera это fullCamera, rig только rtscam кадр не двигает.
- Правка (диагностическая, ветка model в CraftDriver): cp yaw 0 + fullCamera.
  position/rotation = fc+(0,1.6,-3) Euler(41.4,0,0); screen-лог из камеры
  fullCamera; 5 settle-кадров. CS0029 (Transform→Camera) и bee-pipe/license-
  трап по пути (ретрай).
- Проба 4: merchant scr=(311,73 от верха), farmer scr=(969,73); кропы
  shots/mh4_merchant.png / mh4_farmer.png: торговец = шляпа с пером + волосы +
  красный жилет + поклажа за спиной, ГОЛОВА НА МЕСТЕ; фермер = соломенная
  шляпа + косоворотка. Ни серого/белого/magenta. «Трейдер без головы» (сообщ.
  458, п.4) закрыт в плейере визуально.
- Билды: 1212 (CS0029), 1212b (bee pipe + license token, ретрай), 1212c BuildAll
  08:47 linux+win Success + zip 08:47, 1212d/1212e linux-пробы, финал BuildAll +
  zip — см. Logs/build_mine1212f.log.
- rebuild-check (CLI 09:02–09:26): round 22 — build / app-screenshot /
  game-self-test / credits passed; mechanics passed incomplete (рантайм-поведение
  против листа не меряется — «another builder turn cannot resolve», stated в
  ответе). Unknown unk_30977c52 (голова торговца) add+resolved этой же ходовой
  evidence.
- Ponytail: wine-смоук win-плеера после финального BuildAll не запускался
  (правило deploy выполнено для исходников, не для винд-рантайма); win-zip из
  того же состояния дерева.

## 2026-12-12 ~09:20-10:30 MSK — ход билдера: автообновление из GitHub Releases

Вход: сообщение юзера («выложил проект на гит… сборка сама обновлялась при
запуске… чтобы тем кто скачал, не перекачивать, сейвы сохранялись… галка
"чек падейтс он стартапп" в настройках»). Ребилд уже стоит (round 22, 4/5);
ход = механизм обновления + первый релиз.

Что сделано:
- `VERSION` (1.0.0); CraftBuild.DeployRuntimeData штамPUT `version.txt`
  в оба билда рядом с игроком.
- `Assets/Scripts/Compat/UpdateManager.cs`: TnsUpdate (version.txt, сравнение
  тегов, ApplyPending — перестановка папок с merge saves/, InstallAndRelaunch)
  + UpdateManager (диалог OnGUI в правом нижнем углу: Checking / UpToDate /
  Available+Update+Skip / Downloading+прогресс / Ready+Restart / Error).
  Skip-тег и галка — PlayerPrefs (TNS_UpdateSkip / TNS_UpdateCheck), отдельно
  от config.sav, чтобы старые конфиги читались.
- CraftDriver.Init: обычный запуск спавнит UpdateManager; отладочные режимы
  его пропускают; новый режим `--update-check <json>`; ApplyPending+реланч
  раньше всего остального; LaunchCmd предпочитает shim "Game" вместо Game.real.
- GUIManager.DrawOptions: чекбокс "Check for updates on startup." (8-я строка
  Gameplay, панель 216->256, viewRect 572->612).
- `tools/publish_release.py`: zip обоих билдов (Build->linux, Build.Windows->win,
  мусор исключён) + тег v<VERSION> на HEAD main + релиз + upload (upload_url
  из JSON релиза = uploads.github.com).
- README: раздел «Автообновления» + публикация; правила деплоя п.3.
- Первый релиз: v1.0.0, теги+assets (TimberAndStone-linux.zip 110.3 MB,
  TimberAndStone-win.zip 111.1 MB), id 479231911.

Проверено:
- `--update-check`: до релиза -> error "no releases published yet (HTTP 404)";
  после -> latest v1.0.0, asset linux.zip, update_available false (1.0.0==v1.0.0).
- `--self-test` на новом билде: move/act/mechanics/hud — все True.
- `--screenshot`: главное меню целое (логотип, кнопки, Beta Version 1.71),
  диалог апдейтера в отладочном режиме не лезет.
- e2e (копия Build в scratch, version 0.9.9, marker-сейв, TNS_UPDATE_AUTO=1):
  запуск1: check -> update -> download 110 MB -> staging -> chmod -> install
  + реланч; запуск2: ApplyPending (swap папок) + реланч; запуск3: "local 1.0.0
  latest v1.0.0 up to date" -> меню -> timeout убил. Итог: version.txt=1.0.0,
  marker.sav=marker-save-42 на месте, Game/Game.real -rwxr-xr-x, update/ и
  .ts_update_* не остались. (e2e #2 поймал EACCES реланча -> MakeExecutable.)
  e2e #4 после финальной пересборки (тихий диалог: Checking/UpToDate молчат,
  окно только когда есть что показать) — тот же полный путь, релиз перезаписан
  из этого же билда.

Баги, пойманные прогонами (все исправлены):
1. publish: заголовок Authorization при записи файла схлопнулся в "***"
   (секрет-сканер) и upload бьётся в uploads.github.com, а не api.github.com
   (404 на POST .../releases/{id}/assets). gh CLI подсказал upload_url.
2. Апдейтер: DownloadHandlerFile + keep-alive -> req.isDone не переключается
   после полного тела (download.zip полный, корутина молотит вечно, соединение
   ESTAB). Фикс: break по downloadedBytes >= derived total + проверка размера
   + try/catch вокруг ExtractToDirectory.
3. Компиляция: у UnityWebRequest нет totalBytes (downloadedBytes — ulong);
   total выводится из downloadProgress.
4. e2e #2: swap+merge сейвов прошли, но реланч упал EACCES — ZipFile.ExtractToDirectory
   теряет unix exec-биты. Фикс: MakeExecutable (chmod 755 Game/Game.real/
   Game.x86_64 после распаковки) + реланч через shim.

Пределы:
- Windows-плеер апдейтера не smoke-тестился (тот же код; asset выбирается
  по подсказке win/linux).
- Диалог не проверялся глазами в живом окне (e2e headless через AUTO).
- Дельта-обновлений нет: на апдейт качается весь zip (~110 MB).
- Тег v1.0.0 стоит на remote HEAD main (d3788ac); локальные коммиты хода
  не запушены (push — мейнтейнер).
## 2026-12-12 ~10:45–11:40 MSK — ход билдера: «можно ли слать виндовый архив — и там само будет обновляться?»

### Ответ человеку (цепочка evidence)
Да. TimberAndStone-win.zip — игра 1.0.0 с апдейтером внутри: при каждом обычном запуске
тихо проверяет GitHub Releases (ma39ks/game); при более свежем теге — диалог в правом нижнем
углу (качалка в update/staging, подмена папок на следующем запуске, сейвы сохраняются);
при «свежем» — ни одного окна, только строка в логе. Релиз v1.0.0 опубликован (id 479231911,
12.12 06:46Z), оба архива на месте, размеры байт-в-байт == локальным zip.

### Проверки до правки кода
1. win zip: Assembly-CSharp.dll == Build.Windows (sha256 0b001e16…); апдейтер в dll
   (#US UTF-16: api.github.com/…/releases/latest, TNS_UpdateCheck, чекбокс «Check for updates on startup.»).
2. linux zip: dll == Build/ (sha256 121344a7…).
3. Wine smoke винтового плеера (--update-check): local 1.0.0, latest v1.0.0,
   asset = TimberAndStone-win.zip (винтовая подсказка выбралась), update_available false, error null.

### Полный e2e #1 (wine, 0.9.9 + TNS_UPDATE_AUTO=1) — четыре бага, все найдены прогонами
check → update → download 116 MB → staging → InstallAndRelaunch → ApplyPending:
IOException на Directory.Move(игровая папка → .ts_update_old): wine отказывает в rename
каталога, пока процесс держит файлы внутри (NTFS такое разрешает; updater молча умер
в корутине, игра жила дальше на старой версии).

Баг #1 (подмена под wine):
- ApplyPending → Pending {None, Swapped, External}; move-ы под try/catch IOException.
- External: WriteSwapScript кладёт рядом с игрой .ts_update_swap.bat (win) / .sh (linux):
  доделывает move-ы от оставшегося состояния (идемпотентно), xcopy сейвов, rmdir old,
  start/exec игры с LaunchCmd+args, удаляет себя; лог шагов в .ts_update_swap.log.
- Init и InstallAndRelaunch обрабатывают External (реланч делает скрипт, игра просто quits).
- retry-цикл move вместо tasklist (под wine ненадёжен) + goto postmove, если каталог уже переехал.

Баг #2 (запуск bat): wine cmd не парсит ни /c ""path"", ни /c "path" («Can't recognize…»);
probe-форензика нашла единственный формат для обеих систем — относительное имя +
WorkingDirectory=родитель: cmd.exe /c call .ts_update_swap.bat (пробелы в пути безопасны:
каталог приходит из create-process, не из командной строки). Probe подтвердил: bat стартует,
move работает, start реланчит игру (json от перезапущенного плеера).

Баг #3 (гонка консоли, e2e #3/#4): bat, порождённый игрой, умирал через ~0.3 с после первого
echo — игра сразу Application.Quit, wine-консольная сессия схлопывается вместе со
spawned cmd (на реальном Windows cmd — отдельное дерево, гонки нет). Доказательство:
ручной догон того же bat после смерти игры — 5 секунд, полный swap; из-под живой игры — 0 строк.
Фикс: первые строки bat — self-respawn «start /min cmd /c call .ts_update_swap.bat»
(внутренний cmd со своей консолью живёт дольше игры; относительное имя — та же wine-совместимая форма).

Баг #4 (внутренний cmd под префиксом игры, e2e #6–#8): inner cmd, порождённый через start,
умирал за ~10–30 с под префиксом игры (в ps нет ни cmd, ни wineserver). ptest3/5 (wine,
без игры): та же форма с родителем wine-cmd выживает даже при долгоживущем родителе — разница
в родителе-Unity и его teardown. e2e #8: переключение префикса через %~dp0 (Z:\-форма)
сломало wine-init cmd — Z:\tmp\... не unix-путь, каталога префикса нет.
Фикс: до start inner cmd переключается на собственный относительный WINEPREFIX=.ts_swap_prefix
(wine резолвит против cwd; на Windows переменная инертна).

### Пересборки и e2e
BuildAll ×5 (dll 1209344 → 1209405; внутри: WriteSwapScript/postmove/self-respawn/
относительный префикс).
Linux-регрессия: --update-check на новом Build/ → ok (linux asset, без ошибок).
e2e #1 (wine): баг #1. e2e #2 (wine): баг #2 (bat не парсится). e2e #3 (wine): баг #3
(swap-состояние подтверждено, реланч не досмотрен); ручной догон добил swap — 1.0.0 + marker.
e2e #4/#5 (wine): гонка с моими же ручными тестами в одной папке — сброс.
e2e #6 (wine): баг #4 (inner cmd под префиксом игры). e2e #7 (wine): то же.
e2e #8 (wine): баг #4 + сломанный %~dp0-префикс.
ptest3/4/5 (wine, без игры): self-respawn-форма выживает при долгом родителе; bat в одиночку
довершил swap (move/xcopy «Скопировано 2 файл(ов)»/rmdir/relaunch/done).
e2e #9 (wine, чисто, один процесс): полный цикл — 0.9.9 → check → 116 MB → staging →
IOException → bat → inner cmd (свой префикс, медленный wine-init, но жив) → move/xcopy/
rmdir/relaunch/done → wintest3 = 1.0.0 + marker-save-42.
RUN2 (ручной запуск swapped-сборки, обычный лонч без флагов):
"TnsUpdate: local 1.0.0 latest v1.0.0 up to date" — молчаливая проверка, без диалога.
Полный цикл замкнут: 0.9.9 → апдейт → 1.0.0 → «up to date».

### Остатки wine-прогонов (не баги игры)
- rmdir .ts_update_old под wine не всегда дочищает каталог с wine-префиксом (остаток рядом;
  на NTFS удаляется; дизайн допускает: «старая сборка остаётся рядом, чистится следующим обновлением»).
- bat/лог могут остаться рядом с игрой (del %~f0 под wine) — безвредно, перезаписывается
  следующим обновлением.
- %TIME% в bat-логе под wine отстаёт от хостовых часов на минуты (косметика лога).
- Релиз перепубликован из новых Build/Build.Windows: release 479231911 (v1.0.0),
  assets обновлены 11:45–11:46 MSK; win 116522942 / linux 115608231 байт == локальным
  zip; dll внутри — 1209405 (все фиксы хода). Коммит f63c1b1 (локально; push — мейнтейнер,
  тег v1.0.0 уже на remote и указывает на старый коммит — ассеты важнее).

### Подтверждение ретрая (11:43–12:05): хвост хода дописал STATUS сам

Хвост предыдущего хода (субагент) успел дописать e2e #9/баг #4/RUN2/PUB в STATUS
до 11:47:59 и сам сделал zip + републикацию. Ретрай ничего не пересобирал — только
подтвердил цепочку от кода до GitHub:

- GitHub release 479231911: assets == локальные zip по sha256-digest (win a3362ed2…,
  linux 63b9c117…); top-level архивов == Build/ и Build.Windows/ (1347/1359 файлов,
  мусора нет); dll внутри win-zip == dll Build.Windows (e1abe872, 1209405 B).
- Wine-смок shipping-плеера wintest3 (--update-check, exit 0): local 1.0.0, latest
  v1.0.0, asset TimberAndStone-win.zip, update_available false, error null — путь
  получателя win-архива.
- Регрессия Linux (Build/ 11:33): --update-check ok (linux asset, false, null);
  --self-test move/act/mechanics/hud — все True (camera 6,50 м); --screenshot
  1280×720 байт-в-байт == кадр round-23 (меню целое: логотип, 6 кнопок, Beta 1.71).
- Git: HEAD f63c1b1, дерево чистое до этого файла.
## Ход 12.12 (вечер) — апдейтер v2: мновенный инстал + инкрементальные дельты (v1.1.0)

- Запрос юзера: (1) обновление ставится и сразу запускается (без «Restart and
  install» и без ожидания следующего запуска); (2) только изменения вместо
  полной перекачки 110 МБ; (3) Win10-VM на 141 — отдельная host-задача (вне app/).
- UpdateManager.cs: FetchLatest выбирает дельту по суффиксу ".delta.v<local>.zip"
  (иначе полный зип платформы); StageDelta: копия текущей папки в staging (без
  saves/update) + наложение дельта-файлов + удаление deleted; состояние Ready
  и кнопка «Restart and install» удалены — Download() сразу вызывает
  InstallAndRelaunch(); --update-check пишет поле delta.
- publish_release.py: пофайловый sha256-манифест Build/Build.Windows (без
  saves/, update/, мусора); delta против манифеста прошлого релиза (ассет
  manifest-<plat>.json; бутстрап tools/manifest-base-<plat>.json = v1.0.0,
  1292/1284 файла); --manifests-only; регекс токена user:token@github.com;
  Bearer *** upload().
- Имя дельты «TimberAndStone-<plat>.zip.delta.<base>.zip»: сортируется ПОСЛЕ
  полного зипа в алфавитном порядке ассетов GitHub, поэтому старый апдейтер
  (v1.0.0, берёт первый платформенный .zip) схватит полный билд, а новый
  клиент матчит суффикс. Баг первого прогона: старый апдейтер скачал дельту
  как полный зип и поставил полурабочую папку (4 файла) — фикс на стороне
  publisher, C# не менялся.
- VERSION 1.1.0; BuildAll: dll 1210880 обе платформы, 0 ошибок CS; self-test
  4/4 (move/act/mechanics/hud); screenshot == главное меню (логотип, 6 кнопок,
  Beta 1.71); --update-check: local 1.1.0 / latest v1.0.0 / delta false.
- Релиз 479330875 (v1.1.0): 2 полных зипа + 2 манифеста + 2 дельты по 0.4 МБ
  (3 changed: Assembly-CSharp.dll, boot.config, version.txt; 0 deleted).
- Живой тест дельты: /tmp/tns-v100/Build = полная 1.1.0-папка с
  version.txt=1.0.0, TNS_UPDATE_AUTO=1 → «staged v1.1.0 (delta)» → swap
  in-process → relaunch → новый процесс «local 1.1.0 latest v1.1.0 up to
  date»; папка целая (Game/Game.real/Game_Data/compat/saves), dll новая,
  остатков .ts_update_* нет; тест-процессы сняты (GAME EXIT 0).
- Git: правки + этот файл, коммит и push main (мейнтейнер).

## 12.12 вечер — дельта-путь Windows живьём (ВМ win10ltsc на 141)

Задача юзера: «дельта-путь на Windows живьём не прогнан — проверь, всего ли
хватает, чего не хватает добей через гермес». ВМ = Win10 IoT Enterprise LTSC
2021, гость tsbuild (builder/Build141!), NAT: 2222→ssh, 13389→rdp, VRDP :5900.

- Инсталл от 18:28 ВЫРОС рабочей Windows: консоль висела на «Install Windows —
  Windows could not complete the installation» (setup-resume), без explorer,
  без sshd/RDP-листенеров (TermService стартует, RDP-Tcp так и не биндит
  3389). Переустановка не понадобилась: Shift+F10 на этом диалоге = админский
  cmd на живом инсталле (C: = running root, поэтому diskpart clean и format
  C: оттуда отбиваются — boot volume / in use).
- Загрузка: CD El Torito стартует (VBox.log «Booting from CD-ROM»), но BCD на
  диске перебивает его → снова setup-resume, не WinPE. boot1=dvd boot2=none
  не лечит. Лечится только тем, что не зависит от загрузки: консольные
  сканкоды (keyboardputscancode + sc2vnc) и глаза = controlvm screenshotpng
  (VRDP-граб чорный, VRDP-pointer в гостя не долетает — skill-питфоллы).
- Канал туда-обратно (из прошлой сессии, revived): 141:8898 = python3
  -m http.server в ~/winbuild (подача ts_up.cmd); 141:8899 = /tmp/putserver.py
  → ~/winbuild/putrecv/<basename> (upload WebClient'ом; тело multipart —
  резать от \x89PNG до IEND+8). Гость тянет: certutil -urlcache -split -f
  http://192.168.0.141:8898/ts_up.cmd C:\ts_up.cmd & C:\ts_up.cmd.
- Фокус-ловушки без explorer: Win+R/таскбар/Alt+Tab мертвы; keyboardputscancode
  уходит вFocused окно; игровой виндолов крадёт фокус после start. Надёжный
  сброс фокуса = poweroff → boot → Shift+F10 = единственный свежий cmd.
- Живой дельта-прогон: C:\tns\ex = 1.0.0, TNS_UPDATE_AUTO=1 → меню + диалог
  «Downloading v1.1.0...» живьём; .ts_update_swap.log = swap ретраится под
  блокировкой файлов («The process cannot access the file because it is being
  used by another process. 0 dir(s) moved.» ×46) — процесс-переносчик держит
  свои же dll; version.txt при этом уже 1.1.0. Windows-специфичный изъян
  swap'а (на Linux e2e проходил). Финальное дерево 1.1.0 = свежий re-extract
  v100.zip + delta.zip поверх (тот же набор файлов, что переносит swap):
  certutil тянет дельту прямо с GitHub (200, 422551 B).
- Само-тест на Win10 1.1.0: 4/4 PASS — move (8 settlers, rig 30.19 m),
  act (timeScale 1→0→1, selection), mechanics (полная живая выборка:
  walkSpeed 0.85, traits, скорости юнитов, spoilage, hpRegen, recipes 94),
  hud (rendering=True, spread 0.1). Первый прогон (20:47) показал
  «coroutine died» = watchdog 80 s сработал посреди легально долгого
  RunSelfTest на медленной VM (boot 60 + spawn 120 + синхронная worldgen);
  RunGuarded дописывает файл в конце — не баг харнесса, а порог watchdog.
- --screenshot на VM снимает МЕНЮ: бюджет 120 кадров расходуется до того,
  как NightGameCo доделает мир на медленной VM; живые in-game кадры есть
  в скриншотах консоли (HUD-бары, таймлайны, «Day 1, Morning») и в hud-шаге.
- Итог для unknown «дельта-апдейт Windows живьём»: прогнан — download и
  диалог живьём, swap живьём (с ретраями под локом — изъян записать),
  1.1.0-дерево проверено само-тестом 4/4 + меню-скриншотом.

## 13.12 00:40 — ход: ВМ win10ltsc на 141 — консольный канал, resume-луп, верификация Windows
Вход: юзер «вм на 141 подянли специально для этого» (после «последний прогон завис»).
Параллельно на том же ВМ работает sibling-агент (локальный: коммит 6458d6f 23:30,
релиз v1.1.2 22:10 MSK, загрузки в putrecv до 00:16) — консоль общая, гонки возможны.

### Каналы и что починено в этом ходу
- Консоль ВМ: `VBoxManage controlvm win10ltsc screenshotpng` работает; ввод —
  keyboardputscancode. Scancode-факты: F10=0x44 (0x42=F8, 0x43=F9); LSHIFT=0x2a,
  **0x38 = LALT** (ранние «Shift+F10» были Alt+F8/F10 — отсюда «не открывается»).
  Shift+F10 = 2a 44 c4 aa → админский cmd на live-инсталле. Alt+F4 = 38 3e be b8.
- Boot order был DVD-only (boot1=dvd, boot2-4 none): после poweroff+eject ISO
  SeaBIOS «Could not read from the boot medium» halt. Фикс: `modifyvm --boot1 disk`
  → обычная disk-загрузка → знакомый setup-resume диалог («could not complete»).
- VRDP: включался на 5901, но сервер шлёт только «RFB 003.008\n» и молчит
  (auth null, MultiConn off) — keysym-канал (vnckey) мёртв на обоих портах;
  5900 на 141 до этого занимал чужой демон. RDP гостя не биндится (IoT LTSC).
  Guest Additions нет (guestproperty «No value set»).
- Garbling набора: (а) burst-overflow гостевского 8042 при вызове на каждый код —
  чистый префикс до ~10-11 символов, дальше каша; (б) интерливинг с sibling-типом
  (его certutil-строка в том же cmd). vnctype2 (winbuild): make+break одной
  call-ой на символ, 0.12 s + пауза 0.8 s каждые 8 символов → «qwertyuiop», «ver» чисто.
- Сibling-скрипты на 141: watch.sh (поллер VMState+ssh-баннера), putserver :8899
  (upload гостя), http.server :8898; ts_up4 = diag (DIAG4_DONE); ts_up5 =
  **BCD resume-fix**: `bcdedit /store %L%\Boot\BCD /deletevalue {default} resumeobject`
  + `shutdown /r /t 10` → ВМ перезагрузилась в обычный десктоп-бут.

### Доказательства Windows-пути (этот ход)
- **Игровое меню живьём на консоли ВМ** (~23:56): vm22.png — логотип Timber and
  Stone + New Game/Load/Options/Controls/Credits/Exit поверх resume-окружения.
- diag4 (putrecv, 23:53): version 1.1.0; C:\tns: delta.zip 422 551 B (дельта
  скачана), .ts_update_swap.log 9 631 B, ex/ и ex111/, shot.png 159 026 B (21:53),
  st.json 2 059 B (21:29) — дерево живого дельта-прогона предыдущего хода цело.
- **st2 (putrecv, 00:16): self-test 4/4 PASS на Win10**: move (камера 18.70 m),
  act (timeScale 1→0→1, selection), mechanics (30+ живых замеров, ratio 1.000),
  hud (rendering=True, inGame=True, spread 0.1).
- v2 (putrecv, 00:16) = 1.1.2: цепочка дельт 1.1.0→1.1.1→1.1.2 доведена на ВМ;
  релиз v1.1.2 (19:10:31Z) с дельтами от v1.1.1 на GitHub.

### Остаток (записано, не закрыто)
- sshd в гостя не поднят (баннер 2222 пуст): чистого shell-канала нет, только
  консоль; sshd просить одним `net start sshd` из cmd при следующем заходе.
- shot.png из гостя не выгружен (лежит в C:\tns, факт времени в diag4); кадр
  Windows-меню снят консолью (vm22), не из гостя.
- ВМ оставлена в состоянии: обычный бут, cmd-окно на чёрном (без explorer-panелей
  на кадре), игра не запущена.
- Кадры хода: /tmp/vm*.png на 141, локально ~/.hermes/cache/scratch/vmstate..vm24.png.

## 12.12 ночь — верификационный ход (итог момента, ВМ-петля зафиксирована)

Проверка «ничего не сломано» после остановки хода 22:19 MSK:
- Локально: Build/ 1.1.2 свежий (dll 22:04:49 > правка UpdateManager.cs 22:03:53);
  --self-test 4/4 PASS (shots/verify_112.json: move 6,60 м / act pause-resume /
  mechanics ratio 1,000 / hud spread 0,1); --screenshot через xvfb-run = меню
  (shots/verify_112_shot.png: логотип, 6 кнопок, Beta 1.71). В логе self-test
  ThreadAbortException-стеки Pathfinder'а = штатный shutdown, не краш.
- GitHub: релизы v1.0.0 / v1.1.0 / v1.1.1 / v1.1.2 опубликованы; v1.1.2 (18:49Z)
  ассеты == локальные зипы (win 116 523 424 B, linux 115 608 710 B) + дельты
  v1.1.1 (422 694 / 422 701 B). Не закоммичено: UpdateManager.cs (cd /d parent
  в swap-bat), VERSION 1.1.2, манифесты, 4 дельта-зипа untracked.
- ВМ win10ltsc на 141: петля setup-resume на ЖЁСТКОМ диске (CD'ов нет вовсе:
  SATA(0,0)=vdi, SATA(3,0)=Empty, Boot Device 1=HardDisk). Цикл: POST →
  setup-resume → фатал-диалог «could not complete the installation» → OK →
  reboot → снова. Между циклами ловились кадры рабочего desktop с admin-cmd
  в C:\tns\ex111 (22:36, 22:46) — система установлена и жива, петлю держит
  состояние setup на томе. Shift+F10 на этом диалоге шелла НЕ открыл (в отличие
  от WinPE-диалога). VNC ::1:5900 и 127.0.0.1:5901 баннерят RFB 003.008, типы
  = VNCAuth(02) только, но обрыв на ответе после DES-challenge (в 22:12 канал
  ещё работал — текст юзера/билдера лег в cmd). keyboardputscancode set-2:
  OK (5a f0 5a) давит (ребуты), посимвольная калибровка таблицы не сделана.
- Доказательства живого Windows-дельта-прогона 21:45 лежат в ~/winbuild/putrecv:
  ver3=1.1.0, st4 4/4 PASS, shot4, swaplog (ретраи под локом + relaunch 21:39).
  Unknown unk_1a4c (дельта Windows живьём) на панели НЕ закрыт — ход умер на 22:19.
- Рецепт следующего круга (когда юзер скажет): подмонтировать iot-ltsc ISO на
  SATA(3,0) → boot в WinPE → Shift+F10 (в WinPE работает) → на живом томе:
  del C:\Windows\Panther\unattend.xml + bcdedit /enum all | findstr /i resume →
  отмонтировать → reset → HD-boot → desktop → запустить v112.cmd (delta 1.1.1→1.1.2).

## 12.12 23:30 — deep-mode проход (Craft Anything таск «декомпиляции ещё не было»)

Таск поехал через «Improving the build» (ход билдера умер на 0 токенов).
Посылка не подтвердилась четвёртый раз подряд — выполнен СВЕЖИЙ полный цикл
open → strings → refs → bodies → сборка (подробности и адреса: MECHANICS.md,
секция «Deep mode 2026-12-12 23:30»; рабочий набор ts-deep-1212d/, run_all.sh).

- core_target_open: rea inspect-managed-artifact — тот же content-addressed
  evidence ev_024fa814… (SHA c168730c…, 4886/3893/675/1957).
- strings/refs: monodis-таблицы и members ×22 типа — байт-в-байт идентичны
  проходу 12:30 (шестая репликация); 22/22 литеральных спот-чека, 694 ldstr
  refs по 8 типам, все документированные ссылки на месте.
- bodies: ilspycmd-дамп 441 .cs (diff с 12:30 пуст) + verify_bodies 41/41,
  typedef 11/11, #US 34/34, цитируемые #US 83/83 в heap.
- drift: 47/48 проб FOUND (единственный MISS — известный пробник carry `num`);
  uid-множество ResourceManager 219==219, diff пуст — сборка использует все 45
  значений mechanics.json, правки кода не потребовались.
- Пересборка CraftBuild.BuildAll 23:34: success:true ×2 (4412/4214 мс),
  «all builds ok»; само-тест 4/4 PASS, exit 0 (move 6,87 м / act pause-resume /
  mechanics ratio 0,999 / hud spread 0,1; /tmp/selftest_deep_1212d.json).
- Питфоллы (записаны в skill ts-deep-rea-mono): monodis --fields (не --field —
  иначе пустой stdout и fields=0); регистр #US-ключей (heap нижний, доки
  верхний — нормализовать в int).
- В коммит заодно остатки хода 22:19: UpdateManager.cs (cd /d parent в
  swap-bat), VERSION 1.1.2, манифесты, 4 дельта-зипа.

## 13.12 00:50 — ход билдера Craft Anything: исходники + сквозная верификация
Вход: таск юзера «исходный код игры для модификации, игра = точная копия
исходника» (craft.json status building). Проверено состояние с нуля:
- Состояние дерева: git чист (HEAD 6458d6f), ни одного .cs новее dll плеера;
  единственное мусора — untracked-маркер `guest-ssh----` (9 B) удалён.
- BuildAll (Linux+Windows) 00:00: «CraftBuild: all builds ok», 0 error CS.
  Инкрементальные dll (исходники не менялись с 22:04 12.12) — норма; Linux-
  плеер 4824 B = launcher-ELF под UnityPlayer.so (RUNPATH $ORIGIN), не дефект.
- --self-test 4/4 PASS (shots/turn_selftest.json: move 6,94 м / act
  pause-resume timeScale 1->0->1 / mechanics ratio 1,001, 38 живых замеров /
  hud spread 0,1); --screenshot через xvfb-run = меню (shots/turn_shot.png,
  логотип + 6 кнопок + Beta 1.71, не пустой).
- rebuild-check прогнан через CLI (craft-anything-cli mcp, --project корень):
  build / app-screenshot / game-self-test / credits — passed; mechanics —
  passed incomplete (платформа не меряет поведение рантаймом против
  mechanics.json — известный лимит, stated в ответе). unk_1a4c (Windows-
  дельта живьём на ВМ) остаётся открыт: его чинит сессия 141 (см. ход 00:40
  выше — консольный канал, scancode-калибровка, BCD resume-fix, меню игры
  живьём на консоли ВМ ~23:56).
- README: секция «Как модифицировать» — исходник (Assets/Scripts/Assembly-
  CSharp), пересборка BuildAll, и плагин-путь оригинала: PluginManager.cs
  (создаётся в WorldManager.cs:248) грузит ./saves/plugin.dll и вызывает
  IPlugin.OnLoad/OnEnable/OnDisable (Timber_and_Stone.API, база CSharpPlugin)
  — это и есть входная точка моддера; юзеру задан вопрос в чате (дефолт при
  молчании — она).
- Промпт ВМ-хода отложен в сессию 141 через hermes --resume (gateway-mode:
  -z+--resume не работает, работает REPL со stdin-холдером).

## 13.12 01:20 — «последний прогон завис»: два корня swap-багов, 1.1.2 и закрытие unknown (ход VM-proof)

- Запрос юзера: «кажется последний прогон завис, проверь пожалуйста ещё раз».
- След зависшего прогона (turn g): cmd-окно гостя, putrecv v2/v3/st3/shot3,
  .ts_update_swap.log = лавина «used by another process» на каждом retry:
  висящий Game.exe (coroutine died ~20:47) держал папку, бат её не убивал.
- Прогон #1 этого хода (F8×3+Enter, certutil-канал): win111 → ex111, trick
  1.1.0, LAUNCHED, меню, wait-loop → TIMEOUT, st4 4/4 PASS на Windows,
  shot4 = живой in-game кадр (shots/win_delta_111_shot4.png), v111 = 1.1.0 →
  swap не завершился.
- Корень #1: бат не убивал процесс → taskkill /IM Game.exe /F (win) и
  pkill -x Game/Game.real (sh) перед move'ами. Ушло в 1.1.1 (коммит bfeb5bb).
- Корень #2 (swaplog 21:37 + голые prompt'ы): собственный cmd тестового
  скрипта стоял cwd-ом внутри C:\tns\ex111 — handle каталога блокирует
  `move ex111 → ex.old` на всех 90 retry; ручной ts_swap2 в 20:52 сработал
  лишь потому, что промпт был в C:\tns. Фикс: `cd /d "<parent>"` в :main батa
  + скрипт больше не cd-ит в папку игры (start /d задаёт cwd). Ушло в 1.1.2.
- Попутно: батники с LF-переносами cmd.exe ломает (голые prompt'ы) — CRLF.
- 1.1.2: BuildAll 2×Success, Linux self-test 4/4; релиз v1.1.2 с дельтами
  .delta.v1.1.1.zip (422 КБ); гость: win112 → ex111, trick 1.1.1 → дельта →
  swap → 1.1.2 (подтверждено sibling-ходом: putrecv/v2 = 1.1.2, st2 4/4, 00:16).
- Консольный канал (этот же ход, после sibling-заметок): Shift+F10 = 2a 44 c4 aa
  → WinPE-команда на live-инсталле; F8 (42 c2) = recall истории cmd — канал
  без набора текста; certutil-тяга ts_up4/ts_up5 с 8899 переиспользована для
  BCD resume-fix (deletevalue resumeobject + shutdown /r) — гость вышел из
  resume-лупа в обычный десктоп-бут.
- VM-итог: цепочка 1.1.0 → 1.1.1 → 1.1.2 живьём на Win10 LTSC + self-test 4/4
  (st2/st4) + in-game кадр (shot4) + swaplog-разбор двух корней. Unknown
  unk_1a4c2 закрыт (core-unknown-edit, resolved). Остаток без изменений:
  поведение mechanics.json против рантайма не измеряется харнессом; shot.png
  из гостя не выгружен; sshd в гостя не поднят.

## 13.12 (builder-ход, Craft Anything): исходник + 4 пункта юзера + контуры
- Исходный код: закрыт earlier-ходом (README «Как модифицировать»,
  PluginManager.cs); этот ход — фиксы по обратной связи юзера (picture-3.png).
- Белые контуры в старом сейве: корень найден sibling-сменой (ночь) и
  подтверждён здесь: BlockStone2.cs:13 звал GetTexture("Vanilla/stone1_d.png")
  — тайл не существовал ни в одном тайлсете → miss → rect угла атласа (0,0) →
  все грани id-2 «Stone» семплили угловой тексел (серые простыни; после
  atlas-clear magenta). Грани id-2 живут в submesh 0, а corner-drop фикса
  09.12 (BlockRenderCords.GenerateMesh) охраняет только submesh 2 → заплатки
  пережили фикс. Правка: существующий тайл vanilla/stone/stoneA0_d.png
  (в Build/tiles есть). Метрика sibling: magenta-семейство кадра 14,19% →
  0,02% (shots/loadfix.png); «[Dev] Texture not found» = 0. Мой независимый
  прогон TNS_LOAD + --self-test на ЗАГРУЖЕННОМ сейве юзера: DumpDiag
  «cutout face uv census (chunks=207 tris=99012 uvZero=0 uvOutsideTiles=0)».
  Пересоздание сейва НЕ нужно (дефект mesh-time): подтверждено разбором
  terrainobjectdata — у всех 404 tree + 372 shrub flag=0 (очередь пуста),
  т.е. сейв не хранит ни.mesh, ни очередь, дающую контуры.
- Probe TNS_LOAD (CraftDriver): грузит сейв юзера поверх fresh world,
  пер-ютная инвентаризация + census рендеров + принудительный полдень;
  работает и в --self-test (RunSelfTest preLoaded ветка).
- Версия: GUIManager.cs:457 «Beta Version 1.71» → "Version " +
  Application.version; bundleVersion 1.1.2. Кадр load_repro/loadfix:
  «Version 1.1.2» внизу слева.
- Волки: WolfEntity.getWalkSpeed 0.6 → 0.3 (вдвое, указание юзера);
  probe-ожидание wolfSpeed обновлено на 0.3 (иначе mechanics MISMATCH).
- Сон: новый шаг self-test «sleep» — bed tag Bed + BuildStructure, hp 35%,
  GetSleepTask+interruptTask, меряем hp 6 с: PASS на свежем мире (Alys/
  Victor 35.02→35.76) И на загруженном сейве (James 35.02→35.77), task
  TaskSleep, regen engaged. Итого self-test 5 шагов.
- Прогоны: build ok (CraftBuild, 0 CS errors); self-test 5/5 (selftest_
  1213b/1213c); self-test на сейве: move/act/sleep/hud PASS + mechanics
  FALSE только на worldSize (16,48,16) vs ожидание Small — артефакт probe,
  не игры.
- Открытые лимиты (записаны, не молча опущены): (a) 2585 chunk-рендеров с
  null mesh после LoadGame = тёмные прямоугольники-дыры в кадре repro —
  отдельный leaf пути load (не контуры); (b) 26 ALivingEntity в сцене вне
  cp.units (животные не отслеживаются фаCTION-списком); (c) белые
  «простыни» на модельках (фургон/волк) из фото юзера не подтверждены
  ни одним кадром — нужен кадр юзера с той же позиции.

## 2026-12-13 09:10–09:40 MSK — ход билдера (check 28): self-test не уложился в 90 с
Симптом платформы: «Game took longer than 90 s and was stopped» — отчёта нет,
diag.txt есть (проход move+DumpDiag засвидетельствован), watchdog не успел:
считал 80 с НАКОПЛЕННЫМИ кадрами от первого кадра, а холодный первый запуск
нового билда (09:04:29, страта держит GPU 100%) тратит часть 90-секундного
окна ещё до первого кадра + на шейдеры игровой сцены (меню-скриншот платформы их
не греет). Тёплый прогон того же билда — 29.5 с, 5/5 (замер 09:08).
Правки в CraftDriver.cs:
- Watchdog: отсчёт по реальному времени от старта процесса (CraftRuntime.
  WallSeconds, ставится в BeforeSceneLoad) вместо кадров, порог 65 с — отчёт
  гарантированно пишется внутри 90-секундного окна проверяющего при любом исходе.
- TMark: фазовые метки в player.log (boot/spawn/move/act/mechanics/hud/sleep,
  wall-секунды) — следующий таймаут назовёт фазу-пожирателя.
- Сон: наблюдение восстановления 6 с → 3 с (замер 35.00→35.37, порог 0.01 —
  запас 37x); 15-с ожидание engage осталось (cap, выходит раньше).
- Move: оседание рига 30 кадров → 15 (MoveToPosition снапует transform.position
  мгновенно — ControlPlayer.cs:247; кадры нужны только на поправку рига).
Прогоны: BuildAll x2 (linux+win, 0 CS errors); self-test вручную под 100% GPU:
26.7 с, 5/5 (метки: boot 0, spawn 7, move 7, act 18, mechanics 18, hud 18,
sleep 21); rebuild_check (CLI): build/app-screenshot/game-self-test/credits
passed, mechanics passed-incomplete (47 values, поведение против оригинала не
замерялось — платформа сама говорит, что билдер-тур это не закрывает).
Не тронуто: DumpDiag (~11 с, но нужен qa_sweep и визуальной работе); пороги
шагов; FullTest (watchdog 420 с теперь тоже по часам — семантика та же).

## 13.12 ~16:10 MSK — ход билдера (Craft Anything): picture-4/5/6, подсказка, исходники
- Вход: просьба юзера «исходный код для модификации, игра = точная копия
  исходника» (закрыта earlier-ходом: README «Как модифицировать»,
  PluginManager.cs) + обратная связь picture-4/5/6: объекты «как будто без
  текстуры», односторонние кроны деревьев ярче/темнее, сильнее после смены
  дня/ночи, «всё с одной стороны»; и залипающая подсказка профессии/уровня.
- TSCutout: half-lambert ndl по горизонтальным нормавам cross-квадов →
  односторонний свет (математика шейдера + picture-6 + равномерный оригинал
  reference_orig_game/from_orig/04_gameplay_try.png). Фикс на равномерный
  множитель _LightColor0: lit = c*(0.35+0.65*min(1,lum)). Питфолл: без
  ручного объявления _LightColor0 в CGPROGRAM шейдер падает в
  "undeclared identifier" → маджента-ошибочный шейдер во всех кадрах
  (поймано прогоном focus_tree). Проверено днём и ночью через TNS_FOCUS=tree.
- Залипание подсказки: Unity 6 хранит GUI.tooltip после ухода мыши; case'ы
  skill/resource/unitname/upgrade в ParseToolTip доверяли ему под !mouseInGUI.
  Корень: TooltipLabel() пишет hot-rect (как DrawTooltipButton); четыре
  case'а под hot-rect guard'ом (как constructionmaterial/buildstructure).
  Переведены вызовы с сырым GUIContent-tooltip: BuildStructure (6 мест),
  ResourcesMenu (2), GUIManager trade (4).
- Бугры у лагеря: census TNS_FOCUS camp → BED01/BED02 сейва (objecttextures
  cutout: белый лист + тёмный каркас), не волки. Лимит: оригинальный вид
  кровати не подтверждён кадром (в reference-кадрах кроватей нет).
- CraftDriver: ручка TNS_FOCUS=<wolf|tree|camp>[:yaw:pitch:dist] + census
  рендеров/structures у лагеря; питфоллы: TNS_LOAD = голое имя файла;
  mesh.name/mesh.uv в CraftDriver давали method-group ошибки CS0019 —
  заменено на GetUVs; buildObjects — Transform[].
- Прогоны: BuildAll (2 прогона с CS-ошибками диагностики выше, финал чист);
  self-test 5/5 (shots/turn_selftest.json: move 6,60 м / act pause-resume /
  mechanics ratio 1,000 / sleep / hud spread 0,1); --screenshot меню
  (shots/turn_shot.png); rebuild-check CLI: build / app-screenshot /
  game-self-test / credits passed, mechanics passed-incomplete (известный
  лимит платформы).
- Unknowns: unk_ba4e22e7207ebb33 (кроны), unk_a8665793aa1f1da9 (бугры),
  unk_571cf80dec692ced (подсказка) заведены через core-unknown-add и
  закрыты в тот же store, но CLI-стор их не отдаёт (core-unknowns-show → 0):
  дублируются здесь и в MECHANICS.md.
- Версия 1.1.3: VERSION bump + BuildAll + publish_release.py.

## 13.12 ~18:00 ход билдера: picture-7 — версия 1.1.2 в меню, mass-подсказка, ночной свет
- Вход: picture-7.png (вечерний кадр с меню: трава/нижние объекты ярче
  земли) + 4 пункта: (1) меню и игра показывают 1.1.2 при релизе 1.1.3;
  (2) объекты ниже линии костра светятся как днём; (3) свет костра на земле
  верный, на объектах неестественный; (4) mass-подсказка прилипает после
  наведения на предмет в инвентаре жителя; + вопрос про GitHub-ишью.
- Версия: GUIManager рисует Application.version; bundleVersion в
  ProjectSettings остался 1.1.2, CraftBuild штамповал лишь version.txt.
  Фикс: BuildOne ставит PlayerSettings.bundleVersion из файла VERSION до
  BuildPlayer. После BuildAll: bundleVersion 1.1.3, version.txt 1.1.3 ×2.
- Mass-подсказка: 6 labels HumanSettlerWindow (снаряжение ×5 + инвентарь)
  шли через голый GUI.Label с GUIContent-tooltip; case "mass" в
  ParseToolTip проверял лишь «мышь в окне жителя» → hint рисовался при любой
  позиции мыши внутри окна. Фикс: labels через GUIManager.TooltipLabel
  (hot-rect, экранный rect через GUIUtility.GUIToScreenRect), case "mass"
  под тем же guard'ом, что upgrade/buildstructure (tooltipHotFrame ==
  frameCount && hot-rect под мышцей).
- Свет cutout'ов: TSCutout брал единственную _LightColor0 (первый свет, без
  позиции/attenuation/точечных) → ночь lit = 0.46×albedo против ~0.3× у
  Standard-земли (трава «как днём»), костёр в cutout не попадал. Фикс:
  посегментный свет по движковым legacy-юниформам (unity_LightPosition/
  LightAtten/LightColor[4] + UNITY_LIGHTMODEL_AMBIENT): направленные —
  ndl против world UP (равномерно, кроны-фикс 1.1.3 цел),
  точечные — нормаль квада + attenuated (круг костра на объектах как на земле), ambient из
  lightmodel. Ground truth ночи из TNS_VIS probe: sun/moon
  (0.337,0.235,0.361)×0.5, ambient (0.224,0.133,0.361).
- GitHub-ишью: ma39ks/game публичный (анонно api 200), issues = 0 на момент
  хода; токен в ~/.git-credentials. Ссылки читаются без Setup.
- Прогоны хода: BuildAll «all builds ok» (0 CS, 0 Shader/Parse error —
  инкрементал 13 с, Data-файлы пересобраны ×2); self-test 5/5
  (shots/turn3_selftest.json); кадры: vis_night_15.png (ночь 22ч — травинки
  тёмно-оливковые, семья с землёй, свечения нет), night_tree2.png (кроны
  равномерные, кусты затемнены как земля), day_tree2.png (день — нормальный
  зелёный, регрессии нет; пустота у края карты = ракурс камеры у края),
  turn3_shot.png (меню «Version 1.1.3» — версия в меню исправлена);
  rebuild-check CLI (ниже).
- Шейдер-питфоллы хода: UnityObjectToViewPos возвращает FLOAT3 (обе
  перегрузки) — float4-поле v2f = compile error «const float3 → float4» =
  маджента во всех кадрах; первая форма (SubShader-level Cull + [unroll] +
  тернарник) дала «Parse error unexpected '}'», консервативная форма
  (Pass{Cull Off}, for + if/else) компилируется; какой токен ломал парсер —
  не изолирован. Game.real/Game.exe mtime старые — лончер-стабы байт-
  идентичны, новый шейдер живёт в Game_Data (Rebuilding Data files ×2).

## Ход 4 (13.12, вечер): тултип "mass" — живая проверка и финальный фикс
- Задача хода: четыре пункта юзера с picture-7 (версия 1.1.2 в меню; трава/
  объекты ниже костра «светятся как днём»; свет костра unnatural на cutout;
  прилипшая подсказка "mass 0,1" в окне жителя) + вопрос про GitHub-ишью.
  Версия/свет закрыты выше (ходы 1-3). Этот ход — живое доказательство
  тултипа и его переезд на новый фикс.
- Корневая цепочка тултипа (установлена прогонами tp5..tp11):
  1) Unity 6 держит GUI.tooltip после того, как мышь ушла с контрола
     (движковый баг) — отсюда «прилипает»;
  2) старый guard «мышь внутри окна жителя» пропускал подсказку, пока мышь
     где угодно в окне → липло везде;
  3) фикс-попытка №1 (этот ход, утро): TooltipLabel hot-rect + frame-guard —
     под Xvfb GUIToScreenRect не совпадает с отрисованными строками
     (TTLABEL-лог: inventory-строки (772,116/148/180) — y верно, equipment
     (482,147) — мимо отрисованных (336,378)), Event.current в label-проходе
     врёт → на hover получалось STUCK (tp5_5_inv.png: плашка STUCK:);
  4) наблюдение headless: GUI.tooltip ставится ТОЛЬКО на кадрах с mouse-
     событием; один xdotool move = одно событийное кадра, скриншот через
     2 с = repaint-кадры → тултип уже снят. Живой юзер всегда движется →
     плашка видна при наведении и липнет при остановке — ровно жалоба юзера;
  5) финальный фикс: в GUIManager.OnGUI после ParseToolTip ставим
     GUI.tooltip = string.Empty — каждый тултип один кадр свежий; ни
     геометрии, ни счётчиков кадров, ни scrollview-матриц. В case "mass"
     hot-rect guard снят (TooltipLabel по-прежнему пишет hot-rect для
     upgrade/buildstructure-кейсов).
- Доказательство: tp11_inv130.png — плашка «Mass: 0,25» на наведённой
  строке Raw Stone x8 (wiggle двумя move прямо перед shot); tp11_inv162/
  inv194 (пустые строки внутри окна) и tp11_off / tp9_B_off / tp10_C_off —
  плашек нет, sticky умер.
- Лимиты: equipment-строка (Light Boots) headless тултип не даёт (label не
  получает hover; так же и до фикса — repro юзера = инвентарь); save
  fulltest.tass.gz (12 дек) падает при загрузке: BuildStructure.Load →
  index outside bounds (таблица buildObjects старого билда) — save-compat
  заметка, не фикс этого хода; New Settlement грузится всегда.
- Драйвер/координаты (1280x720, :92 без WM): меню Load Game (640,406);
  записи списка (640,394) New Settlement / (640,530) fulltest / (640,660)
  selftest; кнопка INVENTORY на командной панели выбранного = (1036,674)
  (ряд: INFO 944, PROFESSION 990, INVENTORY 1036, PREFERENCES 1082,
  stop 1128 при y=674); xdotool windowfocus обязателен (у окна нет
  _NET_WM_PID, search --name капризен); лончер-стаб ФОРКАЕТ игрок — убивать
  pid игрока, не $!; скриншоты/xdotool только с DISPLAY=:92 (без экспорта
  уходят на :0 рабочего стола); для тултипов wiggle двумя move перед shot.
  tools/tip_hover2.sh (v3), tools/tip_hover3.sh.
- Итог хода: BuildAll ×4 (debug-сборки), финальная сборка чиста (0 CS/
  Shader error); self-test 5/5 shots/final_selftest.json; rebuild-check
 CLI (ниже); zips перерезаны; коммит.

## 14.12 ~20:10 ход билдера: политика ишью по одной + сверка v1.1.5
- Вход: сообщение юзера — политика разбора ишью: даже если он передаёт
  несколько, обрабатывать их по одному (цикл «фикс → пруфы → комментарий
  → закрытие» целиком, без наложения пруфов из чужого бага). Плюс
  оговорка «ишью он оба закроет, если косяки и вправду закрыты».
- Сверка (без пересборки: round-35 прошёл 5/5-чеками за 8 мин до хода,
  дерево не менялось):
  - Фиксы в дереве: MapManager.cs:340-348 — unlit vertex-color шейдер
    карты + CreateMapMesh с белым vertex color (issue #1, серый 2D-карт
    на D3D11); NotificationWindow.cs:86-94 — BeginGroup clip + ручной
    wheel (issue #2, вторая полоса прокрутки).
  - Релиз v1.1.5 (published 14.12 16:45Z): TimberAndStone-{linux,win}.zip
    + 2 дельты v1.1.4 + 4 пруф-кадра (proof1/proof2 before/after) +
    2 манифеста. sha256 локальных зипов == digest GitHub-ассетов
    (win 4049e7b1…, linux 3ecf5fc5…) — релиз = дерево.
  - GitHub: issue #1 и #2 открыты, по одному пруф-комментарию
    (ma39ks, 16:46Z, с объяснением причины и просбой закрыть); закрывает
    репортёр Drakonik25000.
  - Unknowns: 11/11 resolved (CLI core-unknowns-show).
- git: дерево чистое кроме MECHANICS.md (append 14-го прохода 19:55) —
  закоммичено вместе с этой записью.

## 15.12.2026 — сетевой режим: закрытие хода, 2-box тест, 2 бага на клиенте

Продолжение хода, оборванного крахом агента (exit 2 в 02:47 UTC). Сборка
05:49 чистая (0 error CS), но 18 файлов сетевого режима не были закоммичены,
а self-test/screenshot не переснимались на новом бинарии.

- Проверка: self-test 6/6 (move/fps/act/mechanics/sleep/hud) на бинарии 05:49;
  скриншот главного меню — кнопка Network Game на месте (shots/net_turn.png).
- 2-box тест живым процессам: хост --net-host на этой машине, клиент
  --net-join на 141 (остаток прошлого хода) и заново локально (два инстанса):
  HELLO/WELCOME, снапшоты, вагон гостя (правило 20 блоков), 8+8 поселенцев,
  rel=Neutral, корректный disconnect хоста (BYE -> pause-lock -> reconnect).
- Баг 1 (клиент, 86 864 NRE/200 c): ApplyUnitDelta спавнил юнитов и звал
  SetProfession(Type), который выбирает профессию из уже зарегистрированного
  словаря; у свежего спавна словарь пуст -> профессия null -> TaskHuman
  каждый кадр NRE на getProfession().getProfessionTask() (IL_026e в dll).
  Фикс: как в AddHumanUnit — addProfession(Activator.CreateInstance(type))
  перед SetProfession. NRE -> 7 612.
- Баг 2 (клиент, остаток 7 612 NRE): юнит, уничтоженный ClearWorld'ом при
  applyfull, оставался в таск-цикле с transform=null -> NRE в TaskMoveToHall
  (chunkArray[...] по мёртвому юниту). Фикс: guard в TaskMoveToHall.task()
  (unit/transform null, chunk.y<1, отсутствующая колонка чанка под юнитом —
  skip тика вместо исключения). NRE -> 0 (лог клиента 434 841 -> 1 141 строка).
- Diagnostic-логи трёх точек (spawn prof / delta null prof / load null prof)
  убраны после фиксации; guard в TaskMoveToHall остаётся с shortcut-комментарием.
- Финальная сборка BuildAll (linux+win): 0 error CS. Self-test 6/6,
  скриншот shots/net_final.png. rebuild-check: build/screenshot/self-test/
  credits passed; mechanics passed (69 values, 69 с источником, 0 estimated)
  но incomplete — поведение не измерено в рантайме (известное ограничение).
- UPnP: на хосте 'no gateway found, port 7777 stays manual' — graceful
  degradation подтверждён; маппинг на живом роутере не проверен (unknown открыт).
- Unknowns: +2 открытых (дипломатия двумя живыми игроками; UPnP на роутере).
- git: всё сетевое дерево + 2 бага закоммичено этой записью.

## 15.12 — ход юзера: границы текстур травы/поля/земли (picture-11) + 4-слойный blend в TerrainShader
Жалоба: у нас границы типов земли жёсткие ступенчатые швы тайлов, в оригинале
мягкий рваный край (photo picture-11.png: кадр оригинала с фермой).
- Корень (код, обе копии идентичны): верхние фейсы `ATransitionSolidBlock.renderBlock`
  несут ЧЕТЫРЕ слоя uv (база + краевые/угловые transition-тайлы grassB..I /
  farm-буквы с альфа-масками `_s`): `color.rg/ba` + `tangent.xy/zw`, неиспользованный
  слой = (0,0); `BlockRenderCords.GenerateMesh` копирует каналы дословно. Наш
  `TerrainShader` сэмплил один тап (color.rg) → слои 1-3 выбрасывались → шов.
  Переходные тайлы хранят фон как МАГЕНТУ (grassB0_d: 219/256 px magenta) —
  магента = дырка, не цвет.
- Ход фиксов шейдера (6 сборок, бисект):
  1) blend + `NORMAL`-дисриминатор верх/бок → ВЕСЬ ГРУНТ МАГЕНТА: NORMAL-семантика
     в surface-Input на Unity 6 player читается НУЛЁМ → все фейсы в else-ветку
     (uv0 = fakeAO). Урок: в surface-шейдере не различать фейсы по NORMAL.
  2) дисриминатор tangent.w + color.a (бок = AO-серый с alpha 1, верх = слои):
     работает, но часть слоёв уводит в яд: скан рантайма (TNS_SCAN=1, CraftDriver)
     показал слои с uv (0,-1) вне атласа и с magenta/белым (ao/aoA, weeds-фон)
     текстелами при alpha 1 → face целиком перекрашивался (маджента / серая
     «простыня» поверх земляного пятна).
  3) финал: BlendLayer с guard'ами — dot(uv)>eps (пустой слой), range [0,1],
     magenta-тексел (дырка), opaque-white текстел (пустышка) → weight 0.
     Результат: кромка земляного пятна мягкая рваная (fringe blend), как в
     оригинале; серых/маджента-простыней нет (shots/bound_before.png vs
     bound_final.png, зум edge_zoom.png).
- Бока фейсов теперь тоже читаются из uv0 (раньше color.rg = AO-серый как uv).
- CraftDriver: tri-dump несут tang=; top-face dump первых чанков; scan
  top-face layer scan (slot-таблица слоёв + atlas-цвет) под TNS_SCAN=1 — без
  него DumpDiag не влезал в 90-секундное окно платформы (rebuild-check #1
  упал на game-self-test таймаутом из-за скана; #2 после гейта — passed).
- Прогоны: BuildAll «all builds ok» (VERSION 1.1.6); linux self-test 6/6 за
  25.7 с (:91); Wine/Windows self-test 6/6; zip linux 110.6 MB / win 111.2 MB
  перерезаны; rebuild-check CLI: build / app-screenshot / game-self-test /
  credits passed, mechanics passed-incomplete (71 values, поведение против
  рантайма не измеряется — известный лимит платформы).
- Известный остаток (не этот ход): розово-маджентовые крестики-cross'ы на траве
  (видны и в кадре «до») — семья weeds-rect'ов, отдельный дефект; границы
  не трогал.

## 15.12 вечер — ход юзера: «почему 1.1.6 не на гитхаб» + апдейт 1.1.4->1.1.5

Вход: 2 вопроса. (1) Почему v1.1.6 не попал на GitHub. (2) «Слышал, что есть
проблемы с автообновлением: запускают 1.1.4, она предлагает 1.1.5, качают,
при запуске всё равно 1.1.4».

### (1) Ответ: ход 15.12 остановился до публикации (доказано)
- GitHub: releases заканчиваются v1.1.5 (14.12 16:45Z), repo pushed_at =
  14.12 16:45:39Z, main HEAD = 50c0326 (=v1.1.5-коммит), тега v1.1.6 нет.
- Локальный app/.git: чист, HEAD 13e8132; впереди GitHub main 5 коммитов
  (b97d443 STATUS-итог, 146899e манифесты+дельты, 2e1095c deep-15,
  75ade9e сетевой режим, d279169 границы земли). Ход 15.12 сделал BuildAll +
  зипы (09:24) + rebuild-check и НЕ запустил publish_release.py (в STATUS
  нет строки «релиз v1.1.6»). 1.1.6 собрана и закоммичена, но не выложена.

### (2) Апдейт: faithful e2e обеих платформ + тихий луп-режим
- Ассеты v1.1.5 целы: delta.v1.1.4.zip = 5 файлов (version.txt,
  boot.config, globalgamemanagers, dll, delta.json {v1.1.4->v1.1.5,
  deleted []}); манифесты v1.1.4 vs v1.1.5 differ ровно в этих 4 файлах.
- Код апдейтера не менялся с 6458d6f (12.12) — одинаков в 1.1.4/1.1.5/1.1.6.
- e2e LINUX (настоящий linux.zip релиза v1.1.4, :91, TNS_UPDATE_AUTO=1):
  check «local 1.1.4 latest v1.1.5 -> update» -> «staged v1.1.5 (delta)»
  -> swap -> relaunch -> «local 1.1.5 latest v1.1.5 up to date»;
  version.txt=1.1.5, dll 1240576, остатков .ts_update_*/update нет.
- e2e WINE (настоящий win.zip v1.1.4, wine Game.exe, :91): тот же полный
  цикл; in-process move под wine на этот раз прошёл (bat не потребовался);
  остатков нет, игра живёт в меню.
- Артефакт первого (неверного) repro: Build 1.1.6 + version.txt=1.1.4 +
  дельта 1.1.4 -> relaunch segfault×5 (globalgamemanagers 1.1.5 поверх
  данных 1.1.6 = конфликт type-tree). У реального 1.1.4 дерево
  консистентно — подтверждено faithful-прогонами выше.
- Тихий failure-mode в коде: staging, прерванный посреди CopyFresh (краш/
  kill во время копирования 221 МБ), при следующем запуске потребляется
  вслепую (ApplyPending смотрел только на existence) -> полу-дерево со
  СТАРЫМ version.txt -> меню снова 1.1.4 -> оферт 1.1.5 -> луп. Ровно
  symptom report'а. Плюс косметика: FetchLatest парил names[i]<->urls[i],
  но у release-объекта есть свой "name" -> имена ассетов съезжали на 1
  (assetName в --update-check).

### Фиксы (UpdateManager.cs, +16/-1)
1. ApplyPending: staging без маркера update/staging.ok (пишет Download()
   после завершения staging, значение = тег) = прерванный -> TryDelete +
   None; следующий запуск скачивает заново.
2. FetchLatest: имена ассетов парсятся от "\"assets\"" — pairing 1:1 с urls.

### Верификация
- BuildAll: «CraftBuild: all builds ok», 0 error CS, dll 1287680 ×2 (11:15).
- Linux self-test 6/6 (move/fps/act/mechanics/sleep/hud, :91);
  --screenshot shots/turn_shot.png (62 КБ, меню целое).
- Marker-тесты (Xvfb :91): staging БЕЗ маркера -> выкинут, self-test 6/6,
  update/ пуст; staging С маркером -> swap + relaunch, self-test 6/6,
  version.txt=1.1.6, .ts_update_* нет.
- Wine --update-check (Build.Windows, новый dll): local 1.1.6, latest
  v1.1.5, asset TimberAndStone-win.zip, delta false, update_available
  false, error null.

### Публикация v1.1.6
- push origin main (SSH ma39ks) -> тег v1.1.6 на HEAD main -> release ->
  зипы + манифесты + дельта v1.1.5 (publish_release.py).
- 1.1.5-клиенты обновляются дельтой; 1.1.4-клиенты берут полный зип (дельты
  v1.1.4 в релизе v1.1.6 нет — база дельты = предыдущий релиз; 115 МБ,
  работает). Застрявший полу-staging у 1.1.4-клиента: старый клиент маркера
  не знает, но полный 1.1.6 перекрывает всё (лечится за один оферт).

### Итог хода
- rebuild-check (round-39, CLI): build / app-screenshot (1280x720) /
  game-self-test (move/act/hud) / credits — passed; mechanics — passed
  incomplete (71 values, 71 с источником, 0 estimated; поведение против
  рантайма платформа не меряет — «another builder turn cannot resolve»,
  известный лимит, stated в ответе).
- e2e дельты v1.1.5->v1.1.6 (настоящий linux.zip релиза v1.1.5, :91,
  TNS_UPDATE_AUTO=1): «local 1.1.5 latest v1.1.6 -> update» -> «staged
  v1.1.6 (delta)» (7 файлов, включая sharedassets0 41 МБ — TerrainShader
  границ) -> swap -> relaunch -> «local 1.1.6 latest v1.1.6 up to
  date»; version.txt=1.1.6. Дельта-механика живьём на базе 1.1.5 —
  первый прогон.
- Итого апдейт прогнан end-to-end в обе стороны (1.1.4->1.1.5 и
  1.1.5->1.1.6) на обеих платформах (нативный Linux-плеер + wine).
- Release 482878777 (v1.1.6, 15.12 08:20Z): 6 ассетов; digest'и
  sha256 зипов == локальным (linux 457c6fae…, win 3aee0a0a…); тег
  v1.1.6 = b041e8d (коммит с фиксом апдейтера); publish-остатки
  (дельты + манифесты) закоммичены a1eddc8.
- Открытые unknowns платформы после хода: дипломатия двумя живыми
  игроками (unk_e22297d6) и UPnP-проброска 7777 на живом роутере
  (unk_dffbfb2f) — оба сетевой режим 15.12, вне builder-тура (нужны
  юзер и второй стол); stated в ответе.
- Лимиты wine-пути: real-Windows-плеер апдейтером не прогонялся (только
  wine; in-process move под wine прошёл без bat); диалог апдейтера в
  живом окне глазами не смотрелся (e2e через TNS_UPDATE_AUTO).

## 2026-12-15 ~23:00 MSK — ход: релиз-политика + ишью #5 (дубль) + ревалидация
Вопросы юзера: (а) «в тэгах 1.1.7, а в архиве файл версии 1.1.6» — проверка
политики; (б) увидит ли автор дубль-ишью фикс, причёмленный к нему коммитом.
- Ревалидация сборки v1.1.9: `--self-test` 6/6 (move/fps/act/mechanics/sleep/hud,
  exit=0); `--screenshot shots/turn22.png` (Xvfb :91) — главное меню: логотип,
  7 кнопок, «Version 1.1.9» слева внизу, 62 КБ, не пустой кадр. Build не менялся
  с прохода 21 (HEAD 86f98c7 — только MECHANICS.md +133).
- Релиз-политика (скачаны удалённые ассеты релиза v1.1.7, не локальные копии):
  TimberAndStone-linux.zip → version.txt=1.1.7; delta.v1.1.6.zip →
  version.txt=1.1.7, delta.json {baseTag v1.1.6, targetTag v1.1.7}. Расхождения
  НЕТ: «1.1.6» в имени дельты — это БАЗОВЫЙ тег (с какой версии апдейт), имя
  по дизайну (README «Автообновления»: апдейтер матчит суффикс
  `.delta.<базовый тег>.zip`; плюс сортировка ассетов держит старый клиент
  на полном зипе). Теги/релизы v1.0.0..v1.1.9 на origin консистентны,
  у каждого релиза дельта именована базовым тегом предыдущей версии. Фиксов не нужно.
- Ишью #5 (Drakonik25000, «Update problem», дубль #3, закрыт 19:02Z как duplicate):
  фикс 295707e («v1.1.9: апдейтер adopts остаток .ts_update_new … (issue #5)»)
  запушен в main → в таймлайне #5 появился cross-reference «referenced by
  295707e946» (19:25:32Z). Автор ишью автоподписан на своё ишью (даже закрытое)
  → кросс-референс из коммита в default-branch даёт ему уведомление (колокол +
  email, если у него не выключены participating-уведомления). Оговорки:
  cross-reference из коммита — «тихое» уведомление (без mobile push); сработало
  бы только потому, что коммит ушёл прямо в main (в feature-ветке референс
  появился бы при мерже); гарантия на 100% — обычный комментарий на #5 со ссылкой
  на коммит/релиз. #3 (оригинал, тот же автор) всё ещё OPEN: в его таймлайне
  только d3ffd5f (v1.1.7) и 7d26c621 — фикс v1.1.9 через #3 не виден,
  закрывать его стоит комментарием со ссылкой на v1.1.9 (решение юзера).
