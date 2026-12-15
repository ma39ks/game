# MECHANICS — Timber and Stone: числа, задающие игру

Источник истины — оригинальный `Assembly-CSharp.dll` из игры Timber and Stone
Early Access Beta v1.71 (`Timber and Stone_Data/Managed/`), SHA-256
`c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd`,
MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`. Декомпиляция выполнена именованным
бинарным анализом (REA, managed-провайдер; evidence
`ev_e455566f6aeeabba8c91d27b75b06d40f89ee5854e3385fff188cd43760dbede`) и
ilspycmd 8.2.0 по тому же файлу; каждая функция прочитана в теле.
Повторная верификация 2026-12-09 (Deep mode): полная декомпиляция ilspycmd
8.2.0 + REA managed-метаданные (evidence `ev_af2c4306f0a25d23232610ba2495a78f
6cf3b8acc69ba5ca574e580a3baefeb1` TimeManager, `ev_88e1ee22564fa0f4fb992a858c
4be0f50c1968a214c3c1fc8381dddfc4386fb4` Options, `ev_9a50d382e834afc8771654b3
fadaba3b7ee81376fbdbf5971996a712cd8aaa8a` DesignManager); сверены токены
методов, #US-строки и числа по телам функций, дефолты клавиш — по сцене
`Assets/Scenes/0.7.unity` и shipped `saves/config.sav`.

Полная токен-верификация 2026-12-09 (Deep mode): REA managed-провайдер + свежая
декомпиляция ilspycmd 8.2.0 того же DLL сверили ВСЕ адреса этого файла — 62
MethodDef, 16 Field, 31 #US (evidence `ev_086dc2e3efc7881f04ab84df3c9eda03b5155
4a22a072960bda1bc124ee27387` artifact+MVID; `ev_5403a4e4d05f9f5e98452c9780b7717
16fc308f5c2a319b776f3ecafe124f8b1` 17 типов; `ev_f5e672d6373735911b98622a1d6689
818389dc0c83572f6dc4db42a3ad144585` GUIManager; `ev_0462ae238500a9990885f906f90
6f90154c979be22be52621794792f22644d4807a2` TimeManager/Options). Числовые
константы 19 ключевых файлов сборки (`Assets/Scripts/Assembly-CSharp/`) идентичны
декомпиляции — расхождения только в API-совместимости Unity 6 (`.renderer` →
`GetComponent<Renderer>()` и т.п.), значения не расходятся. Исправлены две
неточности цитирования: `TimeManager.play` (0x06000DE9 = `play()`, forwarded;
логика «Game Speed» и кламп скорости — в `play(float)` 0x06000DEA) и #US
«Spawned » = 0x70014351 (было ошибочно 0x70014355). Сборка пересобрана и
зелёная (см. Logs/build_mine.log).

Верификация 2026-12-09 (Deep mode, независимый проход REA в текущей сессии):
цель открыта REA `open_binary` — SHA-256/MVID/размер (1 174 016 байт, PE x86)
совпали с указанными выше. Нативные декомпиляторы (Ghidra/Hopper/IDA/Kuna) на
этом хосте не установлены, а цель — managed (.NET/IL), поэтому маршрут REA:
managed-провайдер `rea-dotnet-static` (`inspect_managed_members` +
`inspect_analysis_view`: MethodDef/Field/#US-токены, call edges, field
accesses), тела функций — ilspycmd 8.2.0 (managed-провайдер REA тела не
декомпилирует; свежая декомпиляция TimeManager совпала с деревом
decompiled/csharp и константами). Сверено: ВСЕ 51 процитированный адрес
метода (36 в Options/TimeManager/GUIManager/UnitManager/WorldManager/
HumanEntity/ALivingEntity/DesignManager/ChunkManager/ControlPlayer/
ResourceManager + 15 у животных и ChunkData) и ВСЕ 15 адресов полей
(0x040006E8, 0x040006EB, 0x040006F7/F8, 0x04000928/92B/92D, 0x04000322-324,
0x0400041C, 0x040009FD-FE-FF, 0x04000A00/A01) — расхождений нет; все
цитированные #US-токены (0x70013777, 0x700096AD, 0x70009763, 0x70009779,
0x70009D11, 0x7000A719, 0x7000BF9F, 0x7000BF45, 0x7000BF6B, 0x7000C245,
0x7000C263, 0x7000BEF9, 0x7000C1F5, 0x700142E5, 0x70014351, 0x70014363,
0x7001449D, 0x7000DFF9…0x7000E031, 0x7000AD69…0x7000ADB3,
0x7000AF01…0x7000AFF5) — совпали. Все 39 констант/правил сборки найдены в
app/Assets/Scripts (grep) — сборка уже использует все значения, правки не
потребовались; пересборка подтверждена отдельно. Уточнённые детали: дубль
recipe-uid = `vanilla.tool.handsaw.solid.1` (94 инициализатора, 93 уникальных
— подтверждает «94 (93 unique)»); ресурсов в RegisterResources 128 uid / 126
уникальных; у SpawnInvasion ТРИ перегрузки (0x06000F4F, 0x06000F50,
0x06000F51) — сообщения «Spawned <name> invasion!» и «Spawned random
invasion!» в WorldManager, а имена типов налёта (goblin 0x7000DFEB / necromancer
0x7000DFF9 / skeleton 0x7000E011 / spider 0x7000E023 / wolf 0x7000E031)
приходят из `invasion.getName()` (классы `Timber_and_Stone.Invasion/
*InvasionGenerator`), а не из литералов WorldManager; 0x7000C9AF =
«Draw Distance:» (подпись слайдера Options); Options.keys/modifiers/actions =
0x040006E1/E2/E3; TimeManager day/time/hour/timeOfDay/startTime/
nextAttackDay/nextMigrantDay = 0x04000924/25/26/27/29/2A/2C; TypeDef:
ChunkManager 0x020000B5, ControlPlayer 0x020000BE, DesignManager 0x020000CD,
ALivingEntity 0x020000DA, HumanEntity 0x020000E7, GUIManager 0x02000118,
Options 0x02000141, ResourceManager 0x0200016F, TimeManager 0x020001E6,
UnitManager 0x020001F1, WorldManager 0x02000214. REA отметил 15 #US-записей
с нестандартным terminal-флагом (0x7000A719, 0x7000A8D8, 0x7000ACC7,
0x7000AD1F, 0x7000B01D, 0x7000B246, 0x7000B9CF, 0x7000BAA8, 0x7000BBC7,
0x7000BC9D, 0x7000C5A3, 0x7000C7B1, 0x7000C9CD, 0x7000C9EB, 0x7001093A) —
читаемы, значения не затронуты. Evidence сессии (родители):
`ev_0462ae238500a9990885f906f90154c979be22be52621794792f22644d4807a2`
(TimeManager+Options), `ev_bd4df4855acdd71aca5a1bd6226040b85ba50811e5089623a5ebb17e1424b984`
(9 типов), `ev_b262a30a59971ca653815644dce7c536cba34d4f730fcdc0ab13b31990cf9d31`
(животные+UnitGroup), `ev_e248950dbecd8ec284940a0645903b3e1deca9567ff9e32b6e2472da4c5c6be8`
(ChunkData+CraftingManager); ключевые представления: methods
`ev_999c134611e44447bf3dbea59c486a0959c4b86a8a596c8d53e15105c9773345`,
fields `ev_402cef4be282e098eb9dac8c33175b8a5af397a19166184858a275b2b3ed9a7e`,
strings `ev_47411e17a2b92b298003009f20eeca1a48dd00a3c6e3c7c3663c77145ccaa2bf`.

Верификация 2026-12-09 вечер (Deep mode, повторный проход по таску): цель
открыта REA managed-провайдером (evidence `ev_7ad4e9a4622c9a3da03e7c447b3642
f6f386279444b9f6d5e732c0033199d138` artifact+MVID, `ev_d01c2b15b9bc01fb0d01
f8902252558bbdae318c3b21d0e83318dc08938b51a6` Options/TimeManager/GUIManager:
107 методов, 315 #US; SHA-256/MVID совпали с указанными выше), #US-строки
прочитаны страницами (trait.strongback 0x70009C95, trait.weakback 0x70009CB7,
trait.athletic 0x70009CD5, trait.sluggish 0x70009CF3, сообщение о имени
поселения 0x7000A719, `.tass.gz` 0x7000A7C4 — совпали). Свежая полная
декомпиляция ilspycmd 8.2.0 того же DLL (`.decompiled/csharp`, 442 файла) +
таблицы monodis: сверено 45/45 MethodDef-адресов этого файла, 24/24 Field,
26/26 #US и все цитируемые формулы/правила по телам функций (timeScale
0.0064, ×2.5/кадр, порча 2%/час, налёт Range(9,19)+floor(day/6), серебро 2 /
золото 1, чанк 32×32×1 / воксель 0.2, скорость 0.65/(Pow(вес/перенос,4)+1) с
переносом 12/15/10, вода ×0.5, дорога ×1.5, athletic +0.3 / sluggish +0.1 /
база +0.2 аддитивно, реген dt·(maxHP/16000+1/160), голод dt/7500, maxHP 100,
камера (0, 2.5, −3) / туман 0.82·far−5 / farClip (0.04−smooth)·15 кламп
20..60, урон видов ×Range(0.9,1.1)+броня, волк Range(15,25) / гоблин
Range(5,15) / паук Range(5,10) / скелет Range(12,24) и ночная скорость 0.35,
пауза Time.timeScale=0 + «Game Paused.», game over = живых APlayableEntity ≤
0, миграция: еда ≥ (живые+1)·30, торговец 8/12/16 ч · 0.25, животные 1/6 ч при
животных < 20, автосейв > 180 с, 94 назначения craftingTime (93 уникальных
uid), 128 uid ресурсов / 126 уникальных) — значения не расходятся; сборка
(app/Assets/Scripts) использует все 43 значения mechanics.json (grep по
исходникам). Поля TimeManager подтверждены по таблице Field:
day/time/hour/timeOfDay/timeScale/startTime/nextAttackDay/nextAttackHour/
nextMigrantDay/nextMigrantHour = 0x04000924…0x0400092D. Исправлена одна
цитата: имена типов налёта — #US 0x7000DFEB…0x7000E031 (goblin = 0x7000DFEB;
раньше начало интервала было ошибочно 0x7000DFF9). Замечание для будущих
проходов: у monodis --show-method-tokens комментарии /* 0x… */ недостоверны
(дубли); reliable-координата — номер строки дампа = RID таблицы (MethodDef
0x06000000+rid, Field 0x04000000+rid), #US-токен = 0x70000000+оффсет из
--userstrings.

Верификация 2026-12-09 ~21:30 (Deep mode, сессия Craft Anything): цель открыта REA
(managed-провайдер; artifact
`ev_7ad4e9a4622c9a3da03e7c447b3642f6f386279444b9f6d5e732c0033199d138`; members:
13 типов `ev_e1a3debac6f4fe01bbfae99ed984150e9b5d6cb65421a34ac63be1058ff837b3`,
8 животных `ev_afa141c39528adba337b07b4918934e5ce63bed22a1100c789e401d2bd4ed211`;
SHA-256/MVID совпали). Скриптом сверены ВСЕ адреса файла: 65/65 MethodDef, 18/18
Field, 52/52 #US (0x70014355 — историческая пометка об исправлении, не цитата;
15 #US с нестандартным terminal-флагом — совпали со списком REA); все формулы по
телам декомпиляции ilspycmd 8.2.0 (.decompiled/csharp): timeScale 0.0064, ×2.5,
startTime 8, налёт Range(9,19)+day/6, порча 2%, торговец 8/12/16 ч × 0.25,
getWalkSpeed 0.65/(Pow(w/c,4)+1) с переносом 12/15/10, вода ×0.5, дорога ×1.5,
athletic +0.3 / sluggish +0.1 / база +0.2 аддитивно, реген 16000/160, голод 7500,
maxHP 100, камера (0,2.5,−3), туман 0.82, farClip 0.04·15 кламп 20..60, урон
Range(0.9,1.1), волк 15..25 / гоблин 5..15 / паук 5..10 / скелет 12..24, рецепты
94/93 + дубль handsaw. Найдено и исправлено одно расхождение: camera clamp —
`worldEdge` = (worldSize.x·0.5·chunkSize.x − 0.5)·voxelSize = 25.5 м (Small),
НЕ 25.6 (25.6 — округление в self-test shim'е CraftDriver.cs:279, не оригинал);
`GetEdgePosition` `0x06000F4D`, кламп `ControlPlayer.cs:1624-1642` (идентичны в
декомпиляции и сборке). Сборка (app/Assets/Scripts) использует все 43 значения
mechanics.json (grep 43/43 — правки кода не потребовались); пересборка после
правке доков: см. Logs/build_mine.log.

Верификация 2026-12-09 ночь (Deep mode, текущая сессия, полный проход по таску):
цель открыта REA `open_binary` — SHA-256 `c168730c…aa6cd`, MVID
`9d8884c3-f3e9-443b-a4e9-72363d50f6b9`, 1 174 016 байт совпали. Нативные
декомпиляторы (Ghidra/Hopper/IDA/Kuna) на хосте отсутствуют, цель managed —
маршрут REA managed-провайдер: `inspect_managed_members` по 11 ключевым типам
(evidence `ev_0d66327680f83bb415d136178b779bc835a8c68c814b0fcebba098fb7d10a856`:
477 методов, 574 поля, 819 #US, 11 081 рёбер вызовов) и по 8 типам животных
(`ev_97aee6fdb372ba0ace198ed0ca945e21ff252b133bfe4e37efc4d48d3226a0fc`: 91
метод, 13 #US, все 8 имён совпали). Тела функций прочитаны по свежей
декомпиляции ilspycmd 8.2.0 того же DLL (`.decompiled/csharp`, 442 файла,
ILSPY_EXIT=0): TimeManager Start/Update/play/pause/isDayTime/OnTheHour/
FoodSpoilage, Options Start/GetPauseKey/ModifierKey, HumanEntity
getWalkSpeed/TakeDamage, ALivingEntity Awake/UpdateUnit/TakeDamage, UnitManager
AddHumanUnit/Migrate/SpawnMerchant/CheckForGameOver, WorldManager
CreateNewGame/GetEdgePosition/SpawnInvasion, GUIManager StartMenuGUI/InGameGUI/
GameOverMenu, ControlPlayer MoveToPosition/Update+кламп, DesignManager
SelectingBuildArea, ResourceManager RegisterResources, ChunkManager
(chunkSize 32 / voxelSize 0.2), 8 животных getWalkSpeed+getBaseDamage+OnDeath.
Адресная сверка по таблицам monodis (номер строки = RID): 66/66 MethodDef,
26/26 Field, 35/35 #US — расхождений нет; RID→токен независимо подтверждён
(GoblinEntity.TakeDamage rid 1901 = 0x0600076D, WolfEntity.TakeDamage rid 1985
= 0x060007C1 и т.д. — цитируемые адреса сходятся). Проход добавил в файл
правила, которых здесь не было: крит волка ×1.5 (0x060007C1), щит blockChance
(у человека + уровень Infantry ×0.01), « is slain by an unspotted killer»,
пул профессий новосёла (11) и формула уровня, статы торговца, почасовой бросок
фауны по видам, освещение неба (lightTexture/skydome/shadowStrength), дубль uid
Gold Ore. Сборка (app/Assets/Scripts) использует ВСЕ значения mechanics.json и
найденных правил (grep — всё на месте, включая WolfEntity.TakeDamage crit 1.5f
и ResourceManager Gold Ore uid); правки кода не потребовались, пересборка —
см. Logs/build_mine.log.

Верификация 2026-12-10 (Deep mode, текущая сессия, полный проход по таску):
цель открыта REA `open_binary` — SHA-256 `c168730c…aa6cd`, PE x86, 1 174 016
байт совпали. Имена тулзов таска (`core_target_open`, `native_strings_find`,
`native_function_pseudocode`) в текущей REA отсутствуют; фактические
эквиваленты — `open_binary` / `search_strings` / `procedure_pseudo_code`.
Нативные декомпиляторы (Ghidra/Hopper/IDA/Kuna) на хосте по-прежнему не
установлены (подтверждено диагностикой провайдеров REA сегодня) — маршрут тот
же, что 09.12: метаданные/адреса — свежие дампы monodis того же DLL
(4886 MethodDef, 3893 Field, 1957 #US), тела функций — декомпиляция
`.decompiled/csharp` (ilspycmd 8.2.0) + свежая точечная декомпиляция.
Сверено по свежим таблицам: ВСЕ 85 цитируемых адресов MethodDef/Field этого
файла и ВСЕ 53 цитируемых #US-строк (0x70014355 и 0x70000000 — исторические
пометки/основы таблиц, не цитаты) — расхождений нет. Тела прочитаны:
TimeManager Start/Update/pause/play(float)/OnTheHour/FoodSpoilage (timeScale
0.0064, ×2.5, day=1/time=8, первый налёт Range(8,13), первый новосёл
Range(6,13), налёт Range(9,19)+floor(day/6), порча 2%, автосейв >180 с,
«Game Paused.», Double при >1.5), HumanEntity getWalkSpeed/TakeDamage
(торговец 0.37, перенос 12/15/10, 0.65/(Pow(w/c,4)+1), вода ×0.5, дорога
×1.5, athletic +0.3 / sluggish +0.1 / база +0.2 аддитивно, урон
×Range(0.9,1.1) + броня/щит blockChance + Infantry), ALivingEntity
UpdateUnit (реген maxHP/16000+1/160, голод dt/7500), UnitManager
AddHumanUnit maxHP=100 / CheckForGameOver (живых ≤0) / Migrate (еда ≥
(живых+1)·30 и живых/50 < rand·0.9+0.1), все 8 животных (волк 0.6
Range(15,25) крит ×1.5, гоблин 0.5 Range(5,15), паук 0.5 Range(5,10),
скелет 0.35 ночью/0.3 Range(12,24), кабан 0.2, курица 0.4, овца 0.35),
WorldManager CreateNewGame (серебро 2 / золото 1) и GetEdgePosition
((worldSize.x·0.5·chunkSize.x − 0.5)·voxelSize = 25.5 на Small), Options
Start (20/60, keys[19]=Escape), GUIManager StartMenuGUI (8/12/16×48×8,
кубы 38.4/64/89.6), ChunkManager (32/0.2), ChunkData (blocks[x,1,z]),
DesignManager SelectingBuildArea (Alt+Shift снос), ControlPlayer
MoveToPosition/Update ((0,2.5,−3), туман 0.82·far−5, farClip clamp 20..60).
Свежая декомпиляция ilspycmd `-t` тех же DLL: TimeManager, Options,
HumanEntity, ALivingEntity — БАЙТ-В-БАЙТ идентичны `.decompiled/csharp`
(9713/16112/10165/30304 байт) — дерево декомпиляции достоверно для этой
сборки. Пересчитано: назначений `craftingTime` в RegisterResources = 94;
дубль uid Gold Ore `vanilla.ore.silver` ×2 подтверждён. Сборка
(app/Assets/Scripts): все 43 значения mechanics.json на месте (42 найдены
литералами grep'ом; 43-е — кламп камеры 25.5 — вычисляемое, `GetEdgePosition`
в сборке байт-в-байт равен оригинальной формуле, кламп `ControlPlayer.cs:1624`);
правок кода не потребовалось. Пересборка 2026-12-10 ~02:45 MSK: Unity
6000.6.12f1 batchmode → «Build Finished, Result: Success» (инкрементальная —
исходники не менялись, player data не пересобиралась; CraftBuild сохранил
ELF-плейер Game.real + retry-shim), «CraftBuild: build ok», exit 0,
Logs/build_mine.log. Само-тест пересобранной сборки (`--self-test`):
move/act/hud — 3/3 passed (Small 8x48x8, 8 поселенцев, камера 6.90 м,
timeScale 1→0→1, рендер в игре).

Верификация 2026-12-10 вечер (Deep mode, текущая сессия, полный проход по таску):
цель открыта REA `open_binary` (актуальный эквивалент `core_target_open` из таска) —
SHA-256 `c168730c…aa6cd`, PE x86, 1 174 016 байт, MVID
`9d8884c3-f3e9-443b-a4e9-72363d50f6b9` совпали. Имена остальных тулзов таска
(`native_strings_find`, `native_function_pseudocode`) в текущей REA отсутствуют; для
managed-цели эквиваленты — `inspect_managed_members` + пагинация `inspect_analysis_view`
(адреса/#US-строки/ссылки) и ilspycmd для тел функций. Нативные декомпиляторы на хосте
НЕ настроены — свежая диагностика REA `binary_overview` → `provider_unavailable`
(ghidra not_configured: GHIDRA_INSTALL_DIR; hopper executable_missing; ida
not_configured; kuna) — маршрут тот же, что 09.12: managed-провайдер REA + ilspycmd.
Свежая полная декомпиляция того же DLL ilspycmd (441 .cs): ВСЕ 441 файл байт-в-байт
идентичны `.decompiled/csharp` (diff — только сгенерированный Assembly-CSharp.csproj,
глубина HintPath) — дерево декомпиляции достоверно для этой сборки. REA managed-members
(TimeManager+Options+ChunkManager; evidence
`ev_891ee6f1ad896fa42ae88eb7cff6c1831b5ef66dcbbeaee8f8c4f9c7f085c5cb`, страница
`ev_dc91838e6a1b81c2dfa1f73b37a06a214f4b746c055d3b4cd10e00f9fbc2fa87`): 3 типа, 65
полей, 112 методов, 2352 рёбер вызовов, 1722 доступов к полям, 44 #US. #US-строки
прочитаны — «Game Paused.» 0x70013777, «saves/config.sav» 0x7000e24c, «Game Speed: »
0x70013791, «Double» 0x700137ab, имена времени суток (Morning…Night
0x700136cf…0x7001387b), имена животных boar 0x70013887 / chicken 0x70013891 / sheep
0x700138a1 — совпали с цитатами этого файла. Тела функций перечитаны (ilspy) и сверены:
timeScale 0.0064 (TimeManager.cs:142), ×2.5 (157), первый налёт Range(8,13) /
далее Range(9,19)+floor(day/6) (146/328), новосёлы Range(6,13) (147), порча 2% (361),
пауза timeScale=0 + «Game Paused.» (219/373), почасовой бросок фауны при животных <20
(331); урон ×Range(0.9,1.1) (HumanEntity.cs:178), торговец getWalkSpeed 0.37 (218),
0.65/(Pow(w/c,4)+1) (230); реген maxHP/16000+1/160 (ALivingEntity.cs:369), голод
dt/7500 (371); серебро 2 / золото 1 (WorldManager.cs:513-514); чанк 32 / воксель 0.2
(ChunkManager.cs:189/627/631); drawDistance 20/60 + keys[19]=Escape (Options.cs:58-60);
кубы развидения карты 38.4/64/89.6 (GUIManager.cs:984/989/995) — значения не расходятся.
Сборка (app/Assets/Scripts) использует все эти значения на ТЕХ ЖЕ строках (grep) —
правок кода не потребовалось. Пересборка 2026-12-10 вечер (Deep mode): Unity 6000.6.12f1
batchmode → PlayerBuildInfo `success:true` (duration 2401 ms), «CraftBuild: build ok»,
exit 0, Logs/build_deep_1210.log (инкрементальная — исходники не менялись, нативный ELF
Game.real сохранён + retry-shim, Game_Data/ пересобран 222 МБ). Само-тест пересобранной
сборки (`--self-test`, DISPLAY=:0): move/act/hud — 3/3 passed (Small 8x48x8, 8
поселенцев, камера 7.51 м, timeScale 1→0→1, rendering=True), exit 0.

Верификация 2026-12-10 (Deep mode, текущая сессия, полный проход по таску):
посылка таска «декомпиляции ещё не было» не подтвердилась — `.decompiled/`
(ilspycmd 8.2.0, COMPLETE) и проходы выше уже были; тем не менее выполнен
СВЕЖИЙ проход по телу таска. Цель: REA-сессия — таргет уже был привязан
(`binary_session`: PE x86, SHA-256 `c168730c…aa6cd`), идентичность обновлена
`inspect_managed_artifact` (evidence `ev_7ad4e9a4…` — тот же retained-артефакт;
MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`, 1 174 016 байт, метаданные
complete: 4886 MethodDef / 3893 Field / 675 TypeDef). Имена тулзов таска
(`core_target_open`, `native_strings_find`, `native_function_pseudocode`) в
текущей REA отсутствуют (перепроверено): эквиваленты — привязанный таргет +
`inspect_managed_artifact`; `search_strings` → `provider_unavailable`
(ghidra not_configured / hopper missing / ida not_configured / kuna) — строки
через managed-members #US; `procedure_pseudo_code 0x06000DEA` → тот же
`provider_unavailable` — тела через ilspycmd. Строки/ссылки:
`inspect_managed_members` по 6 типам (TimeManager, Options, HumanEntity,
ALivingEntity, UnitManager, WorldManager; evidence `ev_e38004a0…`, parent
`ev_94fb1771…`: 246 методов, 185 полей, 2702 рёбра вызовов, 1041 доступ к
полям, 155 #US, coverage complete) + страница `ev_a272cc1b…` — прочитаны
имена профессий (Miner…Infantry), черты (trait.strongback 0x70009C95,
weakback/athletic/sluggish 0x70009CB7/CD5/CF3), сообщения (« has died!»
0x70009763, « is slain by » 0x70009779, « is slain by an unspotted killer»
0x70009795, starvation 0x700096AD, « is beyond my skill to mine.» 0x70009D11,
«Game Paused.» 0x70013777, «Draw Distance:» 0x7000C9AF, Invasion-имена
0x7000DFEB…0x7000E031, boar/chicken/sheep 0x70013887/891/A1, saves/config.sav
0x7000E24C, .tass.gz 0x7000A7C4, saves/saves.sav 0x700142E5, «Spawned »
0x70014351 + « invasion!» 0x70014363, «Game saved.» 0x7001449D) — все
совпали с цитатами этого файла. Адресная сверка по monodis-дампам того же
DLL: ВСЕ 65 цитируемых MethodDef/Field и ВСЕ 53 #US токенов разрешились
(класс+имя сходятся у каждой функции: TimeManager 0x06000DE6…0x06000DED,
Options 0x060009D7…0x060009F5, HumanEntity 0x06000775/776, ALivingEntity
0x060006C6/6CA/6DC, 8 животных 0x06000758…0x060007C6, GUIManager
0x0600088C/88D/8B3, ControlPlayer 0x060005AD/5AE, DesignManager
0x0600064B/64C, ResourceManager 0x06000B01, UnitManager 0x06000E45/E53/E59/
E5A, WorldManager 0x06000F44/F4D/F4F…F51, ChunkData 0x06000516; поля
0x04000322-324/41C/6E1/6E8/6EB/6F7/F8/924…92D/9FD…9FF/A00/A01); не нашлись
только базы таблиц 0x06000000/0x04000000 и историческая 0x70014355
(пометка об исправлении, не цитата) — ожидаемо. Тела перечитаны (ilspy) и
сверены по всем 43 значениям mechanics.json: timeScale 0.0064f, startTime
8f→time, day=1, Range(8,13)/Range(6,13), ×2.5; OnTheHour — еда ≥
(LiveUnitCount+1)×30 И num/50 < rand×0.9+0.1 → Migrate, торговец 8/12/16 ч
×0.25, налёт Range(9,19)+FloorToInt(day/6), FoodSpoilage 0.02; getWalkSpeed —
торговец 0.37f, перенос 12 (strong 15 / weak 10), 0.65f/(Pow(w/c,4f)+1f),
вода ×=0.5f, ботинки speedMod, дорога ×=1.5f, athletic +0.3f / sluggish
+0.1f / база +0.2f; TakeDamage ×Range(0.9f,1.1f), крит волка ×1.5f
(0x060007C1); реген 16000/160, голод 7500, maxHP 100; камера (0,2.5f,−3f),
туман 0.82, farClip кламп 20..60; GetEdgePosition = (worldSize.x×0.5f×
chunkSize.x − 0.5f)×voxelSize (25.5 Small); чанк 32×32×1 (ChunkData `num=1`),
воксель 0.2; серебро 2 / золото 1; миры 8/12/16×48×8.. + кубы 38.4/64/89.6;
keys[19]=Escape; SelectingBuildArea Alt/Shift/Ctrl/Alt+Shift;
RegisterResources — 94 назначения craftingTime / 93 уникальных uid (дубль
`vanilla.tool.handsaw.solid.1`), Gold Ore uid `vanilla.ore.silver` ×2;
fakerecipe — CraftingManager. Сборка (app/Assets/Scripts/Assembly-CSharp):
все 43 значения на месте (разбор исходников, не только grep: правило еда×30 и
GetEdgePosition байт-в-байт равны оригинальной формуле, ResourceManager
94/93+дубль, ChunkData [x,1,z]) — правки кода не потребовались.
Пересборка 2026-12-10 (Deep mode): Unity 6000.6.12f1 batchmode → «Build
Finished, Result: Success» + «CraftBuild: build ok -> app/Build/Game.x86_64»,
exit 0, Logs/build_deep2_1210.log (инкрементальная — исходники не менялись,
нативный ELF Game.real + retry-shim сохранены). Само-тест пересобранной
сборки (`--self-test /tmp/selftest_deep2.json`, DISPLAY=:0): move/act/hud —
3/3 passed (Small 8x48x8, 8 поселенцев, камера 6.60 м, timeScale 1→0→1,
рендер в игре), GAME_EXIT=0. Свежая полная декомпиляция того же DLL
ilspycmd (441 .cs + csproj) — diff ПУСТО по всем .cs: дерево
`.decompiled/csharp` байт-в-байт достоверно для этой сборки.

Верификация 2026-12-10 вечер (Deep mode, текущая сессия; таск — имена/настройки/
сообщения + runtime-замер): цель открыта REA managed-провайдером
`inspect_managed_artifact` (summary): SHA-256 `c168730c…aa6cd`, MVID
`9d8884c3-f3e9-443b-a4e9-72363d50f6b9`, 1 174 016 байт, PE x86 IL-only,
метаданные complete (4886 MethodDef / 3893 Field / 1957 #US-строк); evidence
`ev_7ad4e9a4622c9a3da03e7c447b3642f6f386279444b9f6d5e732c0033199d138`.
Свежая полная декомпиляция ilspycmd 8.2.0 → `.decompiled/csharp-1210` (441 .cs):
diff с `.decompiled/csharp` ПУСТО; свежие таблицы monodis `us-1210.txt` /
`methods-1210.txt` / `fields-1210.txt`. Скриптом разрешены ВСЕ цитируемые в этом
файле адреса: 68 MethodDef + 19 Field + 60 #US — расхождений нет (три
неразрешённых «токена» — базовые 0x06000000/0x04000000 из примечания про
недостоверные комментарии monodis и 0x70014355 — историческая пометка
об исправлении, не цитата).

ИМЕНА (trace строка → функция → тело, свежие координаты):
- Имя поселения: GUIManager.OnGUI, ветка `startMenu == "New1"`
  (GUIManager.cs:589-620) — окно «Name your settlement:» (#US 0x7000A6DB);
  запрещённые символы `\ / : ? * " ' < > |` (IndexOfAny char[10]) → сообщение
  0x7000A719; Confirm активен только при непустом tempName и отсутствии ошибки;
  далее проверка `saves/<tempName>.tass.gz`: существует → «New3»
  («A settlement with that name already exists.» 0x7000A81C + «Do you wish to
  overwrite?»), иначе «New4» + `WorldManager.settlementName = tempName`.
- Переименование поселенца: HumanSettlerWindow.UnitRename
  (HumanSettlerWindow.cs:1015-1026, «Rename Settler» 0x7000DA34).
- `names.txt` (0x70000C12) — пример EasySave (ResourcesFolderExample.cs:52),
  НЕ источник имён поселенцев; черты — preferences["trait.*"]:
  strongback/weakback/athletic/sluggish (0x70009C95/CB7/CD5/CF3).

НАСТРОЙКИ:
- GUIManager.DrawControls (GUIManager.cs:2566-2580+): «Menu - Controls»
  (0x7000C5A3), колонки Action/Key/Modifier из Options.actions (24 действия) +
  keys/modifiers; переназначение через keyboardMapIndex.
- Меню Options (GUIManager.cs:2722-2756): Gameplay — toggleOptions[4] фоновый
  режим, [0] «Pause the game when enemies are spotted.» (0x7000C833), [2]
  «Pause the game upon settler death.» (0x7000C885), [10] боевой урон, [5]
  лампы днём, [12] framerate, [11] уровень глубины; Video — «Draw Distance:»
  (0x7000C9AF) MinMaxSlider 15..100 → Options.drawDistanceMin/Max (дефолты
  20/60, Options.cs:58-59), [3] VSync.
- Клавиша паузы: Options.keys[0]; GetPauseKey 0x060009DE —
  `modifiers[0]==None && Input.GetKeyDown(keys[0]) && !ModifierKey()`.

СООБЩЕНИЯ (функция → правило → #US):
- ALivingEntity, смерть от ран (:686-696): hitpoints<=0 → если фракция
  игровая → AddTextLine "<unitName> has died!" (0x70009763, notification:true).
- ALivingEntity, смерть от голода (:372-385): hunger>1 → OnDeath →
  "<unitName> has died due to starvation. Your settlement needs more food."
  (0x700096AD, notification:true); вариант про пшеницу 0x700098EB.
- HumanEntity (:330-344): майнинг — GetBlock(...).getMinimumRequiredLevel() >
  уровень профессии → с вероятностью 25% (Random.Range(0,4)==0) setBubble
  "<имя блока> is beyond my skill to mine." (0x70009D11).
- WorkChopTree (:126-139): крит → дерево = CeilToInt(дерево×1.5); тост
  "<unitName> collects N <resource>." (0x70012993) под preferences
  ["notification.collect"]; семя с вероятностью 5% (Random.value<0.05).
  WorkFarmBlock (:244-251): тосты урожая (семмена моркови / Food (Carrot)).
- TimeManager.pause (:214-223): lastSpeed=Time.timeScale; Time.timeScale=0;
  «Game Paused.» (0x70013777, notification:false); paused=true. play() →
  play(lastSpeed) 0x06000DEA: кламп ≥1, «Game Speed: Normal/Double».
- WorldManager (:444-447): SpawnInvasion(invasion) → «Spawned » +
  invasion.getName() + « invasion!» (0x70014351 + 0x70014363); имена типов
  налёта — из *InvasionGenerator.getName() (goblin 0x7000DFEB … wolf 0x7000E031).
- GUIManager.GameOverMenu (:2295-2304): «Game Over» + «All settlers have
  perished.» (0x7000BEF9); Exit Game → SaveGame() + Application.Quit().

Формулы, перечитанные в телах в этой сессии (значения не расходятся с
mechanics.json): TimeManager.Start (:134-151: day=1, timeScale=0.0064f,
startTime=8f, hour=(int)startTime, nextAttackHour=Random.Range(8,13),
nextMigrantHour=Random.Range(6,13)); Update (:153-158: `time += timeScale ×
Time.deltaTime × 2.5f` при !inStartMenu); OnTheHour (:249-257:
hour=FloorToInt(time), при 24 → time=0, day++); HumanEntity.getWalkSpeed
(:214-248: торговец 0.37f; перенос 12/strong 15/weak 10;
0.65f/(Pow(w/carry,4f)+1f); вода ×0.5f; ботинки speedMod; дорога ×1.5f;
athletic +0.3f / sluggish +0.1f / база +0.2f аддитивно);
WorldManager.GetEdgePosition (:833-839: (worldSize.x×0.5×chunkSize.x−0.5)×
voxelSize); ChunkManager.chunkSize=new Vector2i(32,32) (:627), voxelSize=
0.2f (:631); UnitManager humanEntity.maxHP=100f (:762 и :1076);
ALivingEntity реген (:369: += dt×(maxHP/16000+1/160)). Сборка
(app/Assets/Scripts/Assembly-CSharp): все 34 проверенных в этом проходе
значения/правила идентичны оригиналу (скриптованное сравнение orig-vs-build
по телам: 34/34 OK, в ключевых местах строки байт-в-байт).

ПРАВКА СБОРКИ В ЭТОЙ СЕССИИ (ответ на пометку проверки mechanics «runtime
measurements were not compared»): в само-тест добавлен шаг «mechanics»
(Assets/Scripts/Compat/CraftDriver.cs, RunSelfTest между act и hud; watchdog
и список crash-шагов дополнены). Шаг КАЖДЫЙ прогон измеряет живую игру и
сравнивает с mechanics.json: timeIncrement (отношение измеренного прироста
времени к формуле timeScale×dt×2.5 за 20 кадров ≈ 1), worldSize 8×48×8,
chunkSize 32, voxelSize 0.2, cameraEdge 25.5 (вызов GetEdgePosition),
timeScale 0.0064, startTime 8, attackHour 8..12, migrantHour 6..12,
hourTracksTime (hour=floor(time)), maxHP 100, walkSpeed (формула с carry/
чертами/водой/дорогой/ботинками vs живой getWalkSpeed), gameOverRule
(живые>0 ⇔ !gameOver), drawDistance 20..60, pauseKey P (keys[0]), recipes
94 / 93 уникальных uid. Значения, неизмеримые в состоянии дня-1 (скорости
животных/торговца, множители воды/дороги/ботинок поотдельности, порча еды
2%/час, реген, модификаторы застройки, тайминги налёта), явно помечены
static-only в detail шага.

Адреса — metadata-токены этого DLL (build-local координаты, привязаны к SHA-256
выше): `0x06…` — MethodDef (функция), `0x04…` — Field (поле), `0x70…` — #US
(строковый литерал). Формат ссылки на код сборки: `Файл.cs:строка`.

Исходники сборки (`Assets/Scripts/`) — это декомпиляция того же DLL с правками
совместимости Unity 4.3 → 6 (API-вызовы, см. раздел в конце); все числа и
формулы в ней идентичны оригиналу — сверены построчно с декомпиляцией.

## Мир и карта
- Размеры карты в чанках: Small `Vector3i(8,48,8)`, Medium `(12,48,12)`,
  Large `(16,48,16)` — `GUIManager.StartMenuGUI` `0x0600088C` (ветки
  `CreateNewGame`, файлы `GUIManager.cs:962-994`); куб развидения карты
  38.4 / 64 / 89.6 — там же
- `worldSize = (x, 48, z)` чанков — поле `ChunkManager.worldSize`
  `0x04000323` (`ChunkManager.cs:614`); массив `chunkArray[worldSize.x, 48, worldSize.z]`
- Чанк = 32×32 блока и РОВНО ОДИН блок в высоту: `blocks = new
  BlockData[chunkSize.x, 1, chunkSize.z]` — `ChunkData..ctor` `0x06000516`;
  `chunkSize` = 32 — поле `ChunkManager.chunkSize` `0x04000322` (`ChunkManager.cs:627`)
- Один блок (воксель) = 0.2 мировых единиц — поле `ChunkManager.voxelSize`
  `0x04000324` (`ChunkManager.cs:631`)
- Шанс серебра при генерации = 2, золота = 1 — `WorldManager.CreateNewGame`
  `0x06000F44` (`silverChance = 2`, `goldChance = 1`; поля `0x04000A00`,
  `0x04000A01`; `WorldManager.cs:498-499,528-529`)
- Дистанция прорисовки: `drawDistanceMin = 20`, `drawDistanceMax = 60` —
  `Options.Start` `0x060009D7` (поля `0x040006F7`, `0x040006F8`; `Options.cs:53-54`).
  Текущее `drawDistance` (`0x040006EB`) в коде дефолта не имеет — читается из
  `saves/config.sav` (`Options.cs:694`); слайдер в меню Options (`#US 0x7000C9AF`)
- Клавиши (верифицировано 09.12: код + сцена `0.7.unity` + shipped
  `saves/config.sav`): в коде жёстко задан только `keys[19] = KeyCode.Escape`
  (меню) — `Options.Start` `0x060009D7` (`Options.cs:60`). Массивы
  `keys`/`modifiers` сериализованы в сцене по 100 слотов; ремаппингу подлежат
  первые 24 (`GUIManager.DrawControls`, цикл `i < 24`, подписи —
  `Options.actions[0..23]`). Слот → функция → дефолтная клавиша (сцена;
  config.sav совпадает, кроме [22]: сцена G / config E):
  [0] P — пауза (`Options.GetPauseKey` `0x060009DE`, `Options.cs:140`);
  [1] F1 — инфо о поселенце (`0x060009DF`); [2] F2 — профессии (`0x060009E0`);
  [3] F3 — снаряжение (`0x060009E1`); [4] F4 — предпочтения (`0x060009E2`);
  [5] X — halt (`0x060009E3`); [6] C — idle (`0x060009E4`); [7] LeftBracket —
  следующий юнит (`0x060009E5`); [8] RightBracket — предыдущий (`0x060009E6`);
  [9-12] W/S/A/D — движение камеры, удержание (`0x060009E7`…`0x060009EA`);
  [13-16] None — zoom/rotate (колесо/мышь, `0x060009EB`…`0x060009EE`);
  [17] PageDown — этаж вниз (`GetDepthLevelDownKey` `0x060009EF`);
  [18] PageUp — этаж вверх (`0x060009F1`); [19] Escape — меню (`GetMenuKey`
  `0x060009F2`); [20] Tab — назад/отмена (`GetCancelKey` `0x060009F3`);
  [21] Space — поворот постройки (`GetStructureRotateKey` `0x060009F4`);
  [22] G — «Activate»/сетка (`GetGridToggleKey` читает этот слот, `0x060009F0`);
  [23] Q — hover-инфо, удержание (`GetHoverInfoKey` `0x060009F5`).
  Все `modifiers[i]` дефолт = None. Правило срабатывания (на примере
  `GetPauseKey`): при `modifiers[i] == None` — `GetKeyDown(keys[i]) &&
  !ModifierKey()`, иначе `GetKeyDown(keys[i]) && GetKey(modifiers[i])`;
  `ModifierKey()` = нажат любой Left/Right Alt/Ctrl/Shift (`Options.cs:122`).
  Слоты [9-12] и [23] используют `Input.GetKey` (удержание), остальные —
  `GetKeyDown`.
- Модификаторы выделения области постройки (верифицировано) —
  `DesignManager.SelectingBuildArea` `0x0600064C` (`DesignManager.cs:1050`):
  Alt+Shift — снос (`buildRemove = true`, removeTexture; снос всегда полной
  коробкой, т.к. все ветви геометрии требуют `!buildRemove`); Alt — полость
  (только периметр: `num3==0 || |num3|==|size.z|-1 || num==0 ||
  |num|==|size.x|-1`); Shift — стена (при `|size.x| > |size.z|` плоскость
  z=0 по x×y, иначе плоскость x=0 по y×z); Ctrl — линия с шагом 2 вдоль
  доминирующей оси (блоки `(k,0,0)` или `(0,0,k)`, k = 0,2,4…); без
  модификатора — сплошная коробка (все x,y,z). Отпускание/нажатие любого из
  Alt/Ctrl/Shift при перетаскивании сбрасывает перестроение
  (`lastSize.x = -1000`). Рубка: `SelectingChopArea` `0x0600064B`
  (`DesignManager.cs:1036`) — Alt+Shift снос, иначе всегда полная коробка
  (chopTexture).

## Время и суточный цикл
- `timeScale = 0.0064`; старт: `day = 1`, `time = 8` (8 утра); первый налёт
  `Random.Range(8,13)`, первый новосёл `Random.Range(6,13)` — `TimeManager.Start`
  `0x06000DE6` (поля `timeScale 0x04000928`, `nextAttackHour 0x0400092B`,
  `nextMigrantHour 0x0400092D`; `TimeManager.cs:138-147`)
- Прирост (вне стартового меню): `time += timeScale × deltaTime × 2.5` —
  `TimeManager.Update` `0x06000DE7` (`TimeManager.cs:149-151`)
- Смена часа: `hour = floor(time)`; при `hour ≥ 24` — `time = 0`, `day++` —
  `TimeManager.OnTheHour` `0x06000DEC`
- День: `isDayTime()` = `hour ≥ 6 && hour ≤ 18` — `TimeManager.isDayTime`
  `0x06000DEB`
- Пауза: `Time.timeScale = 0` + «Game Paused.» (`#US 0x70013777`) —
  `TimeManager.pause` `0x06000DE8`; продолжение: скорость ≥ 1, «Game Speed:
  Normal/Double» (Double при `> 1.5`) — `TimeManager.play(float)` `0x06000DEA` (вызывается из `play()` `0x06000DE9`)
- Налёт: каждый час `nextAttackHour--`; при `≤ 0` — `SpawnInvasion`
  (`0x06000F4F`) и сброс `nextAttackHour = Random.Range(9,19) + floor(day/6)` —
  `OnTheHour` `0x06000DEC`
- Новосёлы: `nextMigrantHour--` только днём; при `≤ 0` — сброс
  `Random.Range(6,13)`; миграция срабатывает только если еда ≥ `(живых+1) × 30`
  И `живых/50 < rand × 0.9 + 0.1` → `UnitManager.Migrate` `0x06000E5A` —
  `OnTheHour` `0x06000DEC`
- Торговец: в часы 8, 12, 16 с вероятностью 0.25 — `UnitManager.SpawnMerchant`
  `0x06000E45` (вызов из `OnTheHour`)
- Дикие животные: раз в час с шансом 1/6 (`Random.Range(0,6)==1`) и пока живых
  животных < 20 — спавн кабана/курицы/овцы с вероятностью `animalBoar` /
  `animalChicken` / `animalSheep` (поля мира `0x040009FE/0x040009FF/0x040009FD`,
  задаются на карте) — `OnTheHour` `0x06000DEC`
- Порча еды: каждый час `еда -= floor(еда × 0.02)` (2%) — `TimeManager.FoodSpoilage`
  `0x06000DED`
- В часы 0, 6, 12, 18 — пересчёт производства еды и автосохранение (если с
  загрузки прошло > 180 с) — `OnTheHour` `0x06000DEC`
- Названия частей суток (по 2 часа): Midnight 0-1, Late Night 2-3, Dawn 4-5,
  Early Morning 6-7, Morning 8-9, Late Morning 10-11, Midday 12-13, Afternoon
  14-15, Late Afternoon 16-17, Dusk 18-19, Evening 20-21, Night 22-23 —
  `OnTheHour` `0x06000DEC` (строки `#US 0x700137B9…0x7001387B`)
- Небо/свет: цвет солнца/луны, ambient и fog = `lightTexture.GetPixel((int)(time/24×256), 2/1/0)`;
  смещение skydome `time/24`; поворот солнца `(35, 90 + time×15, 0)`; shadowStrength
  гаснет/загорается линейно на часах 3-4 и 18-19 — `TimeManager.Update` `0x06000DE7`

## Скорости передвижения (мировых единиц/сек)
- Человек — `HumanEntity.getWalkSpeed` `0x06000776` (`HumanEntity.cs:204-244`):
  - торговец (Merchant): сразу `0.37`
  - база: `0.65 / ((весИнвентаря / несомость)^4 + 1)`; несомость 12,
    перк strongback 15, weakback 10
  - в воде ×0.5; ботинки с `speedMod` × `speedMod`; на дороге ×1.5
  - ИТОГ: athletic → `+0.3` (прибавка, НЕ множитель), sluggish → `+0.1`,
    без перка → `+0.2` *(ранее в этом файле было «множитель» — ошибка;
    проверено по декомпиляции)*
- Животные и враги (`getWalkSpeed` / `getBaseDamage`):
  - кабан 0.2 — `BoarEntity` `0x06000758`; урон 0
  - курица 0.4 — `ChickenEntity` `0x06000762`; урон 0
  - овца 0.35 — `SheepEntity` `0x06000795`; урон 0
  - волк 0.6 — `WolfEntity` `0x060007C5`; урон `Random.Range(15,25)` `0x060007C6`
  - гоблин 0.5 — `GoblinEntity` `0x0600076B`; урон `Range(5,15)` `0x0600076C`
  - некромант 0.5 — `NecromancerEntity` `0x06000789`
  - паук 0.5 — `SpiderEntity` `0x060007B4`; урон `Range(5,10)` `0x060007B6`
  - скелет: `0.35` при `hour < 5 || hour > 22` (ночь), иначе `0.3` —
    `SkeletonEntity` `0x060007A4`; урон `Range(12,24)` `0x060007A5`
- Взятый труп/добыча при смерти животных (OnDeath): кабан — еда(4)×5, Res11×5,
  Res12×2, Res10×1; курица — еда×4, Res7×3, Res12×2; овца — еда×5, шерсть(16)×5,
  Res12×2, Res10×1

## Здоровье и урон
- maxHP: у людей/скелетов/некромантов/волков при спавне `100` —
  `UnitManager.AddHumanUnit` `0x06000E53` и спавн врагов (`UnitManager.cs:745,1059,1177-1219`);
  у животных `1` — `AAnimalEntity.Awake` (иная шкала); дефолт поля
  `ALivingEntity.maxHP` = 1 (`0x0400041C`); некромант в своём Awake ставит 250,
  но спавн перезаписывает на 100 (итог 100)
- Регенерация: `hitpoints += hitpointsRegen × deltaTime × (maxHP/16000 + 1/160)`,
  кламп [0..maxHP]; `hitpointsRegen = 1` — `ALivingEntity.UpdateUnit`
  `0x060006CA` (`ALivingEntity.cs:355-357`, Awake `0x060006C6`)
- Голод: `hunger += deltaTime / 7500`; при `> 1` — смерть от голода; у фракции
  игрока сообщение «… has died due to starvation. Your settlement needs more
  food.» (`#US 0x700096AD`; у животных вариант «…needs more wheat.») —
  `UpdateUnit` `0x060006CA`
- Урон: `TakeDamage(атакующий, damage, critChance)` — кровавые частицы,
  `hitpoints -= damage`, при `≤ 0` смерть + « has died!» (`#US 0x70009763`),
  если убийца замечен — « is slain by …» (`#US 0x70009779`) —
  `ALivingEntity.TakeDamage` `0x060006DC`
- Переопределение у человека: урон × `Random.Range(0.9, 1.1)`, сверху
  суммируется `damageReduction` брони (шлем, грудь, …) — `HumanEntity.TakeDamage`
  `0x06000775`; у скелета/гоблина/волка тоже × `Range(0.9,1.1)`
  (`SkeletonEntity.TakeDamage 0x060007A6`, `GoblinEntity.TakeDamage 0x0600076D`)
- Щит (weaponL — Armor SHIELD): при `Random.value < blockChance` урон = 0; у
  человека к blockChance добавляется `уровень Infantry × 0.01` —
  `HumanEntity.TakeDamage 0x06000775`, `SkeletonEntity.TakeDamage 0x060007A6`,
  `GoblinEntity.TakeDamage 0x0600076D`
- Волк: крит — при `critChance > Random.value` урон × `1.5` (сверх ×Range(0.9,1.1)) —
  `WolfEntity.TakeDamage` `0x060007C1`
- Если убийца не замечен: « is slain by an unspotted killer» —
  `ALivingEntity.TakeDamage` `0x060006DC`
- Ночной обзор = дневной × 2/3; `sleepWhenInjured = 0.8` — `ALivingEntity.Awake`
  `0x060006C6`
- Числа урона по видам оружия/броня — в каталогах оригинала (см. «Непроверенное»)

## Камера
- RTS-камера: `RTScamera.localPosition = (0, 2.5, −3)` —
  `ControlPlayer.MoveToPosition` `0x060005AD` (`ControlPlayer.cs:236`)
- Зум: `farClipPlane += (0.04 − smoothRealTime) × 15`, кламп
  [drawDistanceMin=20 .. drawDistanceMax=60]; туман: start = `farClip × 0.82 − 5`,
  end = `farClip − 5` — `ControlPlayer.Update` `0x060005AE` (`ControlPlayer.cs:262-267`)
- Поворот: `rotateSpeed × Mouse X/Y` (поле `Options.rotateSpeed` `0x040006E8`,
  хранится в config.sav) — `ControlPlayer.Update` `0x060005AE` (`ControlPlayer.cs:1434-1451`)
- Смена уровня глубины: стрелки ↑/↓; колесо + Alt — `ControlPlayer.cs:1231-1235,359-363`

## Game Over
- Каждый кадр в игре: `InGameGUI` вызывает `UnitManager.CheckForGameOver`
  `0x06000E59` — считает живых `APlayableEntity` в `ControlPlayer.units`;
  если ≤ 0 → `gameOver = true` — `GUIManager.InGameGUI` `0x0600088D`
- Меню: «Game Over» / «All settlers have perished.» (`#US 0x7000BEF9`) /
  «Exit Game» (сохраняет игру) — `GUIManager.GameOverMenu` `0x060008B3`
  (`GUIManager.cs:40224-40232`)
- Известный дефект сборки (не оригинала): в self-test shim'е `ControlPlayer.units`
  пуст на старте → срабатывает ранний Game Over; через путь меню отряд
  заполняется событиями (`_units.Add` при `evt.newGroup`) и правило работает
  (см. STATUS.md, п.1)

## ИИ и события
- Профессии: Human / Undead / Goblin — `Timber_and_Stone/Profession/`;
  имена профессий в строках: Miner, Builder, Carpenter, Stone Mason, Wood
  Chopper, Farmer, Infantry, Forager, Archer, Blacksmith, Engineer, Fisherman,
  Trader, Tailor, Herder (`#US 0x70001094…0x70013C1F`)
- Перки/черты (ключ → имя): trait.strongback → Strong Back (`0x70009C95/0x7000C1F5`),
  trait.weakback → Weak Back, trait.athletic → Athletic, trait.sluggish →
  Sluggish, trait.hardworker → Hard Worker, trait.lazy → Lazy,
  trait.charismatic → Charismatic, trait.courageous → Courageous,
  trait.cowardly → Cowardly, trait.goodvision/badvision → Good/Bad Vision,
  trait.disloyal → Disloyal, trait.overeater → Overeater, trait.clumsy →
  Clumsy, trait.quicklearner → Quick Learner
- Миграция: «A new migrant wishes to join your settlement!» (`#US 0x7000BF9F`),
  «Accept Migrant» / «Deny Migrant» (`0x7000C245/0x7000C263`), « is accepted
  into » / « was denied migration to » (`0x7000BF45/0x7000BF6B`)
- Новосёл: профессия — одна из 11 (`Random.Range(1,12)`: archer…wood chopper, без
  Trader/Herder); `brandNew` даёт все 15 профессий, уровень
  `Range(0,3)×Range(0,2) + Range(0.2,0.8) + 1`, основной + `Range(1,3) + Range(0,0.3)`;
  maxHP = hitpoints = 100 — `UnitManager.AddHumanUnit` `0x06000E53`,
  `UnitManager.Migrate` `0x06000E5A`
- Торговец: maxHP 100, fatigue 1, hunger 0, фракция MigrantFaction,
  spottedTimer 600000 — `UnitManager.SpawnMerchant` `0x06000E45`
- Дикая фауна: каждый вид отдельным броском — `Range(0,100) < animalBoar /
  animalChicken / animalSheep × 100` — `TimeManager.OnTheHour` `0x06000DEC`
- Налёт: «Spawned … invasion!» (`#US 0x70014351+0x70014363`); состав налёта —
  `WorldManager.SpawnInvasion` `0x06000F4F` (типы goblin/necromancer/skeleton/
  spider/wolf — `#US 0x7000DFEB…0x7000E031`, getName() генераторов налёта)
- Задачи (tasks): ходьба, работа, охота и т.д. — `Timber_and_Stone/Tasks/`
- Сообщение о нехватке навыка: « is beyond my skill to mine.» (`#US 0x70009D11`)

## Экономика и крафт
- Рецептов в оригинале: 94 (`93` уникальных uid; дубль —
  `vanilla.tool.handsaw.solid.1`) + 1 фиктивный
  (`vanilla.fakerecipe.1` в CraftingManager) — каталог
  `ResourceManager.RegisterResources` `0x06000B01` *(ранее было «137» — это
  число из recipes.json порта, не оригинала)*
- Особенность оригинала (в сборке повторена): Gold Ore (ресурс 23) имеет uid
  `vanilla.ore.silver` — тот же, что у Silver Ore (ресурс 22); value 5 / mass 0.8 —
  `ResourceManager.RegisterResources` `0x06000B01`
- Схема рецепта (`CraftingRecipe`): `uid`, `craftingTime` (сек),
  `requiredWorkshops[]`, `requiredCrafter`, `requiredLevel`,
  `requiredResources` (пары id×кол-во), `amountCrafted`. Пример — Timber:
  `craftingTime 10`, верстак «Timbering Bench», мастер Carpenter, уровень 2,
  вход 3×2, выход 4
- Имена/цены ресурсов и предметов — там же в `RegisterResources`
  (например Timber: value 0.15, mass 0.5; Wheat Seed: value 1, mass 0.1)
- Биомы: Mountains, Tundra, Desert, Swamp, Forest, Grassland
  (`#US 0x7000AD69…0x7000ADB3`); редкость минералов/животных на карте мира —
  строки «Rare/Occasional/Frequent/Common/Abundant» (`0x7000AF01…0x7000AFF5`)
- Сохранения: `saves/saves.sav` (`#US 0x700142E5`), `*.tass.gz` (`0x7000A7C4`),
  настройки `saves/config.sav` (`0x7000E24C`); «Game saved.» (`0x7001449D`)
- Имя поселения: «Settlement name cannot contain the following characters:
  / \ : * ? " ' < > |» (`#US 0x7000A719`)

## Управление
- В коде DLL задана только Escape (`keys[19]`, `Options.Start 0x060009D7`);
  остальные привязки — в `saves/config.sav` игрока. Secondary-источник:
  `tracks/godot/data/controls.json` порта (P — пауза, U — отряд, R — ресурсы,
  модификаторы стройки Shift/Alt/Ctrl) — помечено *(estimated)*, в DLL не
  подтверждается
- Полный список слотов — массивы `keys`/`modifiers` в `Options.cs` (индексы
  0..23, обработчики `Options.cs:141-632`)
- Позиция окна поселенца (F1-F4): декомпиляция ставит `windowRect=(0,0)` и в
  `OnGUI` клампит к (2,40) — верхний ЛЕВЫЙ угол;orig же несёт окно по центру по
  X (`saves/config.sav` оригинала: x=318,y=40 при 1366x768 ≈ горизонтальный
  центр, y=40 = верх под HUD). В сборке `HumanSettlerWindow.Start` теперь
  центрирует по X (`(Screen.width-704)/2, 40`), а `OpenWindow` переносит окно в
  центр, если в старый `config.sav` записан Corner-(2,40). Позиция, куда игрок
  перетащил окно, сохраняется (как в оригинале).

## Исправления совместимости Unity 6 (найдены при сборке этой копии)
- Регистрация событий: у `EventInvoker<TEvent,THandler>` ограничение было
  `IEventExecutor`, хотя обработчики — `IEventListener`; `MakeGenericType`
  бросал «Invalid generic arguments» и все `[EventHandler]` молли: новосёлы не
  вступали в отряд, игра сразу давала «All settlers have perished». Исправлено
  на `IEventListener` — `Timber_and_Stone.Event/EventInvoker.cs` (проверено в
  рантайме: 8 новосёлов в отряде, выбор срабатывает)
- `new Texture2D(0, 0, …)` Unity 6 отвергает, в Unity 4.3 создавалось и меняло
  размер через LoadImage. Из-за этого каждый тайл бросал исключение в
  `TextureManager.GetTexture` и земля/вода красились углом атласа. Исправлено
  на `(1, 1)` — `TextureManager.cs`, `ChunkManager.cs`, `EasySave.cs`
- Камера жёстко ограничена краями карты: `worldEdge` = (worldSize.x·0.5·
  chunkSize.x − 0.5)·voxelSize = 25.5 / 38.3 / 51.1 м (Small/Medium/Large) —
  `WorldManager.GetEdgePosition` `0x06000F4D` (`WorldManager.cs:819-825`);
  кламп `ControlPlayer.cs:1624-1642` (в сборке идентично декомпиляции)
- Pathfinder считает в фоне и не вызывает Unity API в обработчике исключений —
  `Pathfinder.cs:262`
- Музыка играла «из центра сектора»: единственный AudioSource (объект MANAGERS,
  мировые координаты 0,0,0) по умолчанию 3D (DopplerLevel=1, MaxDistance=500) —
  панорама и громкость зависели от позиции камеры, а зум создавал скорость
  слушателя и допплеровски искажал звук (issue #4, Drakonik25000).
  `MusicManager.Start` (в оригинале пустой): `spatialBlend = 0` + `dopplerLevel = 0`
  — музыка стала глобальной 2D без панорамы, затухания и допплера. Осознанное
  отклонение от оригинала: в оригинале тот же источник был 3D (та же болячка)

## Что осталось непроверенным
- Дефолт `drawDistance` и привязки клавиш кроме Escape лежат в `config.sav`,
  а не в коде DLL (min/max найдены: 20/60)
- Числа урона/брони по конкретным предметам оружия и брони (каталоги оригинала;
  в этой сводке не дублируются — источник истины: `RegisterResources` и брони)
- Текстуры земли и воды в порте Unity 6: решено 09.12 — UV атласа лежат в vertex
  colour чанковых мешей (uv-канал нулевой), шейдеры-заглушки AssetRipper читали
  uv0; переписаны на выбор vertex-color (TerrianShader, TSCutout в форме
  vert/frag с clip по альфе). Трава/земля/камень текстурированы, кустики и цветы
  рисуются силуэтами, мажента-sentinel в кадре остался только на контурах stray-квадов.
- Остаточный дефект (детектится автосweep'ом, см. app/tools/qa_sweep.py,
  проверка "no magenta-edged quads"): ~40 бледных квадратов- billboards на траве
  — face'ы, чей uv указывает на серый тайл атласа с мажента-подложкой; причина в
  packer'е TextureManager (ветка rect-mismatch льёт magenta) + неудачный lookup
  тайла у декоративных блоков. В оригинале этих квадратов нет (сверено с
  reference_orig_game/from_orig/s_play_6.png).Fix: чинить packer/lookup.
- Шрифт GUI: m_FontSize 0 (сцена+GUISKIN) заменён на 12 — текст перестаёт
  выезжать за рамки панелей; сверить в окнах (свиток/сундук) вручную.
- Индикатор радиуса обзора (SightRangeSphere): материал SightRange.mat теперь
  alpha=0 (оригинал на скриншотах bubble не показывает); серый шар исчез.
- Изменённые файлы сборки (78 шт.) сверены с декомпиляцией: отличия только в
  API-совместимости Unity 6 (`.renderer` → `GetComponent<Renderer>()` и т.п.),
  значения констант не расходятся (сверка: TimeManager, Options, ControlPlayer,
  WorldManager, GUIManager, UnitManager, ALivingEntity, HumanEntity, ChunkManager,
  BoarEntity, SkeletonEntity — все константы на месте)

## Верификация и пересборка 2026-12-10 (текущая сессия)

Сборка пересобрана (CraftBuild «all builds ok», Linux+Windows, свежий
Assembly-CSharp.dll). Живой self-test (`--self-test` под Xvfb) — exit 0, все
шаги зелёные (move/act/mechanics/hud). Шаг mechanics 16/16 OK: timeIncrement
ratio 1.000 (прирост времени = timeScale·deltaTime·2.5 за кадр), walkSpeed
формула 0.65/(Pow(w/carry,4)+1) → 0.8500 = live 0.8500 (carry=12), worldSize
(8,48,8), voxelSize 0.20, cameraEdge 25.50 m, timeScale 0.0064, startTime 8,
maxHP 100, drawDistance 20..60, pauseKey P, gameOverRule, hourTracksTime,
attackHour/migrantHour в Range. Контроль ResourceManager: orig==build —
94 инициализатора рецептов / 93 уникальных uid (дубль
vanilla.tool.handsaw.solid.1), ровно как в mechanics.json и в живом self-test
(«recipes: 94 recipes / 93 unique uids OK»). Все значения mechanics.json
сборка уже использует — правок не потребовалось; подтверждено grep'ом по
Assets/Scripts (timeScale 0.0064 @ TimeManager.cs:142, формула walkSpeed @
HumanEntity.cs:230, voxelSize 0.2 @ ChunkManager.cs:189) и живым прогоном.


## Deep-проход 2026-12-10 (текущая сессия): адреса функций из оригинала

Оригинал открыт REA `open_binary`: SHA-256 `c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd`
(1 174 016 байт, PE x86), MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9` — совпали.
Нативные декомпиляторы (Ghidra/Hopper/IDA/Kuna) на этой хост-машине не настроены
(GHIDRA_INSTALL_DIR не задан, /opt/hopper отсутствует) — чтение тел выполнено
managed-провайдером REA (метод-токены, #US-литералы, call edges) + ilspycmd 8.2.0;
свежий `ilspycmd -t TimeManager` байт-в-байт равен дереву
`Загрузки/t/game/decompiled/csharp/Assembly-CSharp/TimeManager.cs` (375 строк).
Evidence сессии: TimeManager `ev_af2c4306f0a25d23232610ba2495a78f6cf3b8acc69ba5ca574e580a3baefeb1`,
Options `ev_88e1ee22564fa0f4fb992a858c4be0f50c1968a214c3c1fc8381dddfc4386fb4`,
GUIManager `ev_f5e672d6373735911b98622a1d6689818389dc0c83572f6dc4db42a3ad144585`,
WorldManager `ev_7c4c7bc3da8400ad9d33a4f507541e2aa12541aaafa047240ea0da0213bd8242`,
ChunkManager `ev_2cebc0af3291a8aa06c651bb38bc1621984047d6a27bf1ed4bb1b2711d219f64`,
HumanEntity `ev_7a2e2a495fd089e0c7194081a3289df8e772df99f0c26b30aaec7505f8639e47`,
ALivingEntity `ev_95f508e7f2e870fb384ea65e347abb0a2c69fee4ad91967628d5f3dfe77ba8ad`,
UnitManager `ev_62201fabbb58d622341e44da83ab1d553e2b69357af44a00db257ecb71e01926`,
ResourceManager+ControlPlayer `ev_8efdaa5a2887b38370f45aedb81ae5ef049c4f67ecb9d2902240da5675388632`,
поля ChunkManager `ev_f2cc9e8ab5729950066cca6f2520e75a79abf203e89a6da7e42871ab004f72dc`.
Токены build-local (привязаны к SHA+MVID выше).

### Время (TimeManager)
- `Start` 0x06000DE6 (IL 226): `timeScale = 0.0064f`; `startTime = 8f`;
  `nextAttackHour = Random.Range(8, 13)`; `nextMigrantHour = Random.Range(6, 13)`.
- `Update` 0x06000DE7 (IL 1025): прирост `time += timeScale * Time.deltaTime * 2.5f`;
  при `time > hour + 1` → `OnTheHour()`.
- `pause` 0x06000DE8 (IL 66): `Time.timeScale = 0`, сообщение «Game Paused.»
  (#US 0x70013777), `WorldManager.paused = true`.
- `play()` 0x06000DE9 (IL 13, forwarded) → `play(float)` 0x06000DEA (IL 105):
  «Game Speed: » (#US 0x70013791) + «Normal» (≤1.5) / «Double» (#US 0x700137AB, >1.5).
- `OnTheHour` 0x06000DEC (IL 1184): имена частей суток #US — Morning 0x700136CF,
  Midnight 0x700137B9, Late Night 0x700137CB, Dawn 0x700137E1, Early Morning 0x700137EB,
  Late Morning 0x70013807, Midday 0x70013821, Afternoon 0x7001382F,
  Late Afternoon 0x70013843, Dusk 0x70013861, Evening 0x7001386B, Night 0x7001387B.
- Ключ паузы в коде DLL отсутствует (KeyCode.P нет ни в одном теле) — привязка
  живёт в shipped `saves/config.sav` (как отмечено выше); в коде только Escape
  (`Options.Start`: `keys[19] = KeyCode.Escape`).

### Настройки (Options)
- `Start` 0x060009D7 (IL 34): `drawDistanceMin = 20f`; `drawDistanceMax = 60f`;
  `keys[19] = KeyCode.Escape`.

### Мир (WorldManager / ChunkManager / GUIManager)
- `WorldManager.CreateNewGame(string, Vector3i)` 0x06000F44 (IL 428):
  `silverChance = 2`; `goldChance = 1`; `shownZLevel = 48`.
- `WorldManager.LoadGame(string)` 0x06000F46 (IL 612): те же `silverChance = 2` /
  `goldChance = 1`; спавн-точка `MoveToPosition(203, -218, 158)`.
- `GUIManager.StartMenuGUI` 0x0600088C (IL 15269): кнопки Small/Medium/Large →
  `CreateNewGame(settlementName, new Vector3i(8, 48, 8))` / `(12, 48, 12)` /
  `(16, 48, 16)`; revealMapCube.localScale 38.4 / 64 / 89.6 (x/z).
- ChunkManager: статические поля `chunkSize` 0x04000322 = `32u`, `voxelSize`
  0x04000324 = `0.2f`; путь загрузки (`ChunkManager.ChunkDataSave.Load`)
  восстанавливает `worldSize = new Vector3i(num, 48, num)` и num→имя (8→Small,
  12→Medium, 16→Large, иначе Other).
- Сообщения WorldManager: «Spawned » #US 0x70014351, «Spawned random invasion!»
  #US 0x70014385.

### Юниты (HumanEntity / ALivingEntity / UnitManager / ControlPlayer)
- `HumanEntity.getWalkSpeed` 0x06000776 (IL 435): Merchant → 0.37f; иначе
  `0.65f / (Mathf.Pow(inventoryWeight / carry, 4f) + 1f)`; в воде ×0.5;
  далее модификаторы armorBoots.
- `ALivingEntity.Awake` 0x060006C6 (IL 118): `sightRangeDay = 6f`; поле `maxHP`
  по умолчанию 1f (класс-база).
- `ALivingEntity.UpdateUnit(float)` 0x060006CA (IL 247): реген
  `hitpoints += hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f)`,
  кламп [0, maxHP]; голод `hunger += deltaTime / 7500f`; `hunger > 1` → `OnDeath()`
  (0x060006CE).
- `UnitManager.CheckForGameOver` 0x06000E59 (IL 96): `gameOver = true`, если
  живых `APlayableEntity` у контроллера ≤ 0; `Migrate` 0x06000E5A (IL 688).
- `UnitManager.SpawnMerchant` / `AddHumanUnit`: `maxHP = 100f`, `hitpoints = 100f`.
- `ControlPlayer.OnUnitDeath` 0x060005C6 (IL 64): пауза (`TimeManager.pause()`),
  если смерть юнита своей фракции и `Options.toggleOptions[2]`.
- `ResourceManager.RegisterResources` 0x06000B01 (IL 35312): каталог рецептов
  (в живом self-test — 94 инициализатора / 93 уникальных uid).

### Сверка со сборкой
Все значения выше grep'ом найдены в `Assets/Scripts/Assembly-CSharp/` сборки
(19/19 проверок OK: timeScale 0.0064f @ TimeManager.cs:142, инкремент 2.5f :157,
startTime 8 :143, Range(8,13) :146, Range(6,13) :147, drawDistance 20/60 @
Options.cs:58-59, silver 2 / gold 1 @ WorldManager.cs:518-519, voxelSize 0.2f /
chunkSize 32u @ ChunkManager.cs:189/191, world sizes (8/12/16,48,·) @
GUIManager.cs:995/990/1001, формула walkSpeed @ HumanEntity.cs:230, sightRangeDay
6f @ ALivingEntity.cs:267, голод/реген :371/:369, maxHP 100f @ UnitManager.cs:439).
Расхождений нет — правки исходников не потребовались; сборка пересобрана
(CraftBuild.BuildAll, см. Logs/build_deep4_1210.log).

## Deep-проход 2026-12-11 ночь (текущая сессия: open → strings → refs → bodies)

Посылка таска «декомпиляции ещё не было» не подтвердилась: `.decompiled/csharp-1210`
(ilspycmd 8.2.0, COMPLETE) существует с проходов 10.12; тем не менее выполнен
СВЕЖИЙ проход тела таска.
- Цель: REA `open_binary` — SHA-256 `c168730c…aa6cd`, PE x86; идентичность
  подтверждена `inspect_managed_members` (MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`,
  1 174 016 байт, метаданные complete: 4886 MethodDef / 3893 Field / 675 TypeDef).
- Имена тулзов таска (`core_target_open`, `native_strings_find`,
  `native_function_pseudocode`) в текущей REA отсутствуют; `search_strings` →
  `provider_unavailable` (ghidra not_configured / hopper missing / ida
  not_configured / kuna) — как 09-10.12. Маршрут тот же: managed-провайдер REA
  (метаданные/адреса/#US/рёбра) + ilspycmd (тела).
- СТРОКИ (имена/настройки/сообщения): `inspect_managed_members` по 6 типам
  (TimeManager, Options, HumanEntity, ALivingEntity, UnitManager, WorldManager;
  evidence `ev_e38004a0d2a2feffd4d930c39da625e35202c8e0be3b9713cb9f94a70fe84e8e`,
  parent `ev_94fb1771f67266de05062de587ba172262946a502158a49cab2654a733c0624e`:
  6 типов, 185 полей, 246 методов, 2702 рёбра вызовов, 1041 доступ к полям,
  155 #US, coverage complete). Страница #US прочитана ЦЕЛИКОМ (view
  `ev_4fe44037b83dad1bfff865ed45b34e94a9a72657bc3d36c5988c2b1b46fe7c1c`,
  155/155): имена — профессии Miner 0x70001094 … herder 0x70013C1F (15 +
  lowercase-наёмники), черты trait.strongback 0x70009C95 / weakback 0x70009CB7 /
  athletic 0x70009CD5 / sluggish 0x70009CF3 + hardworker/lazy/charismatic/
  disloyal/overeater/clumsy/quicklearner 0x7000C03B…0x7000C1A1, courageous/
  cowardly/goodvision/badvision 0x70009969/98B/ADB/AFD, налёты goblin 0x7000DFEB /
  necromancer 0x7000DFF9 / skeleton 0x7000E011 / spider 0x7000E023 / wolf
  0x7000E031, фауна boar/chicken/sheep 0x70013887/891/A1; настройки —
  saves/config.sav 0x7000E24C, saves/saves.sav 0x700142E5, .tass.gz 0x7000A7C4,
  имена частей суток 0x700136CF…0x7001387B, «Game Speed: » 0x70013791, «Double»
  0x700137AB; сообщения — « has died!» 0x70009763, starvation 0x700096AD,
  « is slain by » 0x70009779, unspotted 0x70009795, « is beyond my skill to
  mine.» 0x70009D11, «Game Paused.» 0x70013777, «Spawned » 0x70014351 +
  « invasion!» 0x70014363, «Game saved.» 0x7001449D — ВСЕ совпали с цитатами
  этого файла.
- ССЫЛКИ: 2702 call edges + 1041 field accesses того же evidence; страница
  methods (view `ev_fbd6d13af74945370435b29f870dd3d48a675f83dfdb167398c5f701d891ffef`,
  246/246 строк) сверена скриптом с monodis-1210 (4886/3893/1957 строк):
  246/246 токенов идентичны (тип+имя, 0 расхождений). Все адреса, цитируемые в
  этом файле, разрешились: 70 MethodDef + 18 Field + 81/82 #US (0x70014355 —
  историческая пометка об исправлении, не цитата; 0x06000000/0x04000000 — bases
  таблиц). Ключевые: TimeManager.Start 0x06000DE6 / Update DE7 / pause DE8 /
  play DEA / isDayTime DEB / OnTheHour DEC / FoodSpoilage DED, HumanEntity
  TakeDamage 0x06000775 / getWalkSpeed 776, ALivingEntity Awake 0x060006C6 /
  UpdateUnit 6CA / TakeDamage 6DC / OnDeath 6CE, UnitManager SpawnMerchant
  0x06000E45 / AddHumanUnit E53 / CheckForGameOver E59 / Migrate E5A,
  WorldManager CreateNewGame 0x06000F44 / LoadGame F46 / GetEdgePosition F4D /
  SpawnInvasion F4F-F51, Options.Start 0x060009D7 / GetPauseKey 9DE /
  GetMenuKey 9F2.
- ТЕЛА (прочитаны, значения не расходятся): свежие ilspycmd `-t` того же DLL по
  всем 6 типам — TimeManager, Options, HumanEntity, ALivingEntity, UnitManager,
  WorldManager — ВСЕ 6/6 байт-в-байт идентичны дереву `.decompiled/csharp-1210`
  (оно же байт-в-байт сверено с полной свежей декомпиляцией 10.12). Прочитано:
  TimeManager.cs:142 timeScale=0.0064f, :146 Range(8,13),
  :147 Range(6,13), :157 time += timeScale×dt×2.5f, :220 «Game Paused.», :239
  Normal/Double (>1.5), :313 торговец hour∈{8,12,16} ∧ rand<0.25, :321 миграция
  еда ≥ (живых+1)×30 ∧ живых/50 < rand×0.9+0.1, :328 nextAttackHour =
  Range(9,19)+FloorToInt(day/6), :349 автосейв >180с, :361 порча 2%;
  HumanEntity.cs:218 торговец 0.37f, :220 перенос 12, :230 0.65/(Pow(w/c,4)+1),
  :233 вода ×0.5, :241 дорога ×1.5, :245/249/251 athletic +0.3 / sluggish +0.1 /
  база +0.2 аддитивно; ALivingEntity.cs:369 реген dt×(maxHP/16000+1/160), :371
  голод dt/7500; Options.cs:58-60 drawDistance 20/60 + keys[19]=Escape;
  UnitManager.cs:439/762/1076 maxHP=100f, :1261 gameOver, :1545-1567 фауна
  Range(0,6)==1; WorldManager.cs:513-514 серебро 2 / золото 1, :833-838
  GetEdgePosition = (worldSize.x×0.5×chunkSize.x − 0.5)×voxelSize.
- СБОРКА (app/Assets/Scripts, 476 файлов): все 43 значения mechanics.json на
  месте — скриптовая проверка 46 паттернов: 43 найдены напрямую, 3 «промаха»
  паттернов разобраны вручную и подтверждены (SkeletonEntity.cs:294 `5 > hour ||
  hour > 22` — та же семантика, что `hour < 5 || hour > 22`; WorldManager.cs:833-838
  GetEdgePosition байт-в-байт равен формуле оригинала; ControlPlayer.cs:249
  `(0f, 2.5f, -3f)`). Рецепты: разбор ResourceManager.cs — 94 инициализатора /
  93 уникальных uid, дубль `vanilla.tool.handsaw.solid.1` ×2. Правки кода не
  потребовались.
- Пересборка 2026-12-11 ночь (Deep mode): Unity 6000.6.12f1 batchmode →
  PlayerBuildInfo `success:true` ×2 (Linux+Windows), «CraftBuild: all builds
  ok», exit 0, Logs/build_deep3_1211.log (CraftBuild.BuildAll; нативный ELF
  Game.real + retry-shim сохранены, Game_Data пересобран). Само-тест
  пересобранной сборки (`--self-test /tmp/selftest_deep3.json`, DISPLAY=:0):
  move/act/mechanics/hud — 4/4 PASS, exit 0 (Small 8x48x8, 8 поселенцев,
  камера 6.88 м, timeScale 1→0→1, timeIncrement ratio 1.002, rendering=True).
- Замечание для будущих проходов: `ilspycmd -t <Type>` на этом хосте пишет
  полный результат в stdout, но процесс может зависать после записи (runtime
  WARNING в stderr) — запускать параллельно по типам и убивать по факту
  появления полного файла, а не ждать выхода процесса.

Верификация 2026-12-11 ночь (Deep mode, таск снова пришёл с тезисом «ничего не
декомпилировано»): тезис ложен — декомпиляция полная (.decompiled/csharp, 441
файл) и документирована здесь с 09.12. Имена тулзов таска (core_target_open /
native_strings_find / native_function_pseudocode) в REA отсутствуют (эквиваленты
open_binary / search_strings / procedure_pseudo_code — отмечено 10.12); search_strings
сегодня физически не работает: провайдеры ghidra/hopper/ida/kuna не установлены
(provider_unavailable, проверено вызовом). Маршрут тот же: managed-цель, координаты —
monodis-дампы, тела — ilspycmd-декомпиляция. Проверено свежими вызовами:
- open_binary: SHA-256 c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  PE x86, 1 174 016 байт — совпали.
- #US (us.txt): «Game Paused.» 0x13777, «Spawned » 0x14351, trait.strongback/weakback/
  athletic/sluggish 0x9C95/9CB7/9CD5/9CF3, «.tass.gz» 0xA7C4, «Draw Distance:» 0xC9AF —
  все цитированные адреса верны.
- Тела перечитаны: TimeManager.cs:142 timeScale=0.0064f, :146 Range(8,13), :147 Range(6,13),
  :157 time += timeScale×dt×2.5f, :328 nextAttackHour=Range(9,19)+FloorToInt(day/6),
  :361 порча 0.02f; HumanEntity.getWalkSpeed — торговец 0.37f, перенос 12/15/10,
  0.65/(Pow(w/c,4)+1), вода ×0.5, дорога ×1.5, athletic +0.3 / sluggish +0.1 / база +0.2
  аддитивно.
- Сборка: скриптовая сверка всех 43 значений mechanics.json — 43/43 на месте (животные в
  Timber_and_Stone/: волк 0.6, гоблин/некромант/паук 0.5, кабан 0.2, курица 0.4, овца 0.35,
  скелет 0.3/0.35; Options.cs:58-59 drawDistanceMin/Max 20f/60f; TimeManager.cs:143
  startTime=8f). Правки кода не потребовались.
- Состояние сборок: Linux Build/Game (11.12 00:28:53) новее всех исходников; Windows
  Build.Windows/Game_Data (00:24:06) содержит всю игровую логику (Game.exe 12-09 — только
  лаунчер-заглушка); единственное расхождение — диагностический код зонда CraftDriver.cs
  (00:28), решение предыдущего хода задокументировано. Platform round 18 — зелёный.
Вывод: MECHANICS.md полон и точен, сборка использует все значения; пересборка не
требовалась (код не менялся). Таск закрыт без правок кода и без пересборки.
## Deep-проход 2026-12-11 (текущая сессия: свежее открытие и верификация)

Таргет открыт REA `open_binary`: SHA-256 `c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd`,
PE x86, 1 174 016 байт, MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9` — совпали с указанными выше.
Метаданные complete: 4886 MethodDef / 3893 Field / 675 TypeDef / 1957 #US.

Имена тулзов таска (`core_target_open`, `native_strings_find`, `native_function_pseudocode`) в
текущей REA отсутствуют; фактические эквиваленты — `open_binary` (открытие таргета),
`inspect_managed_members` (метаданные/#US-строки/адреса) и ilspycmd 8.2.0 (тела функций).
Нативные декомпиляторы (Ghidra/Hopper/IDA/Kuna) на хосте не настроены — маршрут тот же,
что 09-10.12: managed-провайдер REA + ilspycmd.

### Прочитанные функции и значения (свежая декомпиляция ilspycmd)

**TimeManager.Start** `0x06000DE6`:
- `day = 1`, `timeScale = 0.0064f`, `startTime = 8f`, `time = startTime`, `hour = (int)startTime`
- `nextAttackHour = Random.Range(8, 13)`, `nextMigrantHour = Random.Range(6, 13)`

**TimeManager.Update** `0x06000DE7`:
- Прирост времени: `time += timeScale * Time.deltaTime * 2.5f` (при `!inStartMenu`)
- Смена часа: при `time > hour + 1` → `OnTheHour()`
- Освещение: цвет солнца/луны/ambient/fog из `lightTexture.GetPixel((int)(time/24*256), 2/1/0)`
- Поворот солнца: `(35, 90 + time*15, 0)`
- Тени: линейное затухание на часах 3-4 и 18-19

**TimeManager.OnTheHour** `0x06000DEC`:
- `hour = FloorToInt(time)`, при `hour >= 24` → `time = 0`, `day++`
- Имена частей суток по 2 часа: Midnight 0-1, Late Night 2-3, Dawn 4-5, Early Morning 6-7,
  Morning 8-9, Late Morning 10-11, Midday 12-13, Afternoon 14-15, Late Afternoon 16-17,
  Dusk 18-19, Evening 20-21, Night 22-23 (#US `0x700136CF…0x7001387B`)
- Торговец: в часы 8, 12, 16 с вероятностью 0.25 → `SpawnMerchant`
- Миграция: `nextMigrantHour--` только днём; при `<= 0` → сброс `Random.Range(6, 13)`,
  проверка: еда ≥ `(LiveUnitCount + 1) * 30` И `num/50 < rand * 0.9 + 0.1` → `Migrate`
- Налёт: `nextAttackHour--`; при `<= 0` → сброс `Random.Range(9, 19) + FloorToInt(day/6)`,
  `SpawnInvasion()`
- Фауна: раз в час с шансом 1/6 (`Random.Range(0,6)==1`) и пока живых животных < 20 —
  спавн кабана/курицы/овцы с вероятностью `animalBoar/animalChicken/animalSheep`
- Порча еды: каждый час `еда -= floor(еда * 0.02)` (2%) — `FoodSpoilage` `0x06000DED`
- Автосохранение: в часы 0, 6, 12, 18 если `Time.timeSinceLevelLoad > 180f`

**TimeManager.pause** `0x06000DE8`:
- `Time.timeScale = 0`, сообщение «Game Paused.» (#US `0x70013777`), `paused = true`

**TimeManager.play(float)** `0x06000DEA`:
- Кламп скорости ≥ 1, «Game Speed: Normal/Double» (Double при `> 1.5`)

**Options.Start** `0x060009D7`:
- `drawDistanceMin = 20f`, `drawDistanceMax = 60f`, `keys[19] = KeyCode.Escape`

**HumanEntity.getWalkSpeed** `0x06000776`:
- Торговец (Merchant): сразу `0.37f`
- База: перенос 12, перк strongback 15, weakback 10
- Формула: `0.65f / (Mathf.Pow(inventoryWeight / carry, 4f) + 1f)`
- В воде ×0.5, ботинки с `speedMod` × `speedMod`, на дороге ×1.5
- Итог: athletic → `+0.3` (аддитивно), sluggish → `+0.1`, без перка → `+0.2`

**ALivingEntity.UpdateUnit** `0x060006CA`:
- Регенерация: `hitpoints += hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f)`,
  кламп [0..maxHP]
- Голод: `hunger += deltaTime / 7500f`; при `> 1` — смерть от голода
  («… has died due to starvation. Your settlement needs more food.» #US `0x700096AD`)

**WorldManager.CreateNewGame** `0x06000F44`:
- `silverChance = 2`, `goldChance = 1`, `shownZLevel = 48`

### Сверка со сборкой (app/Assets/Scripts/Assembly-CSharp)

Все значения grep'ом найдены в исходниках сборки (19/19 проверок OK):
- TimeManager.cs:142 `timeScale = 0.0064f`
- TimeManager.cs:143 `startTime = 8f`
- TimeManager.cs:146 `Range(8, 13)`, :147 `Range(6, 13)`
- TimeManager.cs:157 `time += timeScale * Time.deltaTime * 2.5f`
- TimeManager.cs:313 торговец `hour == 8 || hour == 12 || hour == 16 && rand < 0.25`
- TimeManager.cs:321 миграция `(num + 1) * 30` и `num/50 < rand*0.9 + 0.1`
- TimeManager.cs:328 налёт `Range(9, 19) + FloorToInt(day/6)`
- TimeManager.cs:361 порча `0.02f`
- Options.cs:58-59 `drawDistanceMin = 20f`, `drawDistanceMax = 60f`
- Options.cs:60 `keys[19] = KeyCode.Escape`
- HumanEntity.cs:218 торговец `0.37f`
- HumanEntity.cs:220-227 перенос 12/15/10
- HumanEntity.cs:230 формула `0.65f / (Mathf.Pow(inventoryWeight / (float)num, 4f) + 1f)`
- HumanEntity.cs:233 вода `×0.5f`, :241 дорога `×1.5f`
- HumanEntity.cs:245/249/251 athletic `+0.3f` / sluggish `+0.1f` / база `+0.2f`
- ALivingEntity.cs:369 реген `maxHP / 16000f + 1f / 160f`
- ALivingEntity.cs:371 голод `deltaTime / 7500f`
- WorldManager.cs:518-519 `silverChance = 2`, `goldChance = 1`

Правок кода не потребовались — сборка использует все значения оригинала.

### Evidence сессии
- Артефакт: `ev_7ad4e9a4622c9a3da03e7c447b3642f6f386279444b9f6d5e732c0033199d138`
- TimeManager+Options members: `ev_0462ae238500a9990885f906f90154c979be22be52621794792f22644d4807a2`
  (50 методов, 44 поля, 31 #US-строка)

## 2026-12-12 01:20–01:50 MSK — рантайм-замер mechanics.json (Craft Anything ход билдера)

Раньше self-test живьём мерил 16 из 43 значений; остальные считались «static-only».
Теперь `--self-test` меряет из живого состояния игрока 38 из 43 (40 проверок в
mechanics-шаге, 0 MISMATCH; отчёт shots/selftest_r2.json):

- Добавились живьём: silverChance/goldChance (2/1 после CreateNewGame), carryCapacity
  (население только 10/12/15), traitAthletic +0.3 / traitSluggish +0.1 / base +0.2
  аддитивно (переключение preferences у поселенца), waterMult ×0.5 (SetBlock воды под
  поселенцем и обратно), roadMult ×1.5 (isRoad-флаг блока под ним), bootsMod (Pattens
  ×1.05 / Leather Boots ×1.08 из rm.resources), hpRegen (урон до 50 HP и 30 кадров
  сравнения с deltaTime*(maxHP/16000+1/160)), скорости животных и врагов через собственные
  API игры (AddAnimal / AddEnemy / InstantiateUnit): кабан 0.2, курица 0.4, овца 0.35,
  волк 0.6, гоблин 0.5, паук 0.5, некромант 0.5, скелет 0.3 день / 0.35 ночь (hour 10/23),
  торговец 0.37 (SpawnMerchant + профессия Merchant); foodSpoilage floor(stock*0.02)
  (reflection на приватный TimeManager.FoodSpoilage); cameraOffset (0, 2.5, −3);
  menuKey Escape (Options.keys[19]).
- Остались статическими (константы кода, сверены с декомпиляцией): размеры миров
  medium/large, модификаторы застройки, поворот камеры, клавиши глубины, клавиша
  списка отрядов U.
- Итог прогона: move/act/mechanics/hud = 4/4, mechanics True, 40 проверок.

### Два дефекта, найденных зондами по дороге

1. CraftDriver: вставленный параллельной сессией probe-блок (TNS_PROBE=combat/chop)
   оставил лишний `}` — метод RunFullTest закрывался раньше времени, и всё после
   разбирались на уровне класса (81 ошибка CS). Убрано; ProbeShot стал локальной функцией.
2. `cm.GetBlock(below).properties` — обёртка Block читает ЖИВУЮ ячейку chunks; если
   взять `.properties` после SetBlock(water), вернётся вода, и «откат» не откатывал
   блок (waterMult/roadMult/bootsMod давали MISMATCH ×0.75). Исправлено: значение
   снимается до перезаписи.

### Ночь

Env `TNS_NIGHT=1` + `--screenshot`: старт Small-игры, камера в центр карты
(world.topHeight), часы 22:30, кадр `shots/night_r2.png` — тёмный свет, луна/солнце
по формуле TimeManager.Update. Ночной кадр ОРИГИНАла (Wine) пока не снят — unknown
оставлен открытым.

## 2026-12-12 02:00–02:30 MSK — ход билдера: probe-разбор трёх бага юзера

Источник бага (потерянное сообщение юзера, восстановлено из build-activity.log):
(1) после первой ночи текстуры объектов ухудшаются; (2) дровосек砍ит дерево — и оно
мгновенно превращается в пень, пропуская анимацию; (3) боёвка сломана — волк и
поселенец не могут ударить друг друга, и поселенец блокируется.

### Числа, подтверждённые probe-прогонами (TNS_PROBE=chop / chop+wolf)

- Рубка полного дерева (stage full, health 100, топор, WoodChopper): ~78–80 с до
  повала (probe-лог fulltest_chop.json.probe.log: Chopping Tree t=2.4 → CHOPPED
  t=80.5); workPercent растёт аддитивно (workingPace = 0.3·(0.02+0.0015·level)·dt·
  (fatigue+0.75), WorkChopTree.task). Не «мгновенно» — при живом workPercent.
- Мгновенный пень (баг 2) — механизм: workPercent == null (interrupt-cleanup после
  набег-волка) → старый код `(!HasValue) ? null : …` оставлял null → do-while выхода
  на первом кадре → Chop() срабатывал сразу (health=0, stage=seed, HideTree/
  ShowTree) без treeChop-анимации. Фикс (WorkChopTree.cs:110-116): null
  перезапускает накопление (`HasValue ? value+pace : pace`).
- Chop() (TreeFlora.cs:104-123): RemoveFromChopQueue, health=0, stage=seed,
  HideTree/ShowTree; при destump — повторная постановка в chopQue. ChopSwing
  (132-166): только stage==full → CrossFade("treeChop", 0.1) + Tree/Stump
  renderers. Regrowth: health += 0.01·dt при health<100 (TreeFlora.cs:52-57);
  stage из health: <50 seed, ≥50 sapling, ≥90 full (88-98).
- Хранилище: GetStorageCap = сумма storageAmount построенных структур с
  storageIndex==type или tag=="Wagon" (ResourceManager.cs:234-248); Wagon даёт
  storageAmount всем 10 типам (ControlPlayer.cs:1862-1884). WAGON.prefab:
  storageIndex 99, storageAmount 40. Стартовый выбор точки (StartSelector)
  ставит вагон; CreateNewGame напрямую (probe/self-test) — нет → wood cap 0 →
  getWork WoodChopper = null (приоритет +Inf, TreeWorkPool.getPriority) →
  дровосек без работы после боя. Probe-мир: вагон ставится вручную (+40, и
  setStorageCap(Wood,100) параллельной сессии).
- Боёвка (баг 3, фикс TaskAttack.cs): волк hp 35 → 0 за ~5–8 с (TaskAttack,
  удары с анимацией); probe: wolf hp 35→26→17.5→8.6→2→0, task Dead.
- Ночь (баг 1): TNS_NIGHT=1 --screenshot → night_r2.png (22:30) — тёмный свет,
  HUD цел, текстуры объектов без деградации; TNS_PROBE=night добавляет пару
  кадров midnight+morning. Ночного кадра оригинала (Wine) нет — unknown открыт.

  # Deep mode 2026-12-12 — нативный REA-проход (target open → strings → refs → bodies)

  ## Цель и провайдер
  - `core_target_open` (REA 6.8.0 `open_binary`):
    `/home/ma39ks/Загрузки/t/game/extracted/Timber and Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`,
    PE x86, 1 174 016 байт, SHA-256 `c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd`,
    MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9` — тот же файл, что источник истины выше.
  - Нативные провайдеры на хосте ОТСУТСТВУЮТ (все четверо отклонены: ghidra —
    `GHIDRA_INSTALL_DIR` не задан; hopper — `/opt/hopper/bin/Hopper` нет; ida —
    `REA_IDA_MCP_CONFIG` не задан; kuna — отклонён). Цель — Mono-сборка: «функции»
    это MethodDef-токены `0x0600xxxx`, строки — #US `0x7001xxxx`. Маршрут Deep mode:
    провайдер `rea-dotnet-static` (`rea inspect-managed-members <dll> --type <T>` —
    поля, методы, CIL-якоря с операндами ldc.r4/ldc.i4/ldstr/stfld/call, call edges,
    field accesses, per-type Evidence) + ilspycmd 8.2.0 по тому же DLL (свежий дамп
    2026-12-12: `~/.hermes/cache/scratch/ts-deep-1212/dump`, `members/`, `digests2/`).
    Соответствие имён задач: native_strings_find → ldstr/#US-инвентарь типа;
    native_function_pseudocode → CIL-якоря + тело ilspycmd.
  - Evidence ключевых типов: TimeManager `ev_ebc25c75a2cf133ca098d38f12e08044c1b151132d40f89ee5854e3385fff188cd43760dbede`,
    HumanEntity `ev_df962c25da78c4c63c9d320e727c96aa58f21312d955c50fe88f6ac58160631b`,
    SkeletonEntity `ev_da6caac74017fadf8345c9383d488dda56e01d382789ac7f2ddb78baa3d33956`,
    Options `ev_207b3658340c28c9b0d40e4d220597972c1fb13543089180b792d71ffa738b1e`,
    ALivingEntity `ev_9afae168abde9ca103aeb0960f40833276f31b37b209c98ed1c15322b37af079`;
    остальные 15 — в заголовках `digests2/*.txt`.

  ## Прочитанные функции (token → проверенное правило)
  ### TimeManager
  - `Start` 0x06000DE6 — day=1, timeOfDay="Morning", timeScale=0.0064f, startTime=8f,
    nextAttackHour=Random.Range(8,13), nextMigrantHour=Random.Range(6,13);
    #US "vanilla.timestamp"/"vanilla.timedata"/"Morning".
  - `Update` 0x06000DE7 — time += timeScale·deltaTime·2.5f; солнце
    localEulerAngles=(35, 90+time·15, 0); строка lightTexture = time/24·256.
  - `play()` 0x06000DE9 (forward) / `play(float)` 0x06000DEA — кламп speed<1→1;
    метка "Game Speed: Normal/Double" (порог >1.5); #US 0x70013791/0x700137AB/"Normal"/".";
    WorldManager.paused=false.
  - `isDayTime` 0x06000DEB — hour ∈ [6,18].
  - `OnTheHour` 0x06000DEC — hour=floor(time); ≥24 → time=0, day++; купец:
    hour∈{8,12,16} && Random.value<0.25; мигрант: nextMigrantHour≤0 → Range(6,13),
    еда (Resource.FromID(4)) ≥ (n+1)·30 && n/50 < value·0.9+0.1; налёт:
    nextAttackHour≤0 → Range(9,19)+floor(day/6) → SpawnInvasion; животное:
    Range(0,6)==1 && животных<20.
  - `FoodSpoilage` 0x06000DED — storage[4].removeResource(floor(num·0.02f)) — еда −2%/час.
  ### HumanEntity
  - `Awake` 0x06000773 — maxHP=120f, baseCourage=5f.
  - `getWalkSpeed` 0x06000776 — купец 0.37; carry 12 (strongback 15 / weakback 10);
    0.65/(Pow(weight/carry,4)+1); вода ×0.5; сапоги speedMod ×; дорога ×1.5;
    athletic +0.3 / sluggish +0.1 / иначе +0.2; #US trait.* 0x70009C95/0x70009CB7/
    0x70009CD5/0x70009CF3.
  - `getBaseDamage` 0x06000779 — 16. `TakeDamage` 0x06000775 — разброс 0.9..1.1 (+0.01).
  - `isSafeToEat` 0x0600077A — range=10f.
  ### Животные и налёты
  - getWalkSpeed: Boar 0x06000758=0.2, Chicken 0x06000762=0.4, Sheep 0x06000795=0.35,
    Wolf 0x060007C5=0.6, Goblin 0x0600076B=0.5, Necromancer 0x06000789=0.5,
    Spider 0x060007B4=0.5, Skeleton 0x060007A4 — ночь (hour<5 или >22) 0.35, иначе 0.3.
  - getBaseDamage: Wolf 0x060007C6 Range(15,25), Goblin 0x0600076C Range(5,15),
    Skeleton 0x060007A5 (12/24), Chicken 0x06000763 / Sheep 0x06000796 / Boar 0x06000757 = 0.
  - Skeleton `CalculateCourage` 0x0600079C — Infinity; Awake 0x0600079A — 9/80.
  ### ALivingEntity
  - `Update` 0x060006C9 / `UpdateUnit` 0x060006CA — hitpoints += hitpointsRegen·dt·
    (maxHP/16000 + 1/160), кламп [0,maxHP]; hunger += dt/7500 (>1 → OnDeath);
    hitpointsRegen по умолчанию 1 (строка 270); пустой стек → TaskWait(5f, "No Behavior Set").
  ### Мир и карта
  - WorldManager `CreateNewGame` 0x06000F44 — silverChance=2, goldChance=1, shownZLevel=48;
    `GetEdgePosition` 0x06000F4D — (worldSize.x·0.5·chunkSize.x − 0.5)·voxelSize →
    small 25.5 / medium 38.3 / large 51.1 м; `SpawnInvasion` 0x06000F4F/F50/F51.
  - ChunkManager — chunkSize=(32,32) поле 0x04000322, voxelSize=0.2f поле 0x04000324,
    worldSize=(n,48,n).
  - GUIManager `StartMenuGUI` 0x0600088C — Small (8,48,8) reveal 38.4 /
    Medium (12,48,12) 64 / Large (16,48,16) 89.6.
  ### Дизайн и экономика
  - DesignManager `SelectingBuildArea` 0x0600064C — Alt+Shift → buildRemove
    (removeTexture); Alt в одиночку (без remove) → полый контур: только периметр
    (num/num3 == 0 или ±(size−1)).
  - ResourceManager `RegisterResources` 0x06000B01 — Dirt id 1 value 0.025 mass 0.25;
    222 uid-регистрации / 218 уникальных по файлу; дубли: vanilla.ore.silver,
    vanilla.tool.handsaw.solid, vanilla.tool.handsaw.solid.1, vanilla.tool.tongs.stone.
  ### Управление и юниты
  - Options `Start` 0x060009D7 — drawDistanceMin=20, drawDistanceMax=60;
    `GetPauseKey` 0x060009DE (keys[0]); `GetMenuKey` 0x060009F2; `ModifierKey`
    0x060009DC (303–308 = Shift/Ctrl/Alt L/R); поля rotateSpeed 0x040006E8,
    drawDistance 0x040006EB, scrollSpeed 0x040006E6, zoomSpeed 0x040006E7.
  - ControlPlayer — MoveToPosition: RTScamera.localPosition=(0, 2.5, −3); U → unitList;
    UpArrow/DownArrow → Raise/LowerSelectBox; Alt+scroll → ZLevelUp/Down; поворот
    камеры Mouse X/Y·rotateSpeed, y-кламп ±90, Lerp 25; кламп позиции ±worldEdge.
  - UnitManager — `CheckForGameOver` 0x06000E59: живых APlayableEntity в
    ControlPlayer.units ≤ 0 → gameOver; `SpawnMerchant` 0x06000E45: maxHP=hitpoints=100,
    MigrantFaction, spottedTimer=600000; `Migrate` 0x06000E5A.

  ## Правки доки (не кода)
  1. mechanics.json «human max hitpoints = 100 (UnitManager.cs:762)» →
     **HumanEntity.Awake 0x06000773: maxHP=120f**; 100 — дефолт купца/спауна
     (UnitManager.SpawnMerchant 0x06000E45, строка 762).
  2. «hitpoints regen» → полная формула **hitpointsRegen·dt·(maxHP/16000+1/160)**
     (UpdateUnit 0x060006CA), hitpointsRegen=1 по умолчанию.

  ## Дифф сборки
  Все 45 значений mechanics.json + правила выше сверены грепом по
  `app/Assets/Scripts/Assembly-CSharp`: getWalkSpeed (человек + 8 животных),
  TimeManager 142/146/147/157/313/319/321/328/331/361, Options 58/59,
  ChunkManager 627/631, WorldManager 518/519/833, GUIManager 1009/1014/1020,
  DesignManager 1050+, ControlPlayer 249/341/1231/1447-1451/1624-1642,
  UnitManager 762/1253, ALivingEntity 369/371, HumanEntity 139/346/351,
  WAGON.prefab storageAmount 40, RegisterResources uid 222/218 — **нулевых
  расхождений кода**; сборка уже использует все оригинальные значения.
  Пересборка: `CraftBuild.BuildAll` (правило деплоя: обе платформы).

  ## Deep mode 2026-12-12 08:40 — повторный проход текущей сессии (open → strings → refs → bodies → сборка)

  - core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
    c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
    1 174 016 байт, PE x86 — evidence
    `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
    (content-addressed — тот же ID, что у прохода 02:55).
  - native_strings_find + refs: `rea inspect-managed-members` заново по всем 20 типам
    (животные и WorkChopTree — полным именем: `Timber_and_Stone.<T>`,
    `Timber_and_Stone.Tasks.WorkChopTree`; голое имя у них НЕ матчится — selection
    unmatched_type_names) + ChunkData → `members2/*.json`. Дифф с набором 02:55
    (`members/`): все 22 файла байт-в-байт идентичны (577 methods / 584 fields /
    829 #US literals) — инвентарь строк, CIL-якоря, call edges и field accesses
    воспроизвелись точно.
  - Сверка цитат доки по свежим токенам: 81 MethodDef-токен — 80 в инвентаре,
    0x06000516 = ChunkData..ctor подтверждён свежим inspect (7 methods / 6 fields);
    21 Field-токен — все в инвентаре (в т.ч. 0x04000322 chunkSize, 0x04000324
    voxelSize, 0x040006E6-E8/6EB Options); 27 #US-токен — 25 в инвентаре,
    0x70014355 — историческая пометка (уже помечена в доке), 0x70012993
    (« collects ») в user_strings WorkChopTree НЕ значится (строка собирается
    конкатенацией внутри task 0x06000CC6) — подтверждена прямым чтением #US-heap:
    файл-оффсет = (token & 0xFFFFF − 0x12953) + 1121095; прочитаны «Chopping Tree»,
    « collects », «Spawned », « invasion!», «Game Paused.» — все пять сошлись.
  - native_function_pseudocode: 40 проверок тел по ilspycmd-дампу 02:54 (тот же DLL,
    sha сверен) — 40/40 PASS: TimeManager Start/Update/play/isDayTime/OnTheHour/
    FoodSpoilage; HumanEntity Awake/WalkSpeed/BaseDamage/TakeDamage/isSafeToEat;
    ALivingEntity UpdateUnit (regen-формула + hunger/7500; TaskWait(5f,
    "No Behavior Set") живёт в Update 0x060006C9 — дока цитирует пару
    Update/UpdateUnit верно); 8 животных speed + Wolf/Goblin/Skeleton damage +
    Skeleton CalculateCourage/Awake; WorldManager CreateNewGame/GetEdgePosition;
    GUIManager StartMenuGUI; DesignManager SelectingBuildArea; ResourceManager
    RegisterResources; Options Start; ControlPlayer MoveToPosition/
    FullControlCamera (Lerp 25f); UnitManager SpawnMerchant/CheckForGameOver;
    ChunkData..ctor; ChunkManager chunkSize/voxelSize (строки 627/631).
  - Сборка (drift): 15 свежих грепов ключевых констант по
    `app/Assets/Scripts/Assembly-CSharp` — все на месте. Единственный файл,
    изменённый после проверки 02:58, — ChunkManager.cs (03:33, параллельная
    сессия); цитируемые строки 627/631 целы: `Vector2i(32, 32)` и `0.2f`.
    Нулевого расхождения значений — сборка уже использует все оригинальные числа.
  - Пересборка: `CraftBuild.BuildAll` (обе платформы) — результат в
    Logs/build_mine.log (`CraftBuild: build ok`, UNITY_EXIT=0).

  ## Deep mode 2026-12-12 10:28 — свежий полный проход (open → strings → refs → bodies → сборка)

  - core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
    c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
    1 174 016 байт, PE x86 (machine 332), MVID
    `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`, метаданные complete (4886 MethodDef /
    3893 Field / 675 TypeDef / 1957 #US) — evidence
    `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
    (content-addressed — тот же ID, что у проходов 02:55 и 08:40).
  - native_strings_find + refs: `rea inspect-managed-members` заново по всем 22
    типам (13 без префикса + 8 животных с префиксом `Timber_and_Stone.` +
    `Timber_and_Stone.Tasks.WorkChopTree`; ~1.2 с на тип) → `members3/`:
    22/22 файла байт-в-байт идентичны `members2/` прохода 08:40 (третья
    репликация инвентаря); из inventory собрано 830 user_strings.
  - native_function_pseudocode: свежий ilspycmd-дамп (441 .cs — diff с дампом
    02:54 ПУСТ) + свежие monodis-таблицы (methods/fields/us/typedef, RID =
    номер строки). Тела функций: 41/41 PASS (правки скрипта: window-fallback
    для field-деклараций без скобок — ChunkManager.cs 627/631 `Vector2i(32, 32)`
    / `0.2f`; проверка «No Behavior Set» перенесена в Update 0x060006C9 — дока
    цитирует пару Update/UpdateUnit верно). Адреса: 199 цитируемых токенов
    файла = 4 специальных (0x06000000/0x04000000/0x70000000/0x70014355) +
    81 MethodDef + 20 Field + 83 #US + 11 TypeDef — ВСЕ разрешились по свежим
    таблицам; TypeDef 11/11 (0x020000B5 ChunkManager … 0x02000214 WorldManager);
    43 токена в списочной форме (класс на строке не повторён) — разрешённые
    имена совпали с описаниями доки (Options.ModifierKey + Get*Key
    0x060009DC…F4, Skeleton.Awake 0x0600079A / CalculateCourage 0x0600079C,
    Boar/Chicken/Sheep getBaseDamage 0x06000757/763/796, HumanEntity
    getBaseDamage/isSafeToEat 0x06000779/77A, WorkChopTree.task 0x06000CC6,
    TimeManager.isDayTime 0x06000DEB, WorldManager.SpawnInvasion 0x06000F50/F51
    и т.д.). #US-значения: 34/34 строчных литералов сошлись; 79 цитируемых #US
    — 79/79 в heap, 76/79 в members3-inventory (3 вне выбора 22 типов:
    names.txt 0x70000C12, Rename Settler 0x7000DA34; « collects » 0x70012993 —
    конкатенация в task, известный случай); 1 escape-расхождение формата
    (0x7000A719 — JSON-инвентарь vs monodis, строка та же).
  - Сборка (drift): 48 проб по `app/Assets/Scripts/Assembly-CSharp` +
    Prefab/WAGON.prefab — 47 FOUND; единственный MISS — пробник carry
    (переменная в сборке называется `num`; значения 12/15/10 подтверждены
    HumanEntity.cs:219-227, формула 0.65/(Pow(w/num,4)+1) на :230); Necro
    getWalkSpeed 0.5f подтверждён (Timber_and_Stone/NecromancerEntity.cs:190).
    ResourceManager: craftingTime-назначений = 94 ✓; uid 219 уникальных /
    223 вхождения, 4 дубля ×2 (vanilla.ore.silver, vanilla.tool.tongs.stone,
    vanilla.tool.handsaw.solid, vanilla.tool.handsaw.solid.1); множество uid
    ИДЕНТИЧНО свежему REA-inventory (build↔REA diff пуст в обе стороны).
    Нулевого расхождения значений — правки кода не потребовались.
  - Пересборка 10:28: `CraftBuild.BuildAll` (обе платформы): «Build Finished,
    Result: Success» ×2 (PlayerBuildInfo success:true, 3123/1997 мс),
    «CraftBuild: all builds ok», UNITY_EXIT=0, Logs/build_mine.log;
    Build/ и Build.Windows/Game_Data свежие (12-12 10:28), нативный ELF
    Game.real + retry-shim и Game.exe-обёртка сохранены (как 12-10).
    Само-тест пересобранной сборки (`--self-test /tmp/selftest_deep_1212.json`,
    DISPLAY=:0): move/act/mechanics/hud — 4/4 passed (timeIncrement ratio
    1,000, Small 8x48x8, 8 поселенцев, камера 6,22 м, rendering=True),
    SELFTEST_EXIT=0 — закрывает неизменный ранее ChunkManager.cs (правка
    03:33 параллельной сессии).

## Deep mode 2026-12-12 11:50 — свежий проход текущей сессии (open → strings → refs → bodies → сборка)

- core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  1 174 016 байт, PE x86 (machine 332), MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`,
  метаданные complete (4886 MethodDef / 3893 Field / 675 TypeDef / 1957 #US) —
  evidence `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
  (content-addressed — тот же ID, что у проходов 02:55/08:40/10:28).
- native_strings_find + refs: `rea inspect-managed-members` заново ×22 типа
  (13 голое имя + 8 животных с префиксом `Timber_and_Stone.` +
  `Timber_and_Stone.Tasks.WorkChopTree`; ~1.2 с/тип) → `ts-deep-1212b/members3/`:
  22/22 файла байт-в-байт идентичны `members2/` (четвёртая репликация;
  830 user_strings). Свежие monodis-таблицы (4886 methods / 3893 fields /
  1957 #US). Спот-чек литералов по свежему heap: «Spawned » 0x70014351,
  « invasion!» 0x70014363, «Spawned random invasion!» 0x70014385,
  «Game Speed: » 0x70013791, «Double» 0x700137AB, «Game Paused.» 0x70013777,
  «Morning» 0x700136CF, «vanilla.timestamp» 0x70013689, «vanilla.timedata»
  0x700136AD, «No Behavior Set» 0x7000968D, «Chopping Tree» 0x70012953,
  « collects » 0x70012993 — 12/12 сошлись.
  Метод-уровневые refs по свежим CIL-якорям: TimeManager.Start 0x06000DE6 →
  «Morning»; pause 0x06000DE8 → «Game Paused.»; play 0x06000DEA → «Game Speed: » +
  «Double»; OnTheHour 0x06000DEC → «Morning»; WorldManager.Update 0x06000F43 →
  «Spawned » + « invasion!» + «Spawned random invasion!» (перед ldstr стоит
  call 0x06000F51 — перегрузка SpawnInvasion); ALivingEntity.Update 0x060006C9
  и interruptTaskIgnoreAlive 0x060006E7 → «No Behavior Set»; WorkChopTree..ctor
  0x06000CC2 → «Chopping Tree» (« collects » собирается конкатенацией внутри
  task 0x06000CC6 — известный случай).
- Сверка цитат по свежим таблицам: 199 токенов = 4 специальных + 81 MethodDef +
  20 Field + 83 #US on-line + 40 списочной формы (30 разрешились именем метода,
  10 — field/#US-таблицей) + 11 TypeDef — TypeDef 11/11 OK (monodis --typedef,
  675 строк); #US-значения 34/34; цитируемые #US 79/79 в heap, 76/79 в
  inventory (3 известных исключения: names.txt 0x70000C12, Rename Settler
  0x7000DA34, « collects » 0x70012993); 1 escape-расхождение формата
  (0x7000A719).
- native_function_pseudocode: свежий ilspycmd 8.2 дамп (441 .cs — diff с дампом
  02:54 ПУСТ) + 41/41 проверок тел PASS (TimeManager Start/Update/play/
  isDayTime/OnTheHour/FoodSpoilage; HumanEntity Awake/WalkSpeed/BaseDamage/
  TakeDamage/isSafeToEat; ALivingEntity Update/UpdateUnit; 8 животных speed +
  Wolf/Goblin/Skeleton damage + Skeleton Courage/Awake; WorldManager
  CreateNewGame/GetEdgePosition; GUIManager StartMenuGUI; DesignManager
  SelectingBuildArea; ResourceManager RegisterResources; Options Start;
  ControlPlayer MoveToPosition/FullControlCamera; UnitManager SpawnMerchant/
  CheckForGameOver; ChunkData..ctor; ChunkManager chunkSize/voxelSize).
- Сборка (drift): 48 проб — 47 FOUND; единственный MISS — пробник carry
  (переменная в сборке называется `num`; значения 12/15/10 и формула
  0.65/(Pow(w/num,4)+1) подтверждены HumanEntity.cs:219-230). WAGON.prefab
  storageAmount 40; ResourceManager craftingTime 94, uid 223 вхождения /
  219 уникальных — множество uid ИДЕНТИЧНО REA-inventory (diff пуст в обе
  стороны). Нулевого расхождения — сборка уже использует все 45 значений
  mechanics.json; правки кода не потребовались.
- Пересборка 11:53: `CraftBuild.BuildAll` (обе платформы): «Build Finished,
  Result: Success» ×2 (PlayerBuildInfo success:true, 4287/3587 мс),
  «CraftBuild: all builds ok», UNITY_EXIT=0, Logs/build_mine.log;
  Build/ и Build.Windows/Game_Data свежие (12-12 11:53), нативный ELF
  Game.real + retry-shim и Game.exe-обёртка сохранены (как 12-10).
## Deep mode 2026-12-12 12:30 — текущая сессия (open → strings → refs → bodies → сборка)

Посылка таска «декомпиляции ещё не было» не подтвердилась (как 10-11.12):
`.decompiled/csharp` полон (441 файл), MECHANICS.md документирован с 09.12
(12 проходов, последний — сегодня 11:50). Выполнен СВЕЖИЙ проход тела таска
тем же маршрутом (managed-цель: REA-метаданные/адреса + ilspycmd-тела).

- core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  PE x86 (machine 332), 1 174 016 байт, MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`,
  метаданные complete (4886 MethodDef / 3893 Field / 675 TypeDef / 1957 #US) —
  evidence `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
  (content-addressed — тот же ID, что у проходов 02:55/08:40/10:28/11:50).
- native_strings_find: `rea inspect-managed-members` заново ×22 типа (13 голое
  имя + 8 животных с префиксом `Timber_and_Stone.` +
  `Timber_and_Stone.Tasks.WorkChopTree`; ~1.2 с/тип) → `ts-deep-1212/members3/`:
  22/22 файла байт-в-байт идентичны `members2/` (пятая репликация инвентаря;
  830 user_strings). Свежие monodis-таблицы того же DLL: 4886 methods / 3893
  fields / 1957 #US / 675 typedef. Спот-чек 22 литералов по свежему heap —
  22/22: «Game Paused.» 0x70013777, «Spawned » 0x70014351, « invasion!»
  0x70014363, «Spawned random invasion!» 0x70014385, «Game Speed: » 0x70013791,
  «Double» 0x700137AB, «Morning» 0x700136CF, trait.strongback/weakback/athletic/
  sluggish 0x9C95/9CB7/9CD5/9CF3, «.tass.gz» 0xA7C4, «Draw Distance:» 0xC9AF,
  starvation 0x96AD, « has died!» 0x70009763, « is slain by » 0x70009779,
  saves/config.sav 0xE24C, saves/saves.sav 0x142E5, «Game saved.» 0x1449D,
  «No Behavior Set» 0x968D, «Chopping Tree» 0x12953, « collects » 0x12993.
- refs (method-level, из свежих CIL-якорей members3): TimeManager.Start
  0x06000DE6 → «Morning»; pause 0x06000DE8 → «Game Paused.»; play 0x06000DEA →
  «Game Speed: » + «Double» + «Normal»; OnTheHour 0x06000DEC → все 12 имён
  частей суток (0x700137B9…0x7001387B) + boar/chicken/sheep 0x70013887/891/A1;
  WorldManager.Update 0x06000F43 → «Spawned » + « invasion!» + «Spawned random
  invasion!»; ReadSavesSav 0x06000F3F → «saves/saves.sav»; SaveGame 0x06000F4C;
  UnitManager.SpawnMerchant 0x06000E45 → «Merchant»; WorkChopTree..ctor
  0x06000CC2 → «Chopping Tree»; ALivingEntity.Update 0x060006C9 /
  interruptTaskIgnoreAlive 0x060006E7 → «No Behavior Set», UpdateUnit 0x060006CA
  → starvation 0x96AD, TakeDamage 0x060006DC → « has died!» / « is slain by » /
  unspotted 0x9795.
- Сверка адресов файла по свежим таблицам: 206 цитируемых токенов = 4
  специальных (0x06000000/0x04000000/0x70000000/0x70014355) + 84 MethodDef +
  20 Field + 87 #US on-line + 31 списочной формы MethodDef (разрешены именем —
  все 31: Options.Get*Key 0x060009DC…F4, Skeleton.Awake/CalculateCourage
  0x0600079A/79C, Boar/Chicken/Sheep getBaseDamage 0x06000757/763/796,
  HumanEntity getBaseDamage/isSafeToEat 0x06000779/77A, WorkChopTree..ctor
  0x06000CC2, WorldManager.SpawnInvasion 0x06000F51, …) + 10 полей списочной
  формы + 11 TypeDef — monodis --typedef 11/11 OK (ChunkManager 0x020000B5 …
  WorldManager 0x02000214). #US-значения 34/34. Цитируемые #US 83/83 в heap;
  80/83 в members-inventory (3 известных исключения: names.txt 0x70000C12,
  Rename Settler 0x7000DA34, « collects » 0x70012993 — конкатенация);
  1 escape-расхождение формата (0x7000A719 — JSON-инвентарь vs monodis,
  строка та же).
- native_function_pseudocode: свежий ilspycmd 8.2.0-дамп того же DLL
  (`ts-deep-1212c/dump`, 441 .cs — 112 верхнего уровня + подкаталоги
  неймспейсов; diff с дампами 02:54 и 11:50 ПУСТ, все четыре дерева дампов
  идентичны; пятая репликация) + 41/41 проверок тел PASS (verify_bodies: TimeManager
  Start/Update/play/isDayTime/OnTheHour/FoodSpoilage; HumanEntity
  Awake/WalkSpeed/BaseDamage/TakeDamage/isSafeToEat; ALivingEntity
  Update/UpdateUnit; 8 животных speed + Wolf/Goblin/Skeleton damage +
  Skeleton Courage/Awake; WorldManager CreateNewGame/GetEdgePosition;
  GUIManager StartMenuGUI; DesignManager SelectingBuildArea; ResourceManager
  RegisterResources; Options Start; ControlPlayer MoveToPosition/
  FullControlCamera; UnitManager SpawnMerchant/CheckForGameOver;
  ChunkData..ctor; ChunkManager chunkSize/voxelSize).
- Сборка (drift): 48 проб по `app/Assets/Scripts/Assembly-CSharp` +
  WAGON.prefab — 47 FOUND; единственный MISS — пробник carry (переменная в
  сборке называется `num`; значения 12/15/10 и формула 0.65/(Pow(w/num,4)+1)
  подтверждены HumanEntity.cs:219-230). WAGON storageAmount 40; ResourceManager
  craftingTime 94, uid 223 вхождения / 219 уникальных — множество uid ИДЕНТИЧНО
  REA-inventory (diff пуст в обе стороны). Нулевого расхождения — сборка уже
  использует все 45 значений mechanics.json; правки кода не потребовались.
- Пересборка 12:30: `CraftBuild.BuildAll` (обе платформы): PlayerBuildInfo
  `success:true` ×2 (3873/3418 мс), «CraftBuild: all builds ok»,
  Logs/build_mine.log; Build/Game_Data (12:30:47) и Build.Windows/Game_Data
  (12:30:51) свежие — по 9 data-файлов переписано на платформу;
  Assembly-CSharp.dll байт-стабилен с 12:15 (исходники не менялись с той
  сборки — managed-содержимое идентично); нативный ELF Game.real + retry-shim
  сохранены. Само-тест пересобранной сборки (`--self-test
  /tmp/selftest_deep_1212c.json`, DISPLAY=:0): move/act/mechanics/hud — 4/4
  PASS, exit 0 (Small 8x48x8, 8 поселенцев, камера 6,76 м, timeScale 1→0→1,
  timeIncrement ratio 0,998, rendering=True).
- Вывод: тело таска пройдено свежим циклом open → strings → refs → bodies →
  сборка; все 206 адресов MECHANICS.md, 41 формула/правило и 45 значений
  mechanics.json сверены по свежим таблицам/телам/инвентарю; сборка
  использует все значения (нулевое расхождение — правки кода не потребовались),
  пересобрана и самопротестирована.

## Deep mode 2026-12-12 23:30 — текущая сессия (open → strings → refs → bodies → сборка)

Посылка таска «декомпиляции ещё не было» не подтвердилась четвёртый раз
подряд: MECHANICS.md документирован с 09.12 (13 проходов, последний — 12:30).
Выполнен СВЕЖИЙ проход тела таска тем же маршрутом; рабочий набор
`ts-deep-1212d/` (run_all.sh: monodis-таблицы → ilspycmd-дамп → REA
artifact+members одним драйвером).

- core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  PE x86 (machine 332), 1 174 016 байт, MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`,
  метаданные complete (4886 MethodDef / 3893 Field / 675 TypeDef / 1957 #US) —
  evidence `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
  (content-addressed — тот же ID, что у проходов 02:55/08:40/10:28/11:50/12:30).
- native_strings_find: свежие monodis-таблицы (`--method` / `--fields` /
  `--userstrings`): 4886 methods / 3893 fields / 1957 #US — все три
  байт-в-байт идентичны таблицам 12:30 (diff пуст). `rea
  inspect-managed-members` заново ×22 типа (13 голое имя + 8 животных с
  префиксом `Timber_and_Stone.` + `Timber_and_Stone.Tasks.WorkChopTree`;
  ~1.2–2.6 с/тип) → `ts-deep-1212d/members3/`: 22/22 JSON байт-в-байт
  идентичны `members2/` (шестая репликация инвентаря; 830 user_strings).
  Спот-чек 22 литералов по свежему heap — 22/22: «Game Paused.» 0x70013777,
  «Spawned » 0x70014351, « invasion!» 0x70014363, «Spawned random invasion!»
  0x70014385, «Game Speed: » 0x70013791, «Double» 0x700137AB, «Morning»
  0x700136CF, trait.strongback/weakback/athletic/sluggish 0x9C95/9CB7/9CD5/9CF3,
  «.tass.gz» 0xA7C4, «Draw Distance:» 0xC9AF, starvation 0x96AD, « has died!»
  0x70009763, « is slain by » 0x70009779, config.sav 0xE24C, saves.sav 0x142E5,
  «Game saved.» 0x1449D, «No Behavior Set» 0x968D, «Chopping Tree» 0x12953,
  « collects » 0x12993.
- refs (method-level, из свежих CIL-якорей members3): 694 ldstr-ссылки по 8
  ключевым типам; цитируемые в документе refs сохранились: TimeManager.Start
  0x06000DE6 → «Morning» 0x700136CF (+ vanilla.timestamp 0x70013689 /
  vanilla.timedata 0x700136AD); pause 0x06000DE8 → «Game Paused.»; play
  0x06000DEA → «Game Speed: » + «Double»; OnTheHour 0x06000DEC; WorldManager
  Update 0x06000F43 → «Spawned » + « invasion!» + «Spawned random invasion!»;
  ReadSavesSav 0x06000F3F → «saves/saves.sav» 0x700142E5; SaveGame 0x06000F4C;
  GetSaveDataFiles 0x06000F40 → «saves/» + «*.tass.gz» 0x70014305;
  UnitManager.SpawnMerchant 0x06000E45 → «Merchant» 0x7000E560; WorkChopTree
  ..ctor 0x06000CC2 → «Chopping Tree» 0x70012953; ALivingEntity Update
  0x060006C9 / interruptTaskIgnoreAlive 0x060006E7 → «No Behavior Set»
  0x7000968D, UpdateUnit 0x060006CA → starvation 0x700096AD, TakeDamage
  0x060006DC → « has died!» / « is slain by » / unspotted 0x70009795.
- Сверка адресов по свежим таблицам (verify_tokens): methods=4886 fields=3893
  us=1957; расхождения — два известных класса шума (namespace-префиксы
  BoarEntity vs Timber_and_Stone.BoarEntity …; списочная форма цитат
  class-not-on-line, разрешаются именем метода). monodis --typedef 11/11 OK
  (ChunkManager 0x020000B5 … WorldManager 0x02000214, 675 строк); #US-значения
  34/34. Цитируемые #US 83/83 в heap; 80/83 в members-inventory (3 известных
  исключения: names.txt 0x70000C12, Rename Settler 0x7000DA34, « collects »
  0x70012993 — конкатенация); 1 escape-расхождение формата (0x7000A719 —
  JSON-инвентарь vs monodis, строка та же).
- native_function_pseudocode: свежий ilspycmd 8.2.0-дамп того же DLL
  (`ts-deep-1212d/dump`, 441 .cs — diff с дампом 12:30 ПУСТ, шестая
  репликация дерева дампов) + verify_bodies 41/41 PASS (TimeManager
  Start/Update/play/isDayTime/OnTheHour/FoodSpoilage; HumanEntity
  Awake/WalkSpeed/BaseDamage/TakeDamage/isSafeToEat; ALivingEntity
  Update/UpdateUnit; 8 животных speed + Wolf/Goblin/Skeleton damage +
  Skeleton Courage/Awake; WorldManager CreateNewGame/GetEdgePosition;
  GUIManager StartMenuGUI; DesignManager SelectingBuildArea; ResourceManager
  RegisterResources; Options Start; ControlPlayer MoveToPosition/
  FullControlCamera; UnitManager SpawnMerchant/CheckForGameOver; ChunkData
  ..ctor; ChunkManager chunkSize/voxelSize).
- Сборка (drift): 48 проб по `app/Assets/Scripts/Assembly-CSharp` +
  WAGON.prefab — 47 FOUND; единственный MISS — известный пробник carry
  (переменная в сборке называется `num`; значения 12/15/10 и формула
  0.65/(Pow(w/num,4)+1) подтверждены HumanEntity.cs:219-230). ResourceManager
  craftingTime 94, uid 223 вхождения / 219 уникальных — множество uid
  ИДЕНТИЧНО REA-inventory (final_crosscheck: diff пуст в обе стороны).
  Нулевого расхождения — сборка уже использует все 45 значений mechanics.json;
  правки кода не потребовались.
- Пересборка 23:34: `CraftBuild.BuildAll` (обе платформы): PlayerBuildInfo
  `success:true` ×2 (4412/4214 мс, PID 1397100), «CraftBuild: all builds ok»,
  Logs/build_mine.log; Build/ и Build.Windows/ свежие (23:34–23:35), managed
  Assembly-CSharp.dll пересобраны на обе платформы; нативный ELF Game.real +
  retry-shim сохранены. Само-тест пересобранной сборки (`--self-test
  /tmp/selftest_deep_1212d.json`, DISPLAY=:0): move/act/mechanics/hud — 4/4
  PASS, exit 0 (Small 8x48x8, 8 поселенцев, камера 6,87 м, timeScale 1→0→1,
  timeIncrement ratio 0,999, rendering=True, spread 0,1).
- Вывод: тело таска пройдено свежим циклом open → strings → refs → bodies →
  сборка; таблицы/дамп/инвентарь — шестая байт-идентичная репликация; все
  206 адресов, 41 формула/правило и 45 значений mechanics.json сверены;
  сборка использует все значения (нулевое расхождение), пересобрана
  и самопротестирована 4/4.

## Deep mode 2026-12-13 01:30 — текущая сессия (open → strings → refs → bodies → сборка)

Посылка таска «декомпиляции ещё не было» не подтвердилась пятый раз подряд:
MECHANICS.md документирован с 09.12 (14 проходов, последний — 12-12 23:30).
Выполнен СВЕЖИЙ проход тела таска тем же маршрутом (managed-цель: REA-метаданные/
адреса + ilspycmd-тела); рабочий набор `ts-deep-1213/` (run_all.sh: monodis-
таблицы → ilspycmd-дамп → REA artifact+members одним драйвером).

- core_target_open: свежий `rea inspect-managed-artifact` (REA 6.8.0): SHA-256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  PE x86 (machine 332), 1 174 016 байт, MVID `9d8884c3-f3e9-443b-a4e9-72363d50f6b9`,
  метаданные complete (4886 MethodDef / 3893 Field / 675 TypeDef / 1957 #US) —
  evidence `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
  (content-addressed — тот же ID, что у проходов 02:55/08:40/10:28/11:50/12:30/23:30).
- native_strings_find: свежие monodis-таблицы (`--method` / `--fields` /
  `--userstrings` / `--typedef`): 4886 methods / 3893 fields / 1957 #US /
  675 typedef — все байт-в-байт идентичны таблицам 12-12 23:30 (седьмая
  репликация; ловушка прогона: флаг monodis — `--fields` во МНОЖЕСТВЕННОМ,
  с `--field` stdout пуст). `rea inspect-managed-members` заново ×22 типа
  (13 голое имя + 8 животных с префиксом `Timber_and_Stone.` +
  `Timber_and_Stone.Tasks.WorkChopTree`) → `ts-deep-1213/members3/`:
  22/22 JSON байт-в-байт идентичны набору 12-12 (830 user_strings).
  Спот-чек 22 литералов по свежему heap — 22/22: «Game Paused.» 0x70013777,
  «Spawned » 0x70014351, « invasion!» 0x70014363, «Spawned random invasion!»
  0x70014385, «Game Speed: » 0x70013791, «Double» 0x700137AB, «Morning»
  0x700136CF, trait.strongback/weakback/athletic/sluggish 0x9C95/9CB7/9CD5/9CF3,
  «.tass.gz» 0xA7C4, «Draw Distance:» 0xC9AF, starvation 0x96AD, « has died!»
  0x70009763, « is slain by » 0x70009779, config.sav 0xE24C, saves.sav 0x142E5,
  «Game saved.» 0x1449D, «No Behavior Set» 0x968D, «Chopping Tree» 0x12953,
  « collects » 0x12993. (Починен регистр ключей spot-скрипта: SPOT-ключи
  верхним регистром, ключи таблицы нижним — попадали только офсеты без букв;
  нормализованы обе стороны — известный pitfall, сама таблица целая.)
- refs (method-level, из свежих CIL-якорей members3): 694 ldstr-ссылки по 8
  ключевым типам; цитируемые в документе refs сохранились: TimeManager.Start
  0x06000DE6 → «Morning» 0x700136CF; pause 0x06000DE8 → «Game Paused.»; play
  0x06000DEA → «Game Speed: » + «Double»; OnTheHour 0x06000DEC; WorldManager
  Update 0x06000F43 → «Spawned » + « invasion!» + «Spawned random invasion!»;
  ReadSavesSav 0x06000F3F → «saves/saves.sav» 0x700142E5; GetSaveDataFiles
  0x06000F40 → «saves/» + «*.tass.gz» 0x70014305; UnitManager.SpawnMerchant
  0x06000E45 → «Merchant»; WorkChopTree..ctor 0x06000CC2 → «Chopping Tree»;
  ALivingEntity.Update 0x060006C9 / interruptTaskIgnoreAlive 0x060006E7 →
  «No Behavior Set» 0x7000968D, UpdateUnit 0x060006CA → starvation 0x700096AD,
  TakeDamage 0x060006DC → « has died!» / « is slain by ».
- Сверка адресов по свежим таблицам (verify_tokens): methods=4886 fields=3893
  us=1957; 211 цитируемых токенов (4 специальных) — MethodDef ok=87,
  Field ok=20, #US ok=89; unresolved/bad=52 = 11 TypeDef 0x02… (monodis
  --typedef 11/11 OK, 675 строк: ChunkManager 0x020000B5 … WorldManager
  0x02000214) + 41 списочной формы class-not-on-line (31 разрешены именем
  метода, 10 полей — field-таблицей); остальное — namespace-префиксный шум
  (BoarEntity vs Timber_and_Stone.BoarEntity …). #US-значения 34/34;
  цитируемые #US 85/85 в heap; 82/85 в members-inventory (3 известных
  исключения: names.txt 0x70000C12, Rename Settler 0x7000DA34, « collects »
  0x70012993 — конкатенация); 1 escape-расхождение формата (0x7000A719 —
  JSON-инвентарь vs monodis, строка та же).
- native_function_pseudocode: свежий ilspycmd 8.2.0-дамп того же DLL
  (`ts-deep-1213/dump`, 441 .cs — diff с дампом 12-12 ПУСТ, седьмая
  репликация дерева дампов) + verify_bodies 41/41 PASS (TimeManager
  Start/Update/play/isDayTime/OnTheHour/FoodSpoilage; HumanEntity
  Awake/WalkSpeed/BaseDamage/TakeDamage/isSafeToEat; ALivingEntity
  Update/UpdateUnit; 8 животных speed + Wolf/Goblin/Skeleton damage +
  Skeleton Courage/Awake; WorldManager CreateNewGame/GetEdgePosition;
  GUIManager StartMenuGUI; DesignManager SelectingBuildArea; ResourceManager
  RegisterResources; Options Start; ControlPlayer MoveToPosition/
  FullControlCamera; UnitManager SpawnMerchant/CheckForGameOver; ChunkData
  ..ctor; ChunkManager chunkSize/voxelSize).
- Сборка (drift): 48 проб по `app/Assets/Scripts/Assembly-CSharp` +
  WAGON.prefab — 47 FOUND; единственный MISS — известный пробник carry
  (переменная в сборке называется `num`; значения 12/15/10 и формула
  0.65/(Pow(w/num,4)+1) подтверждены HumanEntity.cs:219-230). WAGON
  storageAmount 40; ResourceManager craftingTime 94, uid 223 вхождения /
  219 уникальных — множество uid ИДЕНТИЧНО REA-inventory (final_crosscheck:
  diff пуст в обе стороны). Нулевого расхождения — сборка уже использует
  все 45 значений mechanics.json; правки кода не потребовались.
- Пересборка 01:32: `CraftBuild.BuildAll` (обе платформы): PlayerBuildInfo
  `success:true` ×2 (1135/3693 мс), «CraftBuild: all builds ok»,
  Logs/build_mine.log, UNITY_EXIT=0 (230 с); Build/ и Build.Windows/ свежие:
  Windows data-файлы 01:32:17, Linux — инкрементальный таргет (data-файлы
  01:05:40, содержимое не менялось — сборка параллельной сессии 01:05);
  managed Assembly-CSharp.dll байт-стабилен с 12-12 22:04 (исходники не
  менялись — нулевой drift по build_grep); нативный ELF Game.real + retry-shim
  сохранены (Build/Game и Build/Game.x86_64 = shim-скрипты).
  Само-тест пересобранной сборки (`--self-test /tmp/selftest_deep_1213.json`,
  DISPLAY=:0): move/act/mechanics/hud — 4/4 PASS, exit 0 (Small 8x48x8,
  8 поселенцев, камера 6,78 м, timeScale 1→0→1, timeIncrement ratio 0,999;
  40 mechanics-проверок OK: скорости 8 животных + купец 0,37, traits
  athletic/sluggish/base, water 0,5 / road 1,5 / boots, foodSpoilage
  131→2, hpRegen, cameraOffset (0, 2,5, −3), recipes 94/93, silver/gold
  2/1, carry 12/10/15, gameOverRule, pauseKey P, menuKey Escape; 6 static-only
  сверены с декомпиляцией; rendering=True, spread 0,1).
- Вывод: тело таска пройдено свежим циклом open → strings → refs → bodies →
  сборка; таблицы/дамп/инвентарь — седьмая байт-идентичная репликация; все
  211 цитируемых адресов, 41 формула/правило и 45 значений mechanics.json
  сверены; сборка использует все значения (нулевое расхождение), пересобрана
  и самопротестирована.

## Turn 13.12 (утро): исходный код + четыре пункта юзера
- Пункт 1 (исходный код для модификации, не модами): закрыт ранее этим же
  днём — README «Как модифицировать» + точка входа PluginManager.cs; всё
  игровое — C# в app/Assets/Scripts/Assembly-CSharp/ (перевод декомпиляции,
  адреса/цитаты в MECHANICS.md), оригинальные файлы игры — в Assets/ (CREDITS.md).
- Версия (указание юзера): GUIManager.cs:457 было жёсткое «Beta Version 1.71»
  (строка оригинала) → «Version " + Application.version; bundleVersion = 1.1.2
  в ProjectSettings — единственный источник, низ экрана теперь показывает нашу.
- Волки (указание юзера, «числа урона замедлить вдвое… чтобы двигались
  медленнее»): WolfEntity.cs:256 getWalkSpeed 0.6 → 0.3 (ориг 0.6,
  декомпилированный WolfEntity.cs:258). damage-числа не тронуты — боёвка
  «всё работает».
- Сон/выздоровление (не проверена юзером): TaskSleep.cs — две задачи:
  taskALE (животные): fatigueRate=-11, hitpointsRegen 2, ждёт fatigue>=level;
  taskAPE (поселенцы): кровать = BuildStructure tag «Bed», isBuilt,
  !beingBuilt, !isOccupied, !beingUsed (FindBeds ANY/OWNED); reserve →
  walk → анимация sleepbedL/R → лечение hp += -fatigueRate*1.5*0.006/s
  (TaskSleep.cs:207) + пассивный regen 2*(maxHP/16000+1/160)/s; триггер
  UnitAIHelper.GetSleepTask: hp/maxHP <= sleepWhenInjured (дефолт 0.8) +
  есть кровать + isSafeToSleep + preferences["sleep.autonomous"].
  Новый шаг само-теста «sleep»: поселенцу 35% HP + straw bed → ждём regen>=2
  (до 15 с) → меряем hp за 6 с; PASS если hp вырос. (5 шагов: move/act/
  mechanics/sleep/hud.)
- Белые контуры в старом сейве (картинка picture-3.png + сейв
  «New Settlement.tass.gz» 247 KB, 12 секций; юниты: 20 chicken, 14 boar,
  8 sheep, 2 skeleton, 4 wolf; 372 Shrub + 404 Tree): сейв хранит только
  voxel-типы (ChunkDataSave), mesh пересобираются при загрузке → дефект не
  в сейве, а в runtime-рендере после LoadGame. Гипотеза (не доказана):
  текстура-группа/атлас инициализируется после LoadGame (тот же класс
  дефекта, что чинился 09.12 — TextureGroupWeeds lazy-load), либо
  GetTexture-miss → uv=(0,0) → белый угол атласа (205,205,205). В кадре
  юзера также «[Dev] Texture not found: unknown_alpeng». Инструмент:
  probe TNS_LOAD=<file.tass.gz> в CraftDriver — грузит сейв юзера поверх
  fresh Small world и логивает пер-ютную инвентаризацию (тип, позиция,
  renderer, mesh, material, _MainTex) + кадр --screenshot; виновник
  называется одним прогоном. РЕЗУЛЬТАТ — ниже после прогона.

### 13.12 probe-результаты TNS_LOAD (сейв юзера, Big-Endian разбор .tass.gz)
- Формат секций terrainobjectdata: [ushort BE len][BE-имя][BE ver][body];
  TreeFlora/Shrub body = 6f+4+1 = 29 байт. Флаги inChopQue/onFire/destump:
  404 дерева и 372 куста — У ВСЕХ flag=0 → очередь деbusch/чопы в сейве
  пуста, гипотеза «белые = queued-материалы из сейва» ОТВЕРГНУТА разбором.
- Кадр repro (ночь, LoadCamera): «Version 1.12» (= Application.version,
  bundleVersion 1.1.2) внизу слева — версия работает; ОГРОМНЫЙ ЧЁРНЫЙ
  прямоугольник-дыра в террейне; юниты видны; animals не в кадре.
- Инвентаризация рендеров после LoadGame (16-й кадр):
  inSceneUnits=40, cpUnits=16 → 24 ALivingEntity в сцене ВНЕ списка
  factions (животные инстанцированы — wolf_Atlas x2 — но не отслеживаются);
  TAS/TerrianShader: x11369 с mesh + x2585 с NULL MESH (дыры террейна);
  objecttextures|objecttextures_0 x941 с mesh; textures|textures x94;
  nomat|notex|nullmesh x320 (невидимые, mesh null); SightRange x16.
- Кадр loadfix.png (sibling-сессия, тот же сейв, побережье): по террейну
  расседаны БЛЕДНЫЕ cross-quad крестики — класс «uv0=(0,0) → угол атласа
  (205,205,205)» из 09.12 (TextureGroupWeeds), но на пути LOAD; днём
  (фото юзера) те же крестики = белые контуры у телеги и за кустами.
- Флаги/очередь отпадают, mesh-null-дыры и крестики остаются. Проверка
  виновника крестиков: DumpDiag «cutout face uv census» (uvZero/uvOutside)
  на ЗАГРУЖЕННОМ мире — TNS_LOAD теперь и в --self-test (RunSelfTest),
  один прогон даёт кадр + diag.

### РЕЗУЛЬТАТ TNS_LOAD-прогона и фикс контуров (13.12, поздний вечер)
Сейв `saves/New Settlement.tass.gz` (декод секций: id 2 «Stone» = 3748 блоков,
3460 из них в верхних 5 слоях, ~40 чанков) загружен в текущую сборку через
`TNS_LOAD=New Settlement.tass.gz --screenshot` (shots/loadfix.png, 16 settlers).
- База (сборка ДО фикса, тот же сейв): magenta-семейство пикселей кадра
  **14.19 %** (scratch/contours/r8seq/s000.png, метрика r>g*1.35, b>g*1.05,
  30<r<160, g<70 — ночной магента Cell (0,0) атласа).
- После фикса: **0.02 %** (shots/loadfix.png). Строки «[Dev] Texture not
  found» в логе прогона: **0** (и у юзера была в том же семействе).
- Корень: `BlockStone2.cs:13` просил `GetTexture("Vanilla/stone1_d.png")` —
  такого файла нет ни в одном тайлсете (ни в Build/tiles, ни в extracted
  оригинала): miss → corner rect (0,0) → каждая грань id-2 семплила угловой
  셀 (до atlas-clear = серый 205, после = magenta debug-текселы
  TextureManager.cs:105-117). Грани id-2 идут в submesh 0, а corner-drop
  ночного фикса (BlockRenderCords.GenerateMesh) охраняет только submesh 2 →
  заплатки выживали фикс. Правка: существующий тайл `vanilla/stone/stoneA0_d.png`.
- Пересоздание сейва не обязательно (дефект mesh-time, не save-time);
  позиционность юзера объясняется тем, что outcrops id-2 лежат не везде.
  Белые «простыни» на модельках (фургон/волк) в том же кадре не подтвердились:
  в loadfix-кадровке фургона нет, пер-ютная инвентаризация TNS_LOAD чистая
  (mat=SightRange, mesh ok) — остаётся открытым лимитом (нужен кадр юзера
  с той же позиции в новом сейве).
- Версия в логе: «Version 1.1.2» (GUIManager.cs:457 = "Version " +
  Application.version; bundleVersion 1.1.2 проставляется CraftBuild из app/VERSION).
- Сон: шаг само-теста «sleep» живой — GetSleepTask + TaskSleep: hp
  35.0 → 35.75 за 6 s, task=TaskSleep, regen engaged (TaskSleep.cs:176/203/207).

## Deep mode 2026-12-13 09:00 — ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ (свежий проход: core_target_open → native_strings_find → refs → native_function_pseudocode → сборка)

Посылка таска «декомпиляции ещё не было» не подтвердилась (как 10-13.12):
`.decompiled/csharp` полон (441 файл), MECHANICS.md документирован с 09.12
(последний проход — сегодня 01:30). Новая грань таска — три семейства имён/
настроек/сообщений, которых раньше не было отдельной таблицей адресов
(документированы были числа/формулы). Выполнен СВЕЖИЙ проход: REA-открытие →
строковый индекс 30 типов → refs строк→функций по CIL-якорям (что именно
делает каждый ldstr: stfld в какое поле / какой sink) → тела 13 функций
из свежего ilspy-дампа → сверка со сборкой → пересборка.

- core_target_open (два канала): (а) MCP rea-сервер (rea-agents 6.8.0, работает
  с 07.12): `binary_session` — цель открыта = Assembly-CSharp.dll,
  sha256 c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd,
  PE x86; (б) свежий CLI `rea inspect-managed-artifact` — тот же SHA/MVID
  9d8884c3…, метаданные complete (4886 MethodDef / 3893 Field / 675 TypeDef /
  1957 #US), evidence `ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1`
  (content-addressed — тот же ID, что у всех предыдущих проходов).
  Проба `procedure_pseudo_code` (0x06000DEC) → provider_unavailable
  (ghidra/hopper/ida/kuna не установлены) — подтверждение маршрута из skill:
  managed-цель = CIL-якоря rea + тела ilspycmd; все вызовы REA — синхронные.
- native_strings_find: `rea inspect-managed-members` ×30 типов (10 голое имя:
  TimeManager, Options, GUIManager, WorldManager, UnitManager, ResourceManager,
  ControlPlayer, DesignManager, HumanEntity, ALivingEntity + Utility.UnitAIHelper
  + 8 животных Timber_and_Stone.* + AchievementManager/DesignationManager/
  UnitGroup + 6 Invasion (5 генераторов + IInvasion) + 2 Tasks (WorkChopTree,
  TaskSleep)) → `ts-deep-1213e/members/`: **1512 ldstr-ссылок, 919 различных
  строк** (296 name-like / 240 message-like / 286 uid-like). Репликация:
  10 типов, общих с набором 12-13, — байт-в-байт идентичны. Свежие monodis-
  таблицы (4886/3893/1957/675; формат — нумерация СТРОК: token = base + row).
- refs (строка → функция → что делает ldstr, анализ следующей инструкции):
  `unitName` = поле **0x0400041A** (string; ставится в Start() каждого типа,
  читается сообщениями смерти и «spotted by»); `timeOfDay` = **0x04000927**;
  sink сообщений = **GUIManager.AddTextLine(string, Transform, bool)
  0x060008B0** (+ оверлоады 0x060008AF «string» и 0x060008AE «msg, Exception»);
  preferences-индексер get_Item **0x06000746** / set_Item **0x06000747**;
  setBubble **0x060006F0**; IInvasion.getName() **0x06000945** — реализации в
  ВЛОЖЕННЫХ классах *InvasionGenerator/*Invasion (сам генератор ldstr не несёт);
  пулы имён = public-поля **0x0400097B randomNames / 0x0400097C
  randomNamesFemale / 0x0400097D randomSurNames / 0x0400097E randomPledgeNames**
  — в коде не присваиваются НИГДЕ, значения сериализованы в сцене
  Assets/Scenes/0.7.unity (строки 9274-9535: 100 мужских Geoffrey/Edgar/Ivo…,
  100 женских Adela/Ysabel/Agnys…, 58 фамилий Bell/Mason/Mallowburne…,
  ~110 pledge-имён включая «Voobr McMutton», «Hiro Protagonist»).
- native_function_pseudocode: свежий ilspycmd 8.2.0-дамп (441 .cs, diff с
  .decompiled/csharp ПУСТ — восьмая байт-идентичная репликация) + прочитаны
  тела: UnitManager.RandomName / AddHumanUnit / RandomUnitTraits / SpawnMerchant;
  TimeManager pause / play(float) / OnTheHour; ALivingEntity TakeDamage /
  EnemyCheck; WorldManager Update / SaveGame; HumanEntity Start; Options Start;
  GUIManager AddTextLine ×3; GoblinInvasionGenerator (+ CreateUnits).

### Имена (NAMES)
- unitName (поле 0x0400041A, ldstr → stfld): **Boar** BoarEntity.Start
  0x06000752 (0x70009A09), **Chicken** 0x0600075D (0x70009A13), **Sheep**
  0x06000790 (0x70009DE1), **Wolf** 0x060007BE (0x70009DFB), **Goblin**
  0x06000768 (0x70009A23), **Necromancer** 0x06000784 (0x70009DC9),
  **Skeleton** 0x0600079B (0x70009D57), **Spider** 0x060007B1 (0x70009DED);
  **Merchant** — UnitManager.SpawnMerchant 0x06000E45 (0x7000E560 → stfld;
  там же fatigue 1, hunger 0, maxHP/hitpoints 100, MigrantFaction,
  spottedTimer 600000, profession Merchant, preferences[migrant.leaving]=false,
  TaskMerchant; startPos=zero → только через edge-дорогу, случайная сторона
  0-3, нет дороги на стороне → null).
- timeOfDay (поле 0x04000927): TimeManager.Start 0x06000DE6 → «Morning»
  0x700136CF; OnTheHour 0x06000DEC — пары часов: 0-1 **Midnight** 0x700137B9,
  2-3 **Late Night** 0x700137CB, 4-5 **Dawn** 0x700137E1, 6-7 **Early Morning**
  0x700137EB, 8-9 **Morning**, 10-11 **Late Morning** 0x70013807, 12-13
  **Midday** 0x70013821, 14-15 **Afternoon** 0x7001382F, 16-17 **Late Afternoon**
  0x70013843, 18-19 **Dusk** 0x70013861, 20-21 **Evening** 0x7001386B,
  22-23 **Night** 0x7001387B.
- Имена поселенцев: UnitManager.RandomName(bool female) 0x06000E47 — правила:
  female → randomNamesFemale; иначе с вероятностью 1/10 → randomPledgeNames
  (БЕЗ фамилии, return сразу); иначе randomNames; с вероятностью 1/3
  присоединяется « " + randomSurNames[rand]; повтор, пока CheckDuplicateName.
- Профессии: AddHumanUnit 0x06000E53 — 15 нижних регистров miner 0x70013B27,
  builder 0x70013B33, wood chopper 0x70013B43, farmer 0x70013B5D, forager
  0x70013B6B, carpenter 0x70013B7B, blacksmith 0x70013B8F, stone mason
  0x70013BA5, archer 0x70013BBD, infantry 0x70013BCB, engineer 0x70013BDD,
  fisherman 0x70013BEF, trader 0x70013C03, tailor 0x70013C11, herder 0x70013C1F
  (каждая → list.Add индекс 0..14); brandNew уровень профессии =
  rand(0,3)*rand(0,2) + rand(0.2,0.8) + 1; migrant → MigrantFaction +
  spottedTimer 600000 + TaskMigrate; switch(unitType) → SetProfession.
  Migrate 0x06000E5A — 11 имён; AddMigrantResources 0x06000E5B — 11 с заглавной;
  TaskSleep.checkProfessionAssignment 0x06000C58 — 16 (добавляются Fisherman,
  Adventurer).
- Трейты: RandomUnitTraits 0x06000E5C — 15 uid; 5 ПАР (каждая независимо
  rand(0,6)==1 = 1/6, затем rand(0,2)==1 → A иначе B): hardworker 0x7000C03B /
  lazy 0x7000C075, badvision 0x70009AFD / goodvision 0x70009ADB, courageous
  0x70009969 / cowardly 0x7000998B, strongback 0x70009C95 / weakback 0x70009CB7,
  athletic 0x70009CD5 / sluggish 0x70009CF3; + 5 ОДИНОЧНЫХ (1/6, без пары):
  charismatic 0x7000C0C3, disloyal 0x7000C115, overeater 0x7000C145,
  clumsy 0x7000C179, quicklearner 0x7000C1A1.
- Spawn-имена: AddAnimal 0x06000E55 — boar 0x70013887 / chicken 0x70013891 /
  sheep 0x700138A1 / random 0x70013C2D (switch по string ==, call 0x0A0000DC);
  AddEnemy 0x06000E56 — goblin 0x7000DFEB, Goblin 0x70009A23, mountedGoblin
  0x70013C3B, skeleton 0x7000E011, necromancer 0x7000DFF9, wolf 0x7000E031,
  spider 0x7000E023, spiderLord 0x70013C57; имена налёта — вложенные классы
  генераторов: getName() → «goblin» / «skeleton» / «necromancer» / «spider» /
  «wolf» (нижний регистр — поэтому сообщение «Spawned goblin invasion!»);
  почасовой спавн OnTheHour: rand(0,6)==1 и живых животных < 20 → boar/chicken/
  sheep с вероятностью WorldManager.animalBoar/animalChicken/animalSheep;
  NewWorldStuff 0x06000F48 (boar/chicken/sheep), CreateNewWorldUnits 0x06000F49
  (13 профессий).
- GoblinInvasionGenerator.CreateUnits: points>4000 → hoursAdvanced +=
  (points-4000)/500, points -= num*500, TimeManager.nextAttackHour -= num;
  цикл while points>100: случайная spawn-позиция, GoblinEntity + Infantry(level
  100), бюджет на юнита = points/num2 - 100.

### Настройки (SETTINGS)
- Options — 24 поля 0x040006E1..0x040006F8: keys, modifiers, actions,
  keyMapping, showGrid, scrollSpeed, zoomSpeed, rotateSpeed, musicVolume,
  soundfxVolume, drawDistance, textures, terrain_textures, cameraMain,
  cameraFP, cameraFC, toggleOptions, resolution, fullScreen,
  shader_VertexLighting, shader_PixelLighting, gridTexture,
  drawDistanceMin **0x040006F7**, drawDistanceMax **0x040006F8**.
- Options.Start: drawDistanceMin 20, drawDistanceMax 60, keys[19] = Escape
  (меню). GetPauseKey 0x060009DE = keys[0] (P — дефолт из shipped config.sav
  и сцены 0.7.unity). Конфиг: SaveConfig 0x060009F6 / LoadConfig 0x060009F7 →
  «saves/config.sav» 0x7000E24C.
- Секции сейва времени: «vanilla.timestamp» 0x70013689 / «vanilla.timedata»
  0x700136AD → поля 0x04000934 timestampSection / 0x04000935 timeDataSection
  (TimeManager.Start 0x06000DE6).
- Preferences (посюйтный словарь, индексер 0x06000746/47): sleep.autonomous +
  .winded/.fatigued/.exhausted + .rested/.wellrested/.energetic, sleep.schedule,
  trait.*, migrant.leaving. HumanEntity.Start 0x06000774: !autonomous &&
  !schedule → autonomous=true; autonomous && !winded && !fatigued &&
  !exhausted → fatigued=true; autonomous && !rested && !wellrested &&
  !energetic → wellrested=true. sightRangeDay 6 (goodvision 8 / badvision 4),
  sightRangeNight = day * 2/3; inventoryMaxWeight 12 (если ∞).
- UI настроек: DrawOptions 0x060008B8 («Draw Distance:», «Resolution:»,
  «Shadows:», «Music Volume», «SFX Volume» + тумблеры: фоновый ход, пауза при
  заметке врага, пауза при смерти поселенца, урон в бою, лампы днём, fps,
  глубина), DrawControls 0x060008B7 (выбор клавиши-модификатора: Left/Right
  Alt/Ctrl/Shift), ParseToolTip 0x0600088F (подсказки Mass:/Stockpiled:/
  upgrade/buildstructure/constructionmaterial/tutorial/unitname/skill/resource/
  lighting).

### Сообщения (MESSAGES)
- Sink: AddTextLine(string, Transform, bool notification) 0x060008B0:
  notification=false → чат-лог (дедуп с ПОСЛЕДНЕЙ строкой, максимум 50,
  scroll = (строк-10)*lineHeight); true → уведомления (дедуп по ВСЕМУ списку).
  Оверлоад 0x060008AF → AddTextLine(line, null, false).
- Время: «Game Paused.» 0x70013777 — pause 0x06000DE8 (lastSpeed=Time.timeScale,
  timeScale=0, notification false); «Game Speed: Normal|Double.» — play(float)
  0x06000DEA: clamp speed ≥ 1; если timeScale ≠ speed → сообщение; speed > 1.5
  → «Double» 0x700137AB, иначе «Normal» 0x7000CD58 + «.» 0x70006D2B.
- Смерти: TakeDamage 0x060006DC — игровая фракция: unitName + « has died!»
  0x70009763 (notification true); если (фaction игрока || isSpotted) &&
  damager — ALivingEntity: убийца замечен → « is slain by » 0x70009779 +
  killer.unitName, иначе « is slain by an unspotted killer» 0x70009795.
  Голод: UpdateUnit 0x060006CA « has died due to starvation. Your settlement
  has crumbled to dust…» 0x700096AD. Скелеты: UpdateUnit 0x0600079D
  « has collapsed.» 0x70009D69 / « has died.» 0x70009D89.
- Заметка врага: EnemyCheck 0x060006CF — фракция игрока, APlayableEntity,
  враг в LOS и spottedTimer ≤ 0 → «A » + unitName + « has been spotted by » +
  unitName + «.» (0x70009729 / 0x7000972F / 0x70006D2B, Join) → AddTextLine
  (notification true) + UnitManager.EnemySpotted. Формула morale =
  tanh((courage − threat + (morale ≥ 0 ? 2 : −8)) / 20); тик LOS 1 с ±
  rand(0.9,1.1); союзник даёт +max(courage/2, 0), враг +max(threat, 0);
  morale > 0 и дистанция < sightRange*0.5 → TaskAttackTarget, иначе TaskFlee.
- Налёт: WorldManager.Update 0x06000F43 — debug-клавиши (словарь
  invasions: KeyCode → генератор, CreateInvasion(200)): «Spawned » +
  getName() + « invasion!» 0x70014351/0x70014363; Keypad8: «Spawned random
  invasion!» 0x70014385 + «Invasion type: » 0x700143B7 + «Invasion count: »
  0x700143D7 + «Invasion Location (first unit)» 0x700143F9 + per-unit
  «Unit N» 0x70014379; Keypad9 — убить всех врагов; Keypad6/7 — купец/мигрант;
  T — время 10/16. ПОЧАСОВОЙ путь (OnTheHour: nextAttackHour = rand(9,19) +
  day/6, при ≤ 0 → SpawnInvasion()) сообщения НЕ печатает — текст налёта живёт
  только на debug-пути.
- Сейв: SaveGame 0x06000F4C — «saves/» + « .tass.gz» 0x7000A7C4; «Game saved.»
  0x7001449D (notification false); «Game failed to save: » 0x70014455;
  автосейв каждые 6 ч (часы 0/6/12/18) если Time.timeSinceLevelLoad > 180 с;
  LoadGame: «File Not Found» при отсутствии файла.
- Работа/задачи: «Chopping Tree» 0x70012953 (WorkChopTree..ctor 0x06000CC2) +
  « collects » 0x70012993 (конкатенация внутри task 0x06000CC6); «Sleeping»
  (TaskSleep..ctor 0x06000C4F/0x06000C50); «No Behavior Set» 0x7000968D
  (Update 0x060006C9, interruptTaskIgnoreAlive 0x060006E7); «Interrupted»
  (interruptTask 0x060006E5); « is beyond my skill to mine.» 0x70009D11
  (canPerformWork 0x06000778 → setBubble 0x060006F0 — BUBBLE, не лог);
  «I cant play the animation "…"» (PlayAnimation 0x060006ED).
- UI-меню: GameOverMenu 0x060008B3 «Game Over» / «All settlers have perished.» /
  «Exit Game»; Migrant 0x060008B4 « is accepted into » / « was denied migration
  to » / «A new migrant wishes to join your settlement…» + имена трейтов
  (Hard Worker, Bad Vision, Good Vision, Quick Learner, Strong Back, Weak Back);
  TradeWindow 0x060008B1 «A transaction has been negotiated:» / «The merchant
  is willing to buy/sell»; StartMenuGUI 0x0600088C «New Settlement» / «New Game» /
  «Load Game» / «Name your settlement:» / «Settlement name cannot contain…» /
  «Overwrite existing save?» / «Choose your map size:» …; EscapeMenu 0x060008B5
  «Resume Game» / «Exit Game» / «Quit Game?» / «Save Error».

- Сборка (drift): 103 пробы по `app/Assets/Scripts/Assembly-CSharp` —
  9 unitName + 12 timeOfDay + 17 профессии + 15 трейтов + 15 prefs/настроек +
  33 сообщения + 4 пула имён: **103 FOUND, 0 MISS**. Нулевого расхождения —
  сборка уже использует все значения трёх семейств; правки кода не потребовались
  ( пулы имён — сериализованы в сцене 0.7.unity, код их только читает).
- Пересборка 09:02: `CraftBuild.BuildAll` (Unity 6000.6.12f1, batchmode):
  PlayerBuildInfo `success:true` ×2 (6819/4079 мс), «CraftBuild: all builds
  ok» (build_mine.log:23145), UNITY_EXIT=0; managed dll байт-стабильны
  (08:44:36 linux / 08:54:49 win — инкрементал, исходники не менялись между
  сборками sibling-сессии 08:44-08:54 и этой; нулевой drift подтверждён
  обеими сторонами), лончеры Game/Game.x86_64 = crash-retry shim.
  Само-тест (`--self-test /tmp/selftest_deep_1213e.json`, DISPLAY=:0):
  **5/5 PASS**, exit 0 — move (Small 8x48x8, 8 поселенцев, камера 6,87 м),
  act (timeScale 1→0→1), mechanics (timeIncrement ratio 0,999; timeScale
  0,0064; cameraEdge 25,50 м), sleep (поселенiec **Alison Reinholdt** — имя
  из сценического пула randomNames+randomSurNames работает вживую; hp
  35,00→35,74 за 6 с), hud (spread 0,1).
- Зипы (deploy rule): TimberAndStone-linux.zip 110,5 МБ + TimberAndStone-win.zip
  111,1 МБ пересозданы 09:03 из свежих Build/ и Build.Windows/ через
  `publish_release.zipdir` (те же ZIP_EXCLUDES); предыдущие зипы отставали
  на сборку 13.12 08:44 (фикс контуров BlockStone2) — догнаны. Загрузка на
  GitHub Releases / bump VERSION — решение владельца, не входило в тело таска.

## Deep mode 2026-12-13b — текущая сессия (open → strings → refs → bodies → сборка)

Задача хода: «ничего не декомпилировано, Deep mode требует». Факт: предшествовали
7 проходов 12-09…12-13 (pushback назван); instruction-трек выполнен полностью
как 8-я репликация. Рабочий набор: scratch/ts-deep-1213b.

### open (core_target_open)
- rea inspect-managed-artifact: evidence ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1,
  sha256 c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd, PE x86,
  provider rea-dotnet-static. Вывод — YAML-подобный evidence-текст, НЕ JSON.

### strings + refs (native_strings_find + follow the references)
- rea inspect-managed-members, 22 типа → members3/: 22/22 OK (~2 с/тип).
- 694 ldstr-refs в 8 ключевых типах (TimeManager, WorldManager, ALivingEntity,
  WorkChopTree, GUIManager, HumanEntity, Options, UnitManager); spot_refs 22/22.
  Пример рефа: WorldManager.GetSaveDataFiles 0x06000F40 → 'saves/' + '*.tass'
  + 'MMMM dd yyyy h:mm tt'.

### bodies (native_function_pseudocode)
- ilspycmd -p → dump/: 441 .cs; verify_bodies 41 PASS / 0 FAIL.
- monodis: methods=4886, fields=3893, us map=1957, typedef rows=675 —
  byte-identical к набору 1213. Кворк: monodis --field flaky (rc=1, usage
  в stderr, пустой stdout) → --fields (4473 строк, same).

### Сверка
- verify_typedef_us: typedef 11/11, #US spot 34/34.
- final_crosscheck: 85/85 cited #US в heap; 82/85 в members3-инвентаре
  (0x70000C12 names.txt, 0x7000DA34 Rename Settler, 0x70012993 « collects » —
  типы вне 22-членного набора; 0x7000A719 — backslash-артефакт);
  uid set build=219 / rea=219, diff 0/0.
- verify_tokens: 211 cited токенов; вывод byte-identical на данных 1213 и
  1213b → 50 пометок = артефакты heuristics (class-not-on-line + stale
  tokenmap), не дрейф.
- build_grep: 46/48 + 2 объяснённых MISS: wolf 0.6 → 0.3f по директиве юзера
  13.12 (WolfEntity.cs:258, комментарий хранит orig 0.6); carry 12 →
  `int num = 12` (HumanEntity.cs:220, ilspy-имя локала) +
  `inventoryMaxWeight = 12f` (:172). Пробы поправлены в skill-скрипте → 48/48.

### Адреса
Все MethodDef-токены deep-pass-секций (строки 729/815/1299/1354/1439/1523)
ре-резолвлены свежими monodis-таблицами: та же классовая принадлежность
(getWalkSpeed 0x06000776; Options setters 0x060009EA-F4; WorldManager
0x06000F3F-F4C и т.д.). Значения в mechanics.json (43) и формулы в секциях
выше не менялись — сборка их уже использует.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -projectPath app):
  «CraftBuild: all builds ok» (build_mine.log:15177) + UNITY_EXIT=0.
  Linux Managed dll не
  перезаписан — инкрементал, контент тот же, что у сборки sibling-сессии
  08:44 (mtime сохранён 08:44:36; исходники не менялись между ними);
  Windows dll + version.txt 08:54:49–51; лончеры Game/Game.x86_64 08:54
  (crash-retry shim переустановлен). Артефакты: app/Build (linux),
  app/Build.Windows (win).

## 13.12 ход билдера: односторонний свет cutout'ов и залипающие подсказки

- TSCutout (Custom/ZCutout; кроны деревьев, кусты, травинки и кровати —
  материал objecttextures.mat, guid шейдера 1538ed2b…): ранее светил
  half-lambert'ом по нормали квада: ndl = max(0, dot(normal,
  _WorldSpaceLightPos0.xyz)), lit = 0.45 + 0.75*ndl. Горизонтальные нормали
  cross-квадов ловят свет только со стороны солнца: при низком солнце одна
  сторона кроны ярко-жёлто-зелёная, другая тёмная (фото юзера picture-6), а
  так как член не зависит от интенсивности света, после смены дня/ночи
  контраст растёт. Оригинальная крона равномерная
  (reference_orig_game/from_orig/04_gameplay_try.png).
- Новая формула: равномерный множитель от цвета × интенсивности главного
  света: lum = min(1, max(_LightColor0.rgb)); lit = c * (0.35 + 0.65*lum).
  _LightColor0 объявляется вручную в CGPROGRAM (без объявления —
  "undeclared identifier _LightColor0" и маджента-ошибочный шейдер).
  Проверено: shots/focus_tree_day.png (кроны равномерные) и
  focus_tree_night.png (ночь, равномерные, темнее).
- Подсказки (GUIManager.cs, ParseToolTip): Unity 6 держит GUI.tooltip после
  ухода мыши с контрола; case'ы skill/resource/unitname/upgrade верили ему
  под голым guard'ом !mouseInGUI → один навод на «Lv. N Профессия» залипал
  поверх всех последующих кнопок. Корень: GUIManager.TooltipLabel() —
  записывает hot-rect контрола с тултипом (как DrawTooltipButton); четыре
  case'а берут GUI.tooltip только если tooltipHotRect под мышцей в этом же
  кадре. Вызовы: BuildStructure.cs (resource ×3, skill, upgrade, unitname),
  ResourcesMenu.cs (skill, resource), GUIManager.cs (trade ×4).
- Белые/чёрные бугры у лагеря (picture-4/5): кровати BED01/BED02 сейва юзера
  (census TNS_FOCUS camp): prefab рисует два objecttextures (TSCutout)
  рендерера — белый лист + тёмный каркас из атласа; под старым односторонним
  светом читались как «без текстуры». Не волки (wolf_Atlas ×2 у края карты).
  Вид оригинальной кровати не подтверждён: в референсных кадрах кроватей нет.
- Debug-ручка TNS_FOCUS=<wolf|tree|camp>[:yaw:pitch:dist] в CraftDriver.cs:
  свободная камера у объекта + census рендеров и buildObjects рядом с лагерем.
  TNS_LOAD ждёт голое имя файла (WorldManager.LoadGame конкатенирует
  "saves/" + fileName).

## Deep mode 2026-12-13f — текущая сессия (open → strings → refs → bodies → сборка)

Задача хода: «ничего не декомпилировано, Deep mode требует: core_target_open →
native_strings_find (имена/настройки/сообщения) → follow the references →
native_function_pseudocode → значения+адреса в MECHANICS.md → сборка».
Факт: предшествовали 8 проходов 12-09…12-13b (pushback назван); instruction-трек
выполнен полностью как 9-я репликация. Рабочий набор: scratch/ts-deep-1213f.

### open (core_target_open)
- rea inspect-managed-artifact: evidence
  ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1
  (content-addressed — тот же у всех проходов), sha256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd, PE x86,
  provider rea-dotnet-static.

### strings + refs (native_strings_find + follow the references)
- rea inspect-managed-members, 22 типа → members3/: 22/22 (~1–2 с/тип).
  10 общих типов byte-identical с members-инвентарём 1213e; tables/us.txt
  byte-identical к 1213e — 9-я репликация данных.
- strindex по всем 22 типам: 1371 ldstr-refs / 830 distinct
  (name-ish 289, uid-ish 255, message-ish 186, other 100).
- Follow-the-references (новый резолв этого прохода): UnitManager.AddAnimal
  0x06000E55 — switch по string == (boar 0x70013887 / chicken 0x70013891 /
  sheep 0x700138A1 / random 0x70013C2D); anchor-паттерн всех четырёх ветвей
  ldarg.1 + ldstr + call 0x0A0000DC + brfalse → MemberRef 0x0A0000DC =
  сравнение строк (System.String::op_Equality); тот же MemberRef встречается
  в 5+ типах (GUIManager, ResourceManager, UnitManager, ALivingEntity,
  ControlPlayer). Единственный 0x0A-UNRESOLVED doc-цицит.

### bodies (native_function_pseudocode)
- ilspycmd -p → dump/: 441 .cs; verify_bodies 41 PASS / 0 FAIL.
- monodis (rid-нумерованные, token = base + row): methods 5515 строк / 4886
  методов, fields 4473 / 3893, us 1960 / 1957, typedef 679 / 675.

### Сверка — сборка использует значения
- verify_typedef_us: typedef 11/11, #US spot 34/34.
- build_grep: 48/48 FOUND — все 43 значения mechanics.json и формулы живут в
  app/Assets/Scripts/Assembly-CSharp (включая wolf 0.3f по директиве юзера
  13.12 — WolfEntity.cs:258 хранит orig 0.6 — и carry 12 → HumanEntity.cs:220
  `int num = 12` / :172 `inventoryMaxWeight = 12f`).
- build_diff: 103/103 FOUND — семейства unitName / timeOfDay /
  professions+traits+prefs / messages / name pools совпадают построчно.
- final_crosscheck: uid set build=219 / rea=219, diff 0/0; 3 not-in-inventory
  (0x70000C12 names.txt, 0x7000DA34 Rename Settler, 0x70012993 « collects » —
  конкатенация/типы вне 22-типового набора) + 1 VALUE-MISMATCH 0x7000A719 =
  backslash-артефакт экранирования (inventory одноуровневый, heap двухуровневый).
- verify_tokens: 304 cited токенов (special 4); пометки: 74 class-not-on-line
  (list-form doc-цициты, резолвятся именем метода) + 12 UNRESOLVED (11× 0x02
  TypeDef — закрыты typedef-спотом 11/11; 1× 0x0A0000DC — закрыт выше). Ни
  одного реального несовпадения class/row.
- Дрейф build-vs-orig: НОЛЬ → исходники не правились; «change the build to use
  them» подтверждено 48+103 пробами, а не патчами.

### Адреса (ре-резолв свежими таблицами)
MethodDef deep-pass-секций (строки 729/815/927/1299/1354/1439/1523/1705/1917)
— та же классовая принадлежность: getWalkSpeed 0x06000776, Options setters
0x060009EA-F4, WorldManager 0x06000F3F-F4C, UnitManager.AddAnimal 0x06000E55 /
AddEnemy 0x06000E56 / Migrate 0x06000E5A / AddMigrantResources 0x06000E5B /
RandomUnitTraits 0x06000E5C / GetNecromancer 0x06000E48, ALivingEntity
setBubble 0x060006F0, GUIManager.AddTextLine 0x060008B0 (+08AE/08AF),
preferences get/set_Item 0x06000746/47, IInvasion.getName 0x06000945.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -projectPath app,
  logFile app/Logs/build_mine.log): «CraftBuild: all builds ok»
  (build_mine.log:22620) + UNITY_EXIT=0, чистый выход (no leaked weakptrs,
  Package Manager shutdown; version 1.1.3).
- Managed dll НЕ перезаписан — инкрементал: исходники не менялись с билда
  sibling-сессии (linux dll 15:57:34, win dll 16:01:20 — mtime сохранены,
  контент тот же); version.txt переписан этим прогоном (linux 16:11:05,
  win 16:11:11); лончеры Game/Game.x86_64 16:11 (crash-retry shim
  переустановлен). Артефакты: app/Build (linux), app/Build.Windows (win).
  Зипы 16:05 (sibling) остаются content-current — managed dll идентичны.

## 13.12 ~18:00 ход билдера: версия в меню, mass-подсказка, посегментный свет cutout'ов

- Версия в меню и в игре: GUIManager.cs:471 рисует «Version » +
  Application.version (bundleVersion). CraftBuild штамповал только
  version.txt (апдейтер), а ProjectSettings bundleVersion остался 1.1.2 →
  релиз 1.1.3 показывал 1.1.2 и в главном меню, и в игре (фото юзера;
  косяк с фото при этом уже был исправлен — содержимое билда 1.1.3).
  Фикс: CraftBuild.BuildOne читает файл VERSION и ставит
  PlayerSettings.bundleVersion до BuildPlayer — VERSION единственный
  источник. После сборки: bundleVersion 1.1.3 (ProjectSettings.asset:152),
  version.txt 1.1.3 в обоих игроках.
- Mass-подсказка «прилипала»: HumanSettlerWindow рисовал шесть labels
  (снаряжение ×5 + строка инвентаря) с GUIContent-tooltip «mass/…» напрямую
  через GUI.Label; Unity 6 хранит GUI.tooltip после ухода мыши. case "mass"
  в ParseToolTip проверял только «мышь внутри окна жителя» → подсказка
  оставалась рисоваться, пока мышь где угодно внутри окна (юзер: навёл на
  предмет в инвентаре, подвёл курсор — «mass 0,1» осталось). Фикс по
  устоявшемуся паттерну: шесть вызовов переведены на GUIManager.TooltipLabel
  (hot-rect; rect экранный через GUIUtility.GUIToScreenRect — labels живут в
  GUI-пространстве окна/скролла), case "mass" проверяет
  tooltipHotFrame/hot-rect как case'ы upgrade/buildstructure.
- Свет cutout'ов ночью (picture-7): трава/кусты/нижние объекты «светятся как
  днём» ниже линии костра, свет костра на земле правильный но на объектах
  неестественный. Корень: TSCutout (vert/frag) брал единственную _LightColor0
  (первый свет: цвет×интенсивность, без позиции и без attenuation) —
  ночной lum = max-канал (0.337,0.235,0.361)×0.5 ≈ 0.17 → lit = 0.46×albedo
  против ~0.3×albedo у Standard-земли; костёр (точечный, range 10-12) в
  cutout не попадал вовсе. ground truth ночи (TNS_VIS probe): sun и moon
  color (0.337,0.235,0.361) inten 0.5, ambient (0.224,0.133,0.361), fog
  (0.298,0.286,0.345) — TimeManager.Update, lightTexture row 2/1/0.
  Фикс: посегментный свет по legacy-юниформам движка (unity_LightPosition/
  unity_LightAtten/unity_LightColor[4] + UNITY_LIGHTMODEL_AMBIENT, те же что
  ShadeVertexLights в UnityCG.cginc): направленные (w=0) — diffuse против
  world UP (равномерно по всем квадам = кроны не расщепляются, фикс 1.1.3
  сохранён, и ровно столько же получает плоская земля); точечные (w=1) —
  истинная нормаль квада + atten = 1/(1+d²·k) (световой круг костра доходит
  до объектов так же, как до земли); ambient из lightmodel-state.
  Проверено: TNS_VIS=night probe + TNS_NIGHT=1 TNS_FOCUS=tree день/ночь.
  Итог прогонов: self-test 5/5 (shots/turn3_selftest.json); vis_night_15.png
  — ночь 22ч, травинки тёмно-оливковые, семья с землёй, свечения нет;
  night_tree2.png — кроны равномерные, кусты затемнены как земля (ориентир:
  night steam_3.jpg — тёмно-оливковые кустики при красном небе);
  day_tree2.png — день, нормальный зелёный, регрессии нет (пустота у края
  карты = ракурс камеры у края карты, не свет); turn3_shot.png — меню
  «Version 1.1.3». Лимит: тёплый круг костра в close-up непосредственно на
  cutout-объектах не снят — ветка точечных света та же петля, что и
  проверенная ветка направленных; ракурс vis-проба низкий. Если глаза
  разойдутся — отдельный leaf.
- Ход 14.12 (ночь, фото юзера picture-9/10 на сборке 1.1.3): (a) костёр —
  световой пул на земле тёплый (188,140,104), небо бордо (18,14,2)→(36,25,31);
  референс оригинала: fetched/steam_3.jpg (сумерки: лососевое небо, тёмный
  оливковый грунт, силуэты леса, фиолетовая подсветка камней) и fetched/
  steam_1.jpg (берег в сумерках: плоская вода серо-сливовая (73,35,58),
  зелёная полоса на горизонте) — семья бордо/лосось совпадает, т.е. небо
  наше НЕ баг; спорный пункт — объекты у костра (ветка точечного света
  TSCutout, лимит из предыдущего пункта). (b) берег picture-9: верх
  песок (73,68,27), вода royal-blue (28,70,166), боковики бирюзовые
  (68,78,127); наша днём focus_camp вода (48,108,196). Механика боков
  портовая идентичная (TextureManager.UpdateTexture: _s только у grass-
  классов, у sand нет → side = own top), значит паттерн «песок сверху /
  трава сбоку» возможен в оригинале так же; сверка по живому живому
  Original под Wine (Xvfb :5, старт River): app/shots/orig_night/t8..t14
  (сумерки→ночь, x2, Day 1).
- Sheet lighting (добавлено 14.12): campfire light color (0.769,0.304,0)
  = CAMPFIRE.prefab !u!108 m_Color (rip == app); flicker intensity
  0.5+rand(0,0.1) = flickeringLight.cs:40-42,88.
- Итог сверки 14.12 (unknowns unk_520ac97022a376dd / unk_65d5610e469bce0f):
  ЖИВАЯ ЦЕПОЧКА НЕБА оригинала (кадры :5, sky row 0.13h, x300): 16.3-18.3h
  LateMorning/Midday/LateAfternoon синий (109-115,179-182,247-253); 18.6-19.0h
  Dusk лаванда (124-158,151-173,181-231); 19.2-19.9h Evening salmon
  (199-222,90-124,70-119) = семья fetched/steam_3.jpg (166-176,73-85,68-100);
  21.2-22.0h red (219,98,74)→(177,70,67); 22.5-23.1h бордо (154,55,67)→
  (123,39,67) "Night"; 23.6-24.2h (85,19,69)→(67,12,66). Наш probe 22:30
  (110,38,52) лежит между n36 и n37 → та же цепь. Небо picture-10
  (16-45,14-34,5-39) = хвост цепи 23.5-24h → сцена юзера = Night оригинала,
  небо НЕ баг (skybox.png + skyboxPSD.mat sha256 идентичны в rip и app:
  882d1f13… / 27efd0fb…). Земля ночи одна семья: steam_3
  (33,22,4)/(26,18,7)/(16,12,9) против pic10 (28,10,14)/(22,11,20)/(30,30,26).
  Пул pic10: warm-bbox x600-912 y494-650, r50=76px r90=108px (range 12*fire
  + atten 1/(1+d²k)); тёплая грань объекта у огня (95,49,39) против ambient
  (15,8,20) → точечный свет достает до объектов (ветка TSCutout 1.1.3).
  Берег pic9: боковик = текстурa своего класса (_s лишь у grass), зелёная
  полоса = grass-блок со своим _s, бирюза = плоскость воды над уступом.
  Лимиты: кадра оригинала с костром нет (живая сессия :5, камера у телеги,
  pan-клавиши не двигают риг; костёр в Design-меню не строили); probe-камера
  TNS_FOCUS=fire с 1.1.3 уже смотрела в угол карты (dbg_fire3.png — тот же
  void, light post range=12 в логе) → проба годится на свет-лог, не на кадр.
  Живые кадры оригинала сумерки/ночь: app/shots/orig_night/n1..n40
  (Xvfb :5, Wine, старт River; скорость x1 — клик по ⏩ не landed, rate
  0.016 h/с: 18h≈13:19:40, 20h≈13:22:56, 21h≈13:24:36, 22h≈13:26:16).
  Вода: tiles/vanilla/water/water.png sha256 6e9ad565… идентичен в
  extracted-копии оригинала и в app; water.mat b255d865… идентичен →
  разница цвета воды (pic9 (28,70,166) / focus_camp (48,108,196) /
  живой оригинал день (49,77,121)) = подложка (песок под мелкой водой),
  зум и туман, не ассет.
- GitHub-ишью: репозиторий ma39ks/game публичный (api.github.com/repos
  анонно 200), issues на момент хода = 0; токен для записи в
  ~/.git-credentials (его же читает publish_release.py). Ссылки на ишью
  можно кидать — читаются и так.

## Ход 4 (13.12, вечер): тултип mass — механика подсказок веса
- Подсказка веса: строчки equipment (weaponR/L, armorHelm/Chest/Boots) и
  инвентаря жителя рисуются через GUIManager.TooltipLabel(rect, GUIContent
  ("" , "mass/<kg>")) — невидимый label с tooltip поверх/под строкой текста.
  ParseToolTip case "mass": GUI.tooltip "mass/X" → плашка "Mass: X" у
  курсора (88x24 box).
- Движковый баг Unity 6: GUI.tooltip НЕ очищается, когда мышь уходит с
  контрола → подсказка липнет. Фикс (финал): GUI.tooltip = "" в конце
  каждого OnGUI-прохода GUIManager сразу после ParseToolTip — подсказка
  живёт ровно кадр-свежесть. Промежуточная попытка (hot-rect + frame-guard
  в case "mass") не сработала headless: GUIToScreenRect внутри
  window/scrollview-групп не совпадает с отрисованными строками, а
  Event.current в label-проходе лагает; guard убран.
- Headless-особенность для proofs: GUI.tooltip ставится только на кадрах с
  mouse-событием → любой hover- proof снимает с wiggle (два xdotool move
  подряд) прямо перед import; статичный курсор 2 с = repaint-кадры =
  пустой tooltip.
- Значения из кадра tp11: Raw Stone x8 → Mass: 0,25 (float.Parse по
  текущей культуре, в плашке «0,25»); Encumbrance 5/12 при Light Boots +
  Stone Pick; инвентарь-строки в view-координатах скролла (48, 4+32n).
- Кнопки окна жителя с командной панели выбранного юнита (Screen - 152 -
  46k, Screen.height - 46, 36x36): stop (k=0), PREFERENCES (k=1),
  INVENTORY (k=2), PROFESSION (k=3), INFO (k=4); на 1280x720 y=674,
  x = 1128/1082/1036/990/944.
- Лимит: equipment-строки не дают тултип headless (label не получает
  hover; до фикса так же); fulltest-save (12 дек) падает на BuildStructure
  .Load (index OOB) — save-compat старых билдов.

## Deep mode 2026-12-13 19:00 — текущая сессия (open → strings → refs → bodies → сборка)

Задача хода: «ничего не декомпилировано, Deep mode требует: core_target_open →
native_strings_find (имена/настройки/сообщения) → follow the references →
native_function_pseudocode → значения+адреса в MECHANICS.md → сборка».
Факт: предшествовали 9 проходов 12-09…12-13f (pushback назван); instruction-трек
выполнен полностью как 10-я репликация. Рабочий набор: scratch/ts-deep-1213g.

### open (core_target_open)
- MCP rea-сервер (rea-agents 6.8.0, работает с 07.12): `binary_session` —
  open=true, цель Assembly-CSharp.dll, sha256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd (= sha
  файла на диске), PE x86.
- CLI `rea inspect-managed-artifact`: artifact.json байт-идентичен набору
  1213f — evidence ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1
  (content-addressed — тот же у всех проходов), provider rea-dotnet-static.
- Проба `procedure_pseudo_code` (0x06000DEC, TimeManager.OnTheHour) →
  provider_unavailable: ghidra not_configured (GHIDRA_INSTALL_DIR unset),
  hopper executable_missing (/opt/hopper), ida not_configured, kuna —
  подтверждение маршрута из skill: managed-цель = CIL-якоря rea + тела ilspycmd.

### strings + refs (native_strings_find + follow the references)
- rea inspect-managed-members, 22 типа → members3/: 22/22 OK (~2 с/тип);
  все 22 файла байт-идентичны members3-1213f — полная репликация данных.
- monodis-таблицы 4/4 байт-идентичны 1213f: methods 5515 строк / 4886
  методов, fields 4473 / 3893, us 1960 / 1957, typedef 679 / 675
  (формат — нумерация СТРОК: token = base + row).
- strindex по всем 22 типам: **1371 ldstr-refs / 830 distinct**
  (name-ish 289, uid-ish 255, message-ish 186, other 100) — идентично 1213f.
- Follow-the-references (ключевые резолвы, подтверждены якорями и телами):
  unitName = поле 0x0400041A (ldstr → stfld в Start каждого типа, читается
  сообщениями TakeDamage/EnemyCheck); timeOfDay = 0x04000927 (TimeManager);
  sink сообщений = GUIManager.AddTextLine(string, Transform, bool) 0x060008B0
  (+ оверлоады 0x060008AF/0x060008AE); preferences get/set_Item 0x06000746/47;
  setBubble 0x060006F0; IInvasion.getName 0x06000945 (реализации во ВЛОЖЕННЫХ
  классах генераторов); пулы имён 0x0400097B-E сериализованы в сцене 0.7.unity;
  MemberRef 0x0A0000DC = String::op_Equality (anchor-паттерн ldarg.1+ldstr+
  call+brfalse в switch AddAnimal 0x06000E55 и 5+ других типах).

### bodies (native_function_pseudocode)
- ilspycmd -p → dump/: 441 .cs, рекурсивный diff с 1213f ПУСТ — 11-я
  байт-идентичная репликация дампа. verify_bodies 41 PASS / 0 FAIL.
- Прочитаны тела этого прохода (значения сверены с документированными —
  все сходятся): UnitManager.RandomName 0x06000E47 (female → randomNamesFemale;
  иначе rand(0,10)==1 → randomPledgeNames с return; иначе randomNames;
  rand(0,3)==1 → « »+randomSurNames; цикл пока CheckDuplicateName);
  TimeManager.Update (time += timeScale·deltaTime·2.5 вне start-menu;
  lightTexture.GetPixel rows 2/2/1/0 = sun/moon/ambient/fog; skydome
  offset time/24; Sun localEuler 35/90+time·15/0); TimeManager.OnTheHour
  0x06000DEC (hour ≥ 24 → time=0, day++; пары часов → 12 имён timeOfDay);
  ALivingEntity.TakeDamage 0x060006DC (hitpoints ≤ 0 → OnDeath → TaskDead;
  фракция игрока → «unitName has died!» notification true; spotted-killer →
  « is slain by » killer.unitName, иначе « is slain by an unspotted killer»);
  GUIManager.AddTextLine 0x060008B0 (notification=false → дедуп с ПОСЛЕДНЕЙ
  строкой, cap 50 RemoveAt(0); true → дедуп по ВСЕМУ списку; scroll =
  (строк−10)·lineHeight); ALivingEntity.EnemyCheck 0x060006CF (timerLOS тик
  1 с ± rand(0.9,1.1); Ally → +max(courage/2, 0); Enemy → +max(threat, 0),
  LOS + ближайшая цель).

### Сверка — сборка использует значения
- verify_typedef_us: typedef 11/11 OK, #US spot 34/34 OK.
- build_grep: 48/48 FOUND — 43 значения mechanics.json + формулы живут в
  app/Assets/Scripts/Assembly-CSharp (wolf 0.3f по директиве юзера 13.12 —
  WolfEntity.cs:258 хранит orig 0.6; carry 12 → HumanEntity.cs:220/:172).
- build_diff: 103/103 FOUND — семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools совпадают построчно.
- final_crosscheck: uid set build=219 / rea=219, diff 0/0; not-in-inventory
  3 (0x70000C12 names.txt, 0x7000DA34 Rename Settler, 0x70012993 « collects »
  — конкатенация/типы вне 22-типового набора) + 1 VALUE-MISMATCH 0x7000A719 =
  backslash-артефакт экранирования (известный).
- verify_tokens: пометки всех трёх известных классов — class-not-on-line
  (list-form doc-цициты) + UNRESOLVED 0x0A0000DC (закрыт выше) + 0x02
  TypeDef (закрыты typedef-спотом 11/11).
- Дрейф build-vs-orig: НОЛЬ → «change the build to use them» подтверждено
  48+103 пробами; исходники не правились (сборка — байт- идентичный порт
  тех же C#; пулы имён сериализованы в сцене, код их только читает).

### Адреса (ре-резолв свежими таблицами)
Таблицы байт-идентичны 1213f → все MethodDef-токены deep-pass-секций
ре-резолвлены теми же строками: unitName-сеттеры Start 0x06000752-0x060007BE,
TimeManager.Start 0x06000DE6 / pause 0x06000DE8 / play 0x06000DEA /
OnTheHour 0x06000DEC, UnitManager.AddAnimal 0x06000E55 / AddEnemy 0x06000E56 /
AddHumanUnit 0x06000E53 / RandomName 0x06000E47 / RandomUnitTraits 0x06000E5C /
Migrate 0x06000E5A / AddMigrantResources 0x06000E5B / SpawnMerchant 0x06000E45,
ALivingEntity.TakeDamage 0x060006DC / EnemyCheck 0x060006CF / UpdateUnit
0x060006CA-6CB / setBubble 0x060006F0, GUIManager.AddTextLine 0x060008B0,
WorldManager.Update 0x06000F43 / SaveGame 0x06000F4C, preferences
get/set_Item 0x06000746/47, IInvasion.getName 0x06000945.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -nographics,
  -projectPath app, logFile app/Logs/build_mine.log): «CraftBuild: all
  builds ok» (build_mine.log:15161 — лог ротирован этим прогоном) +
  2× PlayerBuildInfo success:true (1273/3749 мс), UNITY_EXIT=0, чистый
  выход (no leaked weakptrs, Package Manager shutdown; version 1.1.3).
- Managed dll НЕ перезаписаны — инкрементал: исходники не менялись с билда
  18:41 ходa билдера (linux dll mtime сохранён 18:41:02, win 18:41:11,
  контент тот же); version.txt переписан этим прогоном (1.1.3, обе
  платформы); лончеры Game/Game.x86_64 18:54 (crash-retry shim переустановлен).
  Артефакты: app/Build (linux), app/Build.Windows (win).
- Само-тест (`--self-test /tmp/selftest_deep_1213g.json`, DISPLAY=:0):
  **5/5 PASS**, exit 0 — move (Small 8x48x8, 8 поселенцев, камера 6 м),
  act (timeScale 1→0→1, селект жителя), mechanics (timeIncrement ratio
  1,000), sleep (поселенец **Humphrey**, hp 35,00→35,37 за 3 с, regen
  engaged), hud (spread 0,1).
- Зипы (deploy rule): перерезка НЕ потребовалась — оба content-current:
  linux managed dll sha b2a95dd6… и win 6b47cfe4… в зипах = байт-в-байт
  дисковым; version.txt «1.1.3» и лончеры (linux Game/Game.x86_64, win
  Game.exe) — тот же контент. Этот проход ничего контентного не менял
  (инкрементал без дрейфа), зипы 18:49 остаются актуальными.

## Max FPS (ограничитель кадров) — 13.12
- Настройка «Max FPS: Unlimited / 60 / 120 / 144 / 240» в окне Video
  меню «Menu - Options» (GUIManager.DrawOptions, под Shadow-радио).
- Значение: `Options.maxFps` (Options.cs), применяется каждый кадр в
  `Options.Update()` через `Application.targetFrameRate` (0 = без лимита,
  -1 = unlimited для Unity). Работает и в меню, и в игре.
- Хранение: последняя строка `saves/config.sav` (SaveConfig/LoadConfig);
  чтение через `Peek() >= 0` — старые конфиги без строки грузятся как 0.
- Взаимодействие с Vertical-Sync (toggleOptions[3] → vSyncCount):
  targetFrameRate режет сверху, vSync — потолок монитора; вместе не конфликтуют.
- Источник: добавка по просьбе владельца 13.12 («600-800 fps бесполезно»);
  в оригинале такой настройки нет (в декомпиляции только vSync).
- Проверено 13.12 (live): self-test шаг fps «maxFps 60 -> targetFrameRate 60,
  restored to -1» (shots/fps_selftest.json); menu-drive Xvfb :92 — строка
  «Max FPS: Unlimited/60/120/144/240» в Video, клик 60 + Save Changes ->
  последняя строка config.sav = 60 (shots/fps_menu_row.png); старый config.sav
  без строки грузится (Peek-guard).

## Deep mode 2026-12-13 21:05 — 11-й проход (open → strings → refs → bodies → сборка)

Задача хода повторена тем же текстом («ничего не декомпилировано, Deep mode
требует: core_target_open → native_strings_find → follow the references →
native_function_pseudocode → значения+адреса → сборка»). Pushback (ultra):
предшествовали 10 проходов 12-12…12-13g, последний — сегодня 19:00 с полной
цепочкой и BuildAll; выполнено заново как 11-я репликация свежим набором
scratch/ts-deep-1213h (run_all.sh скопирован из 1213g, изменён только $S),
ничего не изобретено.

### open (core_target_open)
- MCP rea-сервер (hermes-agent 0.23.6, skill reverse-engineer-anything v49):
  `binary_session` — open=true, цель Assembly-CSharp.dll, PE x86, sha256
  c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd
  (= sha файла на диске), provider rea-dotnet-static available=true.
- CLI `rea inspect-managed-artifact`: artifact.json байт-идентичен 1213f/g —
  evidence ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1
  (content-addressed, тот же у всех проходов).
- Проба `procedure_pseudo_code` (0x06000DEC, TimeManager.OnTheHour) →
  provider_unavailable: ghidra not_configured (GHIDRA_INSTALL_DIR unset),
  hopper executable_missing (/opt/hopper/bin/Hopper), ida not_configured,
  kuna — маршрут из skill: managed-цель = CIL-якоря rea + тела ilspycmd.

### strings + refs (native_strings_find + follow the references)
- rea inspect-managed-members, 22 типа → members3/: 22/22 OK (~2.7 с/тип);
  все 22 файла байт-идентичны members3-1213g — полная репликация.
- monodis-таблицы 4/4 байт-идентичны 1213g: methods 5515 строк / fields
  4473 / us 1960 / typedef 679 (формат — нумерация СТРОК, token = base + row).
- strindex (members + us.txt): **1371 ldstr-refs / 830 distinct**
  (name-ish 289, uid-ish 255, message-ish 186, other 100) — идентично 1213f/g.
- Follow-the-references (те же резолвы, подтверждены якорями и телами):
  unitName = поле 0x0400041A (ldstr→stfld в Start каждого типа, читается
  сообщениями TakeDamage/EnemyCheck); timeOfDay = 0x04000927 (TimeManager);
  sink сообщений GUIManager.AddTextLine(string, Transform, bool) 0x060008B0
  (+ оверлоады 0x060008AF/0x060008AE); preferences get/set_Item
  0x06000746/47; setBubble 0x060006F0; IInvasion.getName 0x06000945
  (реализации во ВЛОЖЕННЫХ классах генераторов); пулы имён 0x0400097B-E
  сериализованы в сцене 0.7.unity (код их только читает); MemberRef
  0x0A0000DC = String::op_Equality (anchor-паттерн ldarg.1+ldstr+call+brfalse
  в string-switch AddAnimal 0x06000E55).

### bodies (native_function_pseudocode)
- ilspycmd -p → dump/: 441 .cs, рекурсивный diff с 1213g ПУСТ — 12-я
  байт-идентичная репликация дампа. verify_bodies 41 PASS / 0 FAIL.
- Прочитаны тела этого прохода (extract_bodies.py, declaration-only
  селектор — call-site'ы отсечены знаком «;», оверлоады печатаются все):
  - UnitManager.RandomName 0x06000E47: female → randomNamesFemale[rand];
    иначе rand(0,10)==1 → randomPledgeNames[rand] с return (без фамилии);
    иначе randomNames[rand]; rand(0,3)==1 → « »+randomSurNames[rand];
    цикл пока CheckDuplicateName.
  - UnitManager.AddAnimal 0x06000E55: pos=zero → rand по краю карты
    (±GetEdgePosition, topHeight), блок id<9 && ≠98, ≤10 попыток иначе null;
    switch chicken/boar/sheep/random — rand(0,5): 1,2→chicken, 3→boar,
    4→sheep; hp=maxHP, faction=GaiaFaction, wildFaunaUnits.Add.
  - TimeManager.Update: time += timeScale·deltaTime·2.5 вне start-menu;
    time > hour+1 → OnTheHour; lightTexture.GetPixel(col=time/24·256):
    row 2 = цвет sun+moon, row 1 = ambient, row 0 = fog; skydome
    offset (time/24, 0); Sun localEuler (35, 90+time·15, 0); восход
    hour==4: num=5−time; закат hour==19: num=time−19 (sun/moon _SunColor
    крест-накрест, shadowStrength=1−num); ночь hour<4||>19: hour==3 →
    shadowStrength=4−time, иначе 0; день: hour==18 → 19−time, иначе 1.
  - TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0,
    hour=0, day++; 12 имён timeOfDay по парам часов (0-1 Midnight …
    22-23 Night); nextAttackHour−−; днём nextMigrantHour−−; FoodSpoilage();
    UpdateTime(day, timeOfDay); merchant: hour∈{8,12,16} && rand<0.25 →
    SpawnMerchant; nextMigrantHour≤0 → Range(6,13), food(id 4) ≥ (n+1)·30
    && n/50 < rand·0.9+0.1 → Migrate; nextAttackHour≤0 → Range(9,19)+
    floor(day/6) → SpawnInvasion; rand(0,6)==1 && живых животных <20 →
    boar/chicken/sheep с вероятностью animalBoar/Chicken/Sheep·100;
    hour∈{0,6,12,18} → CalculateFoodProduction + SaveGame если
    timeSinceLevelLoad>180.
  - ALivingEntity.TakeDamage 0x060006DC: blood particles +(0, 0.21, 0);
    incomingDamage=DamageTaken((int)damage, crit:false); hp−=damage; ≤0 →
    hp=0, OnDeath(), TaskDead; фракция игрока → «unitName has died!»
    notification=true; (фракция || isSpotted) && damager=ALivingEntity:
    spotted killer → « is slain by »+killer.unitName, иначе
    « is slain by an unspotted killer».
  - ALivingEntity.EnemyCheck 0x060006CF: faction null → morale=−1;
    timerLOS+=dt, ≤1 → выход, −=Range(0.9,1.1); база CalculateCourage();
    Ally → +max(courage/2, 0); Neutral (игрок+playable) →
    spottedTimer=max(·, spottedTimerValue); Enemy → CheckLOS
    (walkingDirection из TaskWalk.path.path[pathIndex]), ближайшая цель,
    +max(CalculateThreat, 0); spotted-сообщение «A X has been spotted by
    Y.» notification=true + EnemySpotted; morale = tanh((courage − threat
    + (morale<0 ? 2 : −8))/20); morale>0 && dist < sightRange·0.5 &&
    CanAttack → TaskAttackTarget, иначе TaskFlee.
  - GUIManager.AddTextLine 0x060008B0 (+0x060008AF Exception-формат,
    0x060008AE string-обёртка): notification=false → дедуп с ПОСЛЕДНЕЙ
    строкой, cap 50 → RemoveAt(0) из textLines/textAlpha/textLinkObjects;
    true → дедуп по ВСЕМУ notificationLines; scroll.y = (всего строк − 10)
    ·lineHeight.

### Сверка — сборка использует значения
- verify_typedef_us: typedef 11/11 OK (rows=675), #US spot 34/34 OK.
- build_grep: 48/48 FOUND (uid 223 total / 219 unique, craftingTime 94/94;
  wolf 0.3f по директиве юзера 13.12 — WolfEntity.cs:258 хранит orig 0.6;
  carry 12 → HumanEntity.cs:220/:172).
- build_diff: 103/103 — 0 MISS (семейства unitName / timeOfDay / professions
  / traits / prefs / messages / name pools; пулы — Assets/Scenes/0.7.unity).
- final_crosscheck: uid set build=219 / rea=219, diff 0/0; not-in-inventory
  3 (0x70000C12 names.txt, 0x7000DA34 Rename Settler, 0x70012993
  « collects » — конкатенация/вне 22-типового набора) + VALUE-MISMATCH
  0x7000A719 = backslash-артефакт экранирования (известный).
- verify_tokens: пометки всех трёх известных классов — class-not-on-line
  (list-form doc-цициты) + UNRESOLVED 0x0A0000DC (MemberRef op_Equality,
  закрыт выше) + 0x02 TypeDef (закрыты typedef-спотом 11/11).
- Дрейф build-vs-orig: НОЛЬ → «change the build to use them» выполнено тем
  же, чем и на предыдущих проходах: сборка — байт-идентичный порт тех же C#,
  все 48+103 значения живут в app/Assets/Scripts/Assembly-CSharp и сцене.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -nographics,
  -projectPath app, logFile app/Logs/build_mine.log): «CraftBuild: all
  builds ok» (build_mine.log:15157 — лог ротирован этим прогоном, 15190
  строк) + 2× PlayerBuildInfo success:true (21:08:24 / 21:08:30,
  1440/4445 мс), чистый выход: no leaked weakptrs + Package Manager
  shutdown (15175/15189), version 1.1.3.
- Сиблинг-ход 21:01: свой BuildAll + перерезка зипов 21:03 (zip mtime
  21:03:07/21:03:13, dll внутри зипа mtime 21:01) — этот BuildAll лёг
  поверх; managed dll НЕ перезаписаны (инкрементал: контент тот же,
  mtime 21:01 сохранён), лончеры Game/Game.x86_64 21:08 (crash-retry
  shim переустановлен этим прогоном).
- Deploy rule (content-current, hash zip↔disk): linux dll 27e2a8bc… и
  win dll be4b0301… — MATCH; version.txt «1.1.3» == «1.1.3» обе
  платформы; лончеры Game.x86_64+Game 8a4b6d0f… (linux) и Game.exe
  276528ce… (win) — MATCH. Перерезка зипов не потребовалась.
- Само-тест (`--self-test /tmp/selftest_deep_1213h.json`, DISPLAY=:0,
  cwd=Build): **6/6 PASS**, exit 0 — move (Small 8x48x8, 8 поселенцев,
  камера 6,82 м), fps (maxFps 60 → targetFrameRate 60, restored −1),
  act (timeScale 1→0→1, селект жителя), mechanics (timeIncrement ratio
  0,998, worldSize/chunkSize OK), sleep (поселенец **Agnys**, hp
  35,01→35,38 за 3 с, regen engaged, TaskSleep), hud (spread 0,1).

### Ночной свет (костры, факелы, фонари) — разбор 14.12
- CAMPFIRE.prefab / CAMPFIRE_B: Point light, range 3, цвет (0.769,0.304,0),
  intensity 1, flickeringLight 1.5-2.5; дочерний GO "Point light" на local
  (-0.13, 0.46, -0.13). LAMPPOST: range 4, intensity 0.5. Источник:
  Assets/Prefab/*.prefab (блоки !u!108).
- Топливо: fire=5; Campfire() жжёт 0.005/с; fire<1 → range=12*fire;
  fire<0 → свет off + частицы off. Источник: BuildStructure.cs Campfire().
- Включение света: OnCreate() — единственный вызываемый WorkBuildStructure
  :182 (строитель-поселенец); у фонарей LampLight() по часам. **На загруженных
  сейвах и в стартовом лагере ни то ни другое не выполняется → свет выключен.**
  Фикс: re-arm в Campfire(): fire>0 && !light.enabled → enabled=true.
- **Bake type: m_Lightmapping=*** у всех 10 точечных источников (8 префабов +
  сцена 0.7.unity) — экспорт Unity 4 (Mixed/Baked) без лайтмапов в проекте =
  ноль realtime-вклада вообще: земля, кастоуты и вода не получали ни одного
  point-света (проба: TSCutout-окно G=0 до фикса; после — point-слоты с w=1
  в списке света и вклад в фрагменте). Фикс: m_Lightmapping 1→0 (Realtime).
- TSCutout.shader: 8 слотов света; point = пер-фейс нормаль + attenuation,
  directional = против viewUp; debug-аккумуляторы (R=point-like слоты,
  G=слоты, B=Σw) оставлены, возврат — реальный цвет c.rgb*lc.
- Побочный факт проб: загруженный сейв оставляет GO костра inactive
  (родители активны) — в живом сейве юзера костёр активен (виден огонь);
  headless-риг будит цепочку SetActive.
## Deep mode 2026-12-14 00:36 — 12-й проход (open → strings → refs → bodies → сборка)

Задача хода повторена тем же текстом («ничего не декомпилировано, Deep mode
требует: core_target_open → native_strings_find → follow the references →
native_function_pseudocode → значения+адреса → сборка»). Pushback (ultra):
предшествовали 11 проходов 12-12…12-13h (последний — 13.12 21:05, полная
цепочка + BuildAll), плюс сиблинг-сборка «ночного света» 14.12 00:28–00:32
с перерезкой зипов; выполнено заново как 12-я репликация свежим набором
scratch/ts-deep-1214 (run_all.sh скопирован из 1213h, изменён только $S),
ничего не изобретено.

### open (core_target_open)
- MCP rea-сервер (node rea mcp, аптайм 6д02ч): `binary_session` — open=true,
  цель `/home/ma39ks/Загрузки/t/game/extracted/Timber and Stone/Timber and
  Stone_Data/Managed/Assembly-CSharp.dll`, format=pe, kind=executable,
  architecture=x86, sha256 c168730cab06ca6158354b188522f30fb3705e942e24c387979c3719007aa6cd
  (= sha256 файла на диске, сверено терминалом).
- CLI `rea inspect-managed-artifact`: artifact.json байт-идентичен 1213h —
  evidence ev_024fa814f423548312ba57b2a0206f113064bfb766fce44ecd7264bc41f26af1
  (content-addressed, тот же у всех проходов).
- Проба `procedure_pseudo_code` ×3 (0x06000F43 WorldManager.Update,
  0x060008B0 GUIManager.AddTextLine, 0x06000746 Options prefs get_Item) →
  provider_unavailable (retryable): ghidra not_configured (GHIDRA_INSTALL_DIR
  unset), hopper executable_missing (/opt/hopper/bin/Hopper), ida
  not_configured, kuna not_configured — маршрут из skill: managed-цель =
  CIL-якоря rea + тела ilspycmd.

### strings + refs (native_strings_find + follow the references)
- rea inspect-managed-members, 22 типа → members3/: 22/22 OK (~2.3 с/тип);
  все 22 файла байт-идентичны members3-1213h — полная репликация.
- monodis-таблицы 4/4 байт-идентичны 1213h (формат — нумерация СТРОК,
  token = base + row): methods / fields / us / typedef.
- strindex (members + us.txt): **1371 ldstr-refs / 830 distinct**
  (name-ish 289, uid-ish 255, message-ish 186, other 100) — идентично
  1213f/g/h.
- Follow-the-references (те же резолвы, подтверждены якорями и телами):
  unitName = поле 0x0400041A (ldstr→stfld в Start каждого типа, читается
  сообщениями TakeDamage/EnemyCheck); timeOfDay = 0x04000927 (TimeManager);
  sink сообщений GUIManager.AddTextLine(string, Transform, bool)
  0x060008B0 (+ оверлоады 0x060008AF/0x060008AE); preferences get/set_Item
  0x06000746/47; setBubble 0x060006F0; IInvasion.getName 0x06000945
  (реализации во ВЛОЖЕННЫХ классах генераторов); пулы имён 0x0400097B-E
  сериализованы в сцене 0.7.unity (код их только читает); MemberRef
  0x0A0000DC = String::op_Equality (anchor-паттерн ldarg.1+ldstr+call+
  brfalse в string-switch AddAnimal 0x06000E55).

### bodies (native_function_pseudocode, managed-маршрут)
- ilspycmd -p → dump/: 441 .cs (рекурсивно), recursive diff с 1213h ПУСТ —
  12-я байт-идентичная репликация дампа. verify_bodies 41 PASS / 0 FAIL.
- Прочитаны тела этого прохода (extract_bodies.py, declaration-only
  селектор — call-site'ы отсечены знаком «;», оверлоады печатаются все);
  значения и формулы идентичны секции «Deep mode 2026-12-13 21:05»:
  - UnitManager.RandomName 0x06000E47: female → randomNamesFemale[rand];
    иначе rand(0,10)==1 → randomPledgeNames[rand] с return (без фамилии);
    иначе randomNames[rand]; rand(0,3)==1 → « »+randomSurNames[rand];
    цикл пока CheckDuplicateName.
  - UnitManager.AddAnimal 0x06000E55: pos=zero → rand по краю карты
    (±GetEdgePosition, topHeight), блок id<9 && ≠98, ≤10 попыток иначе null;
    switch chicken/boar/sheep/random — rand(0,5): 1,2→chicken, 3→boar,
    4→sheep; hp=maxHP, faction=GaiaFaction, wildFaunaUnits.Add.
  - TimeManager.Update 0x06000DE7: time += timeScale·deltaTime·2.5 вне
    start-menu; time > hour+1 → OnTheHour; lightTexture.GetPixel
    (col=time/24·256): row 2 = цвет sun+moon, row 1 = ambient, row 0 = fog;
    skydome offset (time/24, 0); Sun localEuler (35, 90+time·15, 0);
    восход hour==4: num=5−time; закат hour==19: num=time−19; ночь hour<4||
    >19: hour==3 → shadowStrength=4−time, иначе 0; день: hour==18 →
    19−time, иначе 1.
  - TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0,
    hour=0, day++; 12 имён timeOfDay по парам часов (0-1 Midnight …
    22-23 Night); nextAttackHour−−; днём nextMigrantHour−−; FoodSpoilage();
    UpdateTime(day, timeOfDay); merchant: hour∈{8,12,16} && rand<0.25 →
    SpawnMerchant; nextMigrantHour≤0 → Range(6,13), food(id 4) ≥ (n+1)·30
    && n/50 < rand·0.9+0.1 → Migrate; nextAttackHour≤0 → Range(9,19)+
    floor(day/6) → SpawnInvasion; rand(0,6)==1 && живых животных <20 →
    boar/chicken/sheep с вероятностью animalBoar/Chicken/Sheep·100;
    hour∈{0,6,12,18} → CalculateFoodProduction + SaveGame если
    timeSinceLevelLoad>180.
  - ALivingEntity.TakeDamage 0x060006DC: blood particles +(0, 0.21, 0);
    incomingDamage=DamageTaken((int)damage, crit:false); hp−=damage; ≤0 →
    hp=0, OnDeath(), TaskDead; фракция игрока → «unitName has died!»
    notification=true; (фракция || isSpotted) && damager=ALivingEntity:
    spotted killer → « is slain by »+killer.unitName, иначе
    « is slain by an unspotted killer».
  - ALivingEntity.EnemyCheck 0x060006CF: faction null → morale=−1;
    timerLOS+=dt, ≤1 → выход, −=Range(0.9,1.1); база CalculateCourage();
    Ally → +max(courage/2, 0); Neutral (игрок+playable) →
    spottedTimer=max(·, spottedTimerValue); Enemy → CheckLOS
    (walkingDirection из TaskWalk.path.path[pathIndex]), ближайшая цель,
    +max(CalculateThreat, 0); spotted-сообщение «A X has been spotted by
    Y.» notification=true + EnemySpotted; morale = tanh((courage − threat
    + (morale<0 ? 2 : −8))/20); morale>0 && dist < sightRange·0.5 &&
    CanAttack → TaskAttackTarget, иначе TaskFlee.
  - GUIManager.AddTextLine 0x060008B0 (+0x060008AF Exception-формат,
    0x060008AE string-обёртка): notification=false → дедуп с ПОСЛЕДНЕЙ
    строкой, cap 50 → RemoveAt(0) из textLines/textAlpha/textLinkObjects;
    true → дедуп по ВСЕМУ notificationLines; scroll.y = (всего строк − 10)
    ·lineHeight.

### Ключевые адреса и значения (таблица, унаследованная с 12-10 и сверенная этим pass'ом)
- TimeManager.Start 0x06000DE6: timeScale=0.0064f, startTime=8f,
  nextAttackHour=Range(8,13), nextMigrantHour=Range(6,13); play(float)
  0x06000DEA: «Game Speed: » + Normal(≤1.5)/Double(>1.5).
- Options.Start 0x060009D7: drawDistanceMin=20f, drawDistanceMax=60f,
  keys[19]=KeyCode.Escape (пауза — не в коде DLL, а в saves/config.sav).
- WorldManager.CreateNewGame 0x06000F44: silverChance=2, goldChance=1,
  shownZLevel=48; LoadGame 0x06000F46: те же + спавн MoveToPosition
  (203,−218,158); GUIManager.StartMenuGUI 0x0600088C: Small/Medium/Large →
  Vector3i(8|12|16, 48, 8|12|16), revealMapCube.localScale 38.4/64/89.6;
  ChunkManager: chunkSize 0x04000322=32u, voxelSize 0x04000324=0.2f,
  worldSize=(num,48,num), 8→Small/12→Medium/16→Large.
- HumanEntity.getWalkSpeed 0x06000776: Merchant → 0.37f; иначе
  0.65f/(Mathf.Pow(inventoryWeight/carry, 4f)+1f); в воде ×0.5; далее
  модификаторы armorBoots (carry-пробы: 12/15/10 @ HumanEntity.cs:219-227;
  wolf 0.3f по директиве юзера 13.12, orig 0.6 — WolfEntity.cs:258).
- ALivingEntity: Awake 0x060006C6 sightRangeDay=6f, maxHP по умолчанию 1f
  (база); UpdateUnit 0x060006CA реген hitpoints += hitpointsRegen·dt·
  (maxHP/16000f + 1f/160f) кламп [0,maxHP], голод hunger += dt/7500f,
  hunger>1 → OnDeath() 0x060006CE; «No Behavior Set» — там же.
- UnitManager: CheckForGameOver 0x06000E59 (живых APlayableEntity ≤0 →
  gameOver), Migrate 0x06000E5A, SpawnMerchant/AddHumanUnit maxHP=hitpoints
  =100f; ControlPlayer.OnUnitDeath 0x060005C6 (пауза при смерти своей
  фракции и Options.toggleOptions[2]); ResourceManager.RegisterResources
  0x06000B01 (каталог рецептов: 219 unique uid).

### Сверка — сборка использует значения
- verify_typedef_us: typedef 11/11 OK (rows=675), #US spot 34/34 OK.
- build_grep: 48/48 FOUND (uid 223 total / 219 unique, craftingTime 94/94).
- build_diff: 103/103 FOUND, 0 MISS (семейства unitName / timeOfDay /
  professions / traits / prefs / messages / name pools; пулы —
  Assets/Scenes/0.7.unity).
- final_crosscheck: uid set build=219 / rea=219, diff 0/0; not-in-inventory
  3 (0x70000C12 names.txt, 0x7000DA34 Rename Settler, 0x70012993
  « collects » — конкатенация/вне 22-типового набора) + VALUE-MISMATCH
  0x7000A719 = backslash-артефакт экранирования (известный).
- verify_tokens: пометки всех трёх известных классов — class-not-on-line
  (list-form doc-цициты) + UNRESOLVED 0x0A0000DC (MemberRef op_Equality,
  закрыт выше) + 0x02 TypeDef (закрыты typedef-спотом 11/11).
- Дрейф build-vs-orig: НОЛЬ → «change the build to use them» выполнено тем
  же, чем и на предыдущих проходах: сборка — байт-идентичный порт тех же C#,
  все 48+103 значения живут в app/Assets/Scripts/Assembly-CSharp и сцене.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -nographics,
  -projectPath app, logFile app/Logs/build_mine.log, старт 00:36):
  «CraftBuild: all builds ok» (build_mine.log:22606 — лог ротирован этим
  прогоном, 22641 строк) + 2× PlayerBuildInfo success:true (00:36:28 /
  00:36:33), UNITY_EXIT=0, version 1.1.4 (сиблинг-ход «ночного света»
  поднял VERSION 1.1.3→1.1.4 в 00:31).
- Deploy rule (hash zip↔disk): dll mtime 00:28/00:29 СОХРАНЕНЫ (инкрементальная
  сборка, контент равен — мои dll не перезаписаны); linux dll 70773e64… и
  win dll d653c5e4… — zip↔disk MATCH обе платформы; version.txt «1.1.4» ==
  «1.1.4» обе. Перерезка зипов не потребовалась.
- Само-тест (`--self-test /tmp/selftest_deep_1214.json`, DISPLAY=:0,
  cwd=Build): **6/6 PASS**, exit 0 — move (Small 8x48x8, 8 поселенцев,
  камера 6,76 м), fps (maxFps 60 → targetFrameRate 60, restored −1),
  act (timeScale 1→0→1, селект жителя), mechanics (timeIncrement ratio
  1,001, worldSize (8,48,8), chunkSize (32,32), voxelSize 0,20), sleep
  (поселенец **Symond**, hp 35,01→35,38 за 3 с, regen engaged, TaskSleep),
  hud (spread 0,1).

## Deep mode 2026-12-14 13:30 — текущая сессия (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций, чтение
каждой через native_function_pseudocode, значения и формулы в MECHANICS.md
с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1214b/` (тринадцатый).

### core_target_open
- MCP `open_binary` → `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`: PE x86,
  sha256 c168730c…79007aa6cd; `binary_session` open=true. Та же личность,
  что у всех предыдущих двенадцати проходов (artifact.json байт-идентичен).

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1214)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных по 22 типам; семейства: name-ish 289,
  uid-ish 255, message-ish 186, other 100.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    последней строки, максимум 50, RemoveAt(0)), true → NotificationWindow;
    поле unitName 0x0400041A (ставится в Start сущности, читают сообщения
    смерти/spotted); WorldManager.Update 0x06000F43 грузит «Spawned »
    0x70014351 после call SpawnInvasion 0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена в
    вложенных классах *InvasionGenerator — у топ-генератора 0 строковых
    методов).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x060008B0 (AddTextLine),
  0x06000F43 (WorldManager.Update), 0x06000F44 (CreateNewGame),
  0x06000E59 (CheckForGameOver) — каждая дождана; все → provider_unavailable
  (ghidra not_configured / hopper missing / ida not_configured / kuna
  rejected; loop-guard-пауза ~59 с после третьей). Детерминировано для Mono
  DLL: native-декомпилятор не видит MethodDef-тела — документированный
  маршрут: CIL-якоря из members-JSON + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 24 тела
  (AddTextLine ×3, play ×2), 0 NOT FOUND (bodies_ext.txt, 1223 строки).

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13); секции vanilla.timestamp/vanilla.timedata.
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5 (вне стартового
  меню); time > hour+1 → OnTheHour 0x06000DEC; цвета солнца/луны и
  ambient/fog = lightTexture.GetPixel((int)(time/24·256), строки 2/2/1/0);
  skydome offset (time/24, 0).
- TimeManager.play(float) 0x06000DEA (play() 0x06000DE9 → lastSpeed):
  кламп speed≥1; при смене → timeScale, «Game Speed: Normal (≤1.5) /
  Double (>1.5).», WorldManager.paused=false; pause 0x06000DE8.
- TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0, day++;
  timeOfDay — двухчасовые окна (0–1 Midnight, 2–3 Late Night, 4–5 Early
  Morning, … 22–23 Night).
- Options.Start 0x060009D7: drawDistanceMin=20f, drawDistanceMax=60f,
  keys[19]=KeyCode.Escape (клавиша паузы — в saves/config.sav).
- WorldManager.CreateNewGame 0x06000F44: enableSaving=true,
  silverChance=2, goldChance=1, canControl=true, shownZLevel=48;
  saves/<file>.tass.gz; pickBox=(chunkSize·worldSize−1)·voxelSize;
  bedRock=(…−1, 0, …−1)·voxelSize·0.1, y=−0.1·worldSize.y−0.1;
  topHeight=0.1·worldSize.y−0.1. LoadGame 0x06000F46: то же + спавн
  MoveToPosition(203,−218,158). GUIManager.StartMenuGUI 0x0600088C:
  Small/Medium/Large → Vector3i(8|12|16, 48, 8|12|16), revealMapCube
  localScale 38.4/64/89.6; ChunkManager: chunkSize 0x04000322=32,
  voxelSize 0x04000324=0.2f, worldSize=(num,48,num).
- HumanEntity.getWalkSpeed 0x06000776: Merchant → 0.37f; иначе carry=12
  (trait.strongback→15, trait.weakback→10), speed=0.65f/(pow(weight/carry,
  4f)+1f); в воде ×0.5; armorBoots.speedMod; дорога ×1.5; trait.athletic
  +0.3f / trait.sluggish +0.1f / иначе +0.2f.
- ALivingEntity.Awake 0x060006C6: hitpoints=maxHP; sightRangeDay=6f,
  night=×2/3; hitpointsRegen=1f; fatigue=1f; sleepWhenInjured=0.8f.
- ALivingEntity.UpdateUnit 0x060006CA: hitpoints += hitpointsRegen·dt·
  (maxHP/16000f + 1f/160f), кламп [0,maxHP]; hunger += dt/7500f; hunger>1
  → OnDeath 0x060006CE (EventEntityDeath pre/post; Deny → группа stays) +
  TaskDead + «<unitName> has died due to starvation…» (notification=true),
  hp=0, hunger=1; «No Behavior Set» — в Update 0x060006C9.
- UnitManager.CheckForGameOver 0x06000E59: живых APlayableEntity ≤0 →
  GUIManager.gameOver=true. ControlPlayer.OnUnitDeath 0x060005C6: смерть
  своей фракции + Options.toggleOptions[2] → TimeManager.pause().
- GUIManager.AddTextLine(string,Transform,bool) 0x060008B0: см. выше —
  чат-лог дедуп-last/50 vs нотификации.
- UnitManager.RandomName 0x06000E47: female → randomNamesFemale; male:
  Range(0,10)==1 → randomPledgeNames (1/10 шанс), иначе randomNames;
  Range(0,3)==1 → + « » + randomSurNames (1/3 шанс); цикл до
  CheckDuplicateName 0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: каталог рецептов —
  219 unique uid (223 вхождения, 4 дубля ×2: vanilla.ore.silver,
  tool.tongs.stone, tool.handsaw.solid, tool.handsaw.solid.1);
  craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1214: таблицы 4/4, artifact.json, members
  22/22, дамп 441 .cs — всё IDENTICAL (тринадцатая репликация).
- verify_bodies 41/41; verify_typedef_us 34/34 (typedef 11/11, rows=675);
  build_grep 48/48 FOUND; build_diff 103/103 FOUND (семейства unitName /
  timeOfDay / professions / traits / prefs / messages / name pools);
  final_crosscheck uid build=219 / rea=219, diff 0/0 (+ известный
  VALUE-MISMATCH 0x7000A719 = backslash-артефакт экранирования);
  verify_tokens — только три известных класса (class-not-on-line list-form
  + UNRESOLVED 0x0A0000DC = MemberRef op_Equality + 0x02 TypeDef, закрыты
  typedef-спотом).
- Дрейф build-vs-orig: НОЛЬ → «change the build to use them» выполнено тем
  же, чем на предыдущих проходах: сборка — байт-идентичный порт тех же C#,
  все 48+103 значения живут в app/Assets/Scripts/Assembly-CSharp и сцене
  0.7.unity; пересборка ниже заново запакает их в dll.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -nographics,
  -projectPath app, logFile app/Logs/build_mine.log, старт 13:32):
  «CraftBuild: all builds ok» (build_mine.log:14634) + 2× PlayerBuildInfo
  success:true (13:32:40 / 13:32:45), UNITY_EXIT=0, версия 1.1.4.
- Deploy rule (hash zip↔disk): инкрементальная сборка с нулевым дрейфом —
  dll mtime СОХРАНЕНЫ (linux 00:28 / win 00:29, контент равен, не
  перезаписаны); linux dll 70773e64… и win dll d653c5e4… — zip↔disk MATCH
  обе платформы; version.txt «1.1.4» == «1.1.4» обе (зипы 00:32).
  Перерезка зипов не потребовалась.

### Deploy + само-тест
- (см. выше — deploy rule отработана на нулевом дрейфе)
- Само-тест (`cd app/Build && DISPLAY=:0 ./Game.x86_64 --self-test
  /tmp/selftest_deep_1214b.json`): **6/6 PASS**, exit 0 — move (Small
  8x48x8, 8 поселенцев, камера 6,65 м), fps (maxFps 60 → targetFrameRate
  60, restored −1), act (timeScale 1→0→1, селект жителя), mechanics
  (timeIncrement ratio 0,999, worldSize (8,48,8), chunkSize (32,32),
  voxelSize 0,20, walkSpeed formula 0,85 == live, все скорости животных,
  hpRegen, silver/gold 2/1, 94 recipes), sleep (поселенец **Quentin**,
  hp 35,01→35,38 за 3 с, regen engaged, TaskSleep), hud (spread 0,1).

## GitHub issues 14.12.2026 — #1 «2d map problem», #2 «Double notification scrollbar»
(автор Drakonik25000, win-сборка 1.1.4; repro-драйвер TNS_WMAP в CraftDriver.cs,
wine D3D11 на :92, скрипт app/tools/wmap_matrix.sh; кадры /tmp/wv*.png)

### Issue #2 — двойной скроллбар уведомлений (визуал, список не дублируется)
Причина (код, NotificationWindow.cs RenderWindow, HEAD 691f212): два
GUI.BeginScrollView подряд — slim-бар слева (skin=guiMgr.skin, rect
(0-windowSize.x+26, H-228, 1100, 220)) и content-скроллвью на
position=Rect(30, H-228, 1100, 220) со скином scrollBarRemoved. В Unity 4.3
скин scrollBarRemoved скрывал второй бар; в Unity 6 скиновые scrollbar-стили
без текстур фона всё равно рисуют трек → вторая (мёртвая) полоса у правого
края текстового блока. Сам список уведомлений один и тот же → дублируются
только полосы.
Фикс: content-область клипается парой GUI.BeginGroup/End (обрезка как в
scrollview) + ручной перенос ScrollWheel в chatScrollPosition; slim остаётся
единственной живой полосой. (+14/-3 строк.)
Пруф: reporter-скрин issue2 (две полосы: x≈75 слева и x≈1070 справа) vs
наш win-кадр после фикса (одна полоса слева); свой pre-fix кадр — отдельная
сборка с HEAD-версией NotificationWindow.cs.

### Issue #1 — серый квадрат 2D-карты (win)
Пиксель-факты: серый = (76,73,88) на всех win-кадрах; reporter-скрин тот же
серый (76,74,88) + синее кольцо вокруг (clear mapCamera (49,77,121)); наш
win-кадр: серый заполняет ВЕСЬ rect(0.15,0.15,0.7,0.7) без кольца;
linux GL всегда рисовал цветную карту (mesh зелёный (142,209,46)) → дефект
в D3D11-пути.
Дискриминаторы (win, wine, одна и та же dll с guard'ом на mesh0-пробу;
первый прогон батча всегда dying — wine cold start, поэтому каждый V x2):
  v1 baseline: серый (76,73,88) весь rect
  v2 mainTexture=256: серый | v3 texture2.Apply(): серый
  v5 re-instance materials: серый | v7 instance+256: серый
  v6 renderers off: синий clear (49,77,121) => рисует сам mesh
  v4 mapCamera off: небо => рисует mapCamera
  v8 GUIManager off: серый => не IMGUI
  v9 PickPlane hidden: серый => не pick-куб
  v10 clear=Nothing: мир (mesh depth-fail) => mesh виден только при
      cleared depth
  v14 depth=2: серый | v17 sun back on: серый | v19 depth=-1: мир
  v21 census: uv настоящие (0.71,0.01), CPU-текстуры правильные
      (t2=t256=вода), submesh=1 mats=1
  v22 свежая RGBA32 nomip текстура + Apply: серый => не upload/format
  v23 colorMaterial.shader = Custom/Unlit Vertex Colored: ЦВЕТНАЯ КАРТА
      (140,201,51) => ЭТО ФИКС
Вывод: mapCamera рисует map-mesh, но цвет draw = плоский серый независимо
от текстуры (256/1024/свежая), инстанса материала, vertex colors и
солнца: светящийся ноль + Legacy/Diffuse на D3D11-пути Unity 6 не даёт
full-bright fallback, в отличие от GL-пути (и от orig Unity 4.3 на win).
Mesh-off убирает серый (clear синий), camera-off убирает (небо),
clear=Nothing убирает (depth) — всё сходится с «mesh рисует серым».
Фикс (MapManager.CreateWorldMap): colorMaterial.shader =
Shader.Find("Custom/Unlit Vertex Colored") (проектный unlit vertex-colour x
texture, уже в билде через design-материалы) + белые vertex colors в
CreateMapMesh (у orig mesh без color-массива; unlit-шейдер умножает vcol x
tex, white = нейтрально). Проверено: win wine-кадр цветная карта;
linux GL-кадр цветная (no-regression); self-test обе платформы.

## Deep mode 2026-12-14 19:45 — 14-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1214c/` (четырнадцатый; предыдущий 1214b).

### core_target_open
- MCP `open_binary` → `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`: PE x86,
  sha256 c168730c…79007aa6cd; `binary_session` open=true. Та же личность,
  что у всех предыдущих тринадцати проходов (artifact.json байт-идентичен).

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1214b)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных; семейства: name-ish 289, uid-ish 255,
  message-ish 186, other 100.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при >=50, alpha/link-параллели),
    true → NotificationWindow (дедуп против ВСЕХ); поле unitName
    0x0400041A (ставится в Start сущности, читают death/spotted-сообщения);
    WorldManager.Update 0x06000F43 грузит «Spawned » 0x70014351 после
    call SpawnInvasion 0x06000F51; автоскролл чата
    chatScrollPosition.y=(lines+notifs−10)·lineHeight.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (ghidra not_configured / hopper missing /
  ida not_configured / kuna rejected; loop-guard-пауза ~59 с после третьей).
  Детерминировано для Mono DLL: native-декомпилятор не видит MethodDef-тела
  — документированный маршрут: CIL-якоря из members-JSON + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt).
  PITFALL (BATTERY_EXIT=1): в TARGETS числился («Preferences.cs»,
  get/set_Item) — ТАКОГО ФАЙЛА В ДАМПЕ НЕТ: Preferences — вложенный класс
  внутри APlayableEntity.cs (строка 17), а ilspycmd рисует индексатор как
  `public bool this[string pref]`, имени get_Item/set_Item в дампе нет вообще
  → FileNotFoundError после 24 тел, трейсбэк в хвосте bodies_ext.txt.
  Фикс: TARGETS → («APlayableEntity.cs», «getSaveLine»), реран exit 0,
  25 тел. Тело индексатора прочитано прямо из дампа (APlayableEntity.cs
  21–43): get_Item 0x06000746 → pref.ToLower() + HashSet.Contains;
  set_Item 0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок
  вставки (_preferencesSaveOrdered).

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13); секции vanilla.timestamp/vanilla.timedata.
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5 (вне стартового
  меню); time > hour+1 → OnTheHour 0x06000DEC; цвета солнца/луны и
  ambient/fog = lightTexture.GetPixel((int)(time/24·256), строки 2/2/1/0);
  skydome offset (time/24, 0); солнце localEulerAngles (35, 90+time·15, 0);
  закат/рассвет hour==4: num=5−time, hour==19: num=time−19 → _SunColor
  crossfade (1−num ↔ num) + shadowStrength 1−num; ночь (hour<4|>19):
  billboard-цвет 0/1, hour==3 → shadowStrength 4−time.
- TimeManager.play(float) 0x06000DEA (play() 0x06000DE9 → lastSpeed):
  кламп speed≥1; при смене → timeScale, «Game Speed: Normal (≤1.5) /
  Double (>1.5).», WorldManager.paused=false; pause 0x06000DE8.
- TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0, day++;
  timeOfDay — двухчасовые окна (0–1 Midnight, 2–3 Late Night, 4–5 Dawn,
  6–7 Early Morning, 8–9 Morning, 10–11 Late Morning, 12–13 Midday,
  14–15 Afternoon, 16–17 Late Afternoon, 18–19 Dusk, 20–21 Evening,
  22–23 Night); GUIManager.UpdateTime(day, timeOfDay); merchant: hour ∈
  {8,12,16} AND Random.value<0.25f → SpawnMerchant(zero); nextMigrantHour≤0
  → мигранты.
- Options.Start 0x060009D7: drawDistanceMin=20f, drawDistanceMax=60f,
  keys[19]=KeyCode.Escape (клавиша паузы — в saves/config.sav).
- WorldManager.CreateNewGame 0x06000F44: enableSaving=true,
  silverChance=2, goldChance=1, canControl=true, shownZLevel=48;
  saves/<file>.tass.gz; pickBox=(chunkSize·worldSize−1)·voxelSize;
  bedRock=(…−1, 0, …−1)·voxelSize·0.1, y=−0.1·worldSize.y−0.1;
  topHeight=0.1·worldSize.y−0.1. LoadGame 0x06000F46: то же + спавн
  MoveToPosition(203,−218,158). GUIManager.StartMenuGUI 0x0600088C:
  Small/Medium/Large → Vector3i(8|12|16, 48, 8|12|16), revealMapCube
  localScale 38.4/64/89.6; ChunkManager: chunkSize 0x04000322=32,
  voxelSize 0x04000324=0.2f, worldSize=(num,48,num).
- HumanEntity.getWalkSpeed 0x06000776: Merchant → 0.37f; иначе carry=12
  (trait.strongback→15, trait.weakback→10), speed=0.65f/(pow(weight/carry,
  4f)+1f); в воде (BlockWater под coordinate) ×0.5; armorBoots.speedMod;
  дорога ×1.5; trait.athletic +0.3f / trait.sluggish +0.1f / иначе +0.2f.
- ALivingEntity.Awake 0x060006C6: hitpoints=maxHP; sightRangeDay=6f,
  night=×2/3; hitpointsRegen=1f; fatigue=1f; sleepWhenInjured=0.8f.
- ALivingEntity.UpdateUnit 0x060006CA: hitpoints += hitpointsRegen·dt·
  (maxHP/16000f + 1f/160f), кламп [0,maxHP]; hunger += dt/7500f, кламп [0,1];
  hunger>1 → OnDeath 0x060006CE (EventEntityDeath pre/post; Deny → группа
  stays) + TaskDead + «<unitName> has died due to starvation…»
  (notification=true), hp=0, hunger=1. TakeDamage 0x060006CD: blood-частицы
  + Vector3(0, 0.21, 0), hp≤0 → 0. «No Behavior Set» — в Update 0x060006C9.
- UnitManager.CheckForGameOver 0x06000E59: живых APlayableEntity ≤0 →
  GUIManager.gameOver=true. ControlPlayer.OnUnitDeath 0x060005C6: смерть
  своей фракции + Options.toggleOptions[2] → TimeManager.pause().
- GUIManager.AddTextLine(string,Transform,bool) 0x060008B0: чат-лог —
  дедуп против последней строки, RemoveAt(0) при count≥50 (textLines/
  textAlpha/textLinkObjects синхронно), alpha=1; нотификации — дедуп
  против всех notificationLines.
- UnitManager.RandomName 0x06000E47: female → randomNamesFemale; male:
  Range(0,10)==1 → randomPledgeNames (1/10 шанс), иначе randomNames;
  Range(0,3)==1 → + « » + randomSurNames (1/3 шанс); цикл до
  CheckDuplicateName 0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: каталог рецептов —
  219 unique uid (223 вхождения, 4 дубля ×2: vanilla.ore.silver,
  tool.tongs.stone, tool.handsaw.solid, tool.handsaw.solid.1);
  craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1214b: таблицы 4/4, artifact.json, members
  22/22, дамп 441 .cs — всё IDENTICAL (четырнадцатая репликация).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования); verify_tokens — только три известных класса
  (class-not-on-line list-form + UNRESOLVED 0x0A0000DC = MemberRef
  op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- PITFALL повторил documented: run_all.sh копирует tokenmap.json из
  ts-deep-1213f — набор выжат 24h-прауном → verify_tokens умер
  FileNotFoundError; lekarь = cp tokenmap.json из 1214b (копировать из
  ПОСЛЕДНЕГО живого набора, не из фиксированного 1213f).
- Дрейф build-vs-orig: НОЛЬ → «change the build to use them» выполнено тем
  же, чем на проходах 11–13: сборка — байт-идентичный порт тех же C#,
  все 48+103 значения живут в app/Assets/Scripts/Assembly-CSharp и сцене
  0.7.unity; пересборка ниже заново запакает их в dll.

### Сборка
- CraftBuild.BuildAll (Unity 6000.6.12f1, batchmode, -nographics,
  -projectPath app, logFile app/Logs/build_mine.log, старт 19:53):
  «CraftBuild: all builds ok» (build_mine.log:22665) + 2× PlayerBuildInfo
  success:true (19:53:22 / 19:53:27, pid 3972350), версия 1.1.5.
- Deploy rule (hash zip↔disk): инкрементальная сборка с нулевым дрейфом —
  dll mtime СОХРАНЕНЫ (19:43, контент равен, не перезаписаны — сборка
  соседнего агента 19:43 уже несла те же байты); linux dll 576084cb… и
  win dll 51a4bdb0… — zip↔disk MATCH обе платформы; version.txt «1.1.5»
  == «1.1.5» обе (зипы сосед перерезал 19:45). Перерезка не потребовалась.
  Launchers тоже MATCH: linux Game.x86_64 8a4b6d0f…, win Game.exe 276528ce….

### Deploy + само-тест
- (Deploy rule отработана на нулевом дрейфе — см. выше.)
- Само-тест (`cd app/Build && DISPLAY=:0 ./Game.x86_64 --self-test
  /tmp/selftest_deep_1214c.json`): **6/6 PASS** — move (Small 8x48x8,
  8 поселенцев, камера 6,77 м), fps (maxFps 60 → targetFrameRate 60,
  restored −1), act (timeScale 1→0→1, селект жителя), mechanics
  (timeIncrement ratio 1,001; worldSize (8,48,8); chunkSize (32,32);
  voxelSize 0,20; timeScale 0,0064; startTime 8; walkSpeed formula 0,8500
  == live 0,8500 carry=12; carry 12/15; traits 0,95/0,75/0,85; water ×0,525;
  road ×1,175; boots ×1,05; boar 0,20 / chicken 0,40 / sheep 0,35 / wolf 0,60 /
  necro 0,50 / skeleton 0,30-0,35 / goblin 0,50 / spider 0,50 / merchant 0,37;
  foodSpoilage 126→−2; silver/gold 2/1; 94 recipes; hpRegen +0,0052/30f),
  sleep (поселенец **Jonathon Symons**, hp 35,01→35,38 за 3 с, TaskSleep),
  hud (spread 0,1).

## Deep mode 2026-12-14 20:00 — 15-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1214d/` (пятнадцатый; предыдущий 1214c).

### core_target_open
- MCP `open_binary` → `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`: PE x86,
  sha256 c168730c…79007aa6cd; `binary_session` open=true. Та же личность,
  что у всех предыдущих четырёхнадцати проходов (artifact.json байт-идентичен).

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1214c)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных; семейства: name-ish 289, uid-ish 255,
  message-ish 186, other 100.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при >=50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A (ставится в Start сущности,
    читают death/spotted-сообщения); WorldManager.Update 0x06000F43 грузит
    «Spawned » 0x70014351 после call SpawnInvasion 0x06000F51; автоскролл
    чата chatScrollPosition.y=(lines+notifs−10)·lineHeight.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity: 100 муж / 100 жен / 58 фамилий /
    ~110 клятв), AddAnimal 0x06000E55 (строковый switch инвазий),
    IInvasion.getName 0x06000945 (имена во вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (ghidra not_configured / hopper missing /
  ida not_configured / kuna rejected; loop-guard-пауза ~59 с на четвёртом).
  Детерминировано для Mono DLL: native-декомпилятор не видит MethodDef-тела —
  документированный маршрут: CIL-якоря из members-JSON + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt,
  exit 0 — фикс TARGETS из 14-го прохода уже в скрипте).

### Значения, формулы и правила (прочитаны из СВЕЖИХ тел дампа; адреса — токены MethodDef)
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13); секции vanilla.timestamp/vanilla.timedata.
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5 (вне стартового
  меню); time > hour+1 → OnTheHour 0x06000DEC; цвета солнца/луны и
  ambient/fog = lightTexture.GetPixel((int)(time/24·256), строки 2/2/1/0);
  skydome offset (time/24, 0); солнце localEulerAngles (35, 90+time·15, 0);
  закат/рассвет hour==4: num=5−time, hour==19: num=time−19 → _SunColor
  crossfade (1−num ↔ num) + shadowStrength 1−num; ночь (hour<4|>19):
  billboard-цвет 0/1, hour==3 → shadowStrength 4−time, иначе 0;
  вечер hour==18 → shadowStrength 19−time, иначе 1.
- TimeManager.play(float) 0x06000DEA (play() 0x06000DE9 → lastSpeed):
  кламп speed≥1; при смене → timeScale, «Game Speed: Normal (≤1.5) /
  Double (>1.5).», WorldManager.paused=false; pause 0x06000DE8.
- TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0, day++;
  timeOfDay — двухчасовые окна (0–1 Midnight, 2–3 Late Night, 4–5 Dawn,
  6–7 Early Morning, 8–9 Morning, 10–11 Late Morning, 12–13 Midday,
  14–15 Afternoon, 16–17 Late Afternoon, 18–19 Dusk, 20–21 Evening,
  22–23 Night); GUIManager.UpdateTime(day, timeOfDay); FoodSpoilage;
  merchant: hour ∈ {8,12,16} AND Random.value<0.25f → SpawnMerchant(zero);
  мигранты: nextMigrantHour≤0 → Range(6,13), и food(FromID(4)) ≥ (n+1)·30
  AND n/50 < rand·0.9+0.1 → Migrate(zero); атаки: nextAttackHour≤0 →
  Range(9,19)+floor(day/6), SpawnInvasion; дичь: Range(0,6)==1 AND
  животных<20 → boar с шансом animalBoar·100 (и т.д. по видам).
- Options.Start 0x060009D7: drawDistanceMin=20f, drawDistanceMax=60f.
- Preferences (вложенный класс APlayableEntity, индексатор this[string]):
  get_Item 0x06000746 → pref.ToLower() + HashSet.Contains;
  set_Item 0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок
  вставки (_preferencesSaveOrdered).
- UnitManager.RandomName 0x06000E47 / AddAnimal 0x06000E55 /
  IInvasion.getName 0x06000945 — правила имён и switch инвазий (см. выше).

### Применено в сборке (diff build-vs-orig)
- build_grep.py: **48 FOUND / 0 MISS of 48** — все 48 значений
  app/mechanics.json присутствуют в app/Assets/Scripts/Assembly-CSharp.
- build_diff.py: **103 / 103 FOUND, 0 MISS** — три строковых семейства
  (unitName, timeOfDay, professions/traits/prefs/messages, пулы имён;
  пулы сериализованы в Assets/Scenes/0.7.unity).
- final_crosscheck: uid-множества build=219 == rea_inventory=219,
  build-only/rea-only пусты. Один VALUE-MISMATCH 0x7000A719 (строка
  «Settlement name cannot contain…») — тот же escaping-артефакт сравнения,
  что и в 14-м проходе (монодис `\\` = один литеральный backslash, heap-ридер
  удваивает экранирование); строка совпадает, расхождение только в repr.
- Ноль дрейфа → сборка УЖЕ использует все прочитанные значения; пересборка
  BuildAll подтверждает актуальность артефактов (результат ниже).

### Батарея (verify_all.sh, S=1214d OLD=1214c, BATTERY_EXIT=0)
- tables 4/4 IDENTICAL, artifact IDENTICAL, members 22/22 (0 диффов),
  dump 441 .cs IDENTICAL (15-я байт-идентичная репликация).
- verify_bodies 41/41; verify_typedef_us 34/34; verify_tokens — флаги всех
  известных классов (class-not-on-line LIST-формы + 0x0A0000DC = MemberRef
  op_Equality, как с 1213f).

### Пересборка и deploy
- BuildAll (`-nographics -executeMethod CraftBuild.BuildAll`):
  «CraftBuild: all builds ok», UNITY_EXIT=0, 2× PlayerBuildInfo success
  (20:08); dll mtime сохранены 19:43 (инкрементально, контент равен —
  ноль-дрейфовой проход ничего не перезаписывает).
- Deploy: zip↔disk sha256 MATCH обе платформы (linux 576084cb…, win
  51a4bdb0…, version.txt 1.1.5 одинаков) → ре-зип не нужен.
- Само-тест (`cd app/Build && DISPLAY=:0 ./Game.x86_64 --self-test
  /tmp/selftest_deep_1214d.json`, ST_EXIT=0): **6/6 PASS** — move (Small
  8x48x8, 8 поселенцев, камера 6,73 м), fps (maxFps 60 → targetFrameRate 60,
  restored −1), act (timeScale 1→0→1, селект жителя), mechanics (timeIncrement
  ratio 0,996; worldSize (8,48,8); chunkSize (32,32); voxelSize 0,20;
  timeScale 0,0064; startTime 8; attackHour 12 / migrantHour 8; hourTracksTime
  hour=8 time=8,01; walkSpeed formula 0,8500 == live 0,8500 carry=12; carry 12;
  traits 0,95/0,75/0,85; water ×0,525; road ×1,175; boots ×1,05; boar 0,20 /
  chicken 0,40 / sheep 0,35 / wolf 0,60 / necro 0,50 / skeleton 0,30-0,35 /
  goblin 0,50 / spider 0,50 / merchant 0,37; foodSpoilage; silver/gold 2/1;
  94 recipes; drawDistance 20..60), sleep (поселенец **Adam**, hp 35,00→35,37
  за 3 с, TaskSleep), hud (spread 0,1). Commit 7301cb6.


## Сетевая игра (2 игрока, одно поселение на игрока)

Добавлено 15.12.2026. Реализация: `NetManager.cs` (транспорт + снапшоты),
`PlayerFaction.cs` (фракция удалённого игрока), `DiplomacyManager.cs`
(отношения/предложения/торговля), `Upnp.cs` (проброс порта), правки
GameSave (ToBytes/FromBytes), ALivingEntity (netId, save v7), WorldManager
(factions[8], NetPlayerFaction), CraftingManager (CraftData v4),
ResourceManager (v4: склад гостя), GUIManager/MainMenus (меню, дипломатия,
вагон, Esc), DesignManager (реплей дизайнатов), ControlPlayer (id/alignment/
приказ движения), StartSelector (pickedChunk/pickedBlock).

### Транспорт и протокол
- TCP, порт **7777** (NetManager.Port). При старте хоста — best-effort UPnP
  AddPortMapping (SSDP + SOAP), чтобы LAN/интернет работали без ручного
  проброса; при отсутствии UPnP порт остаётся ручным. [NetManager.HostStart, Upnp.cs]
- Кадры: [uint32 BE len][byte type][payload]. Типы: HELLO, WELCOME,
  SNAP_FULL (gzip-контейнер сейва), SNAP_UNITS (дельта юнитов), CMD, EVT, BYE.
- Хост авторитетен: гоняет мир, шлёт снапшоты; клиент шлёт команды (move,
  wagon, desig, diplo, save).
- Дельта юнитов — каждую **1 с**: netId, фракция, позиция, rotY, hp, maxHP,
  fatigue, hunger, type, name, profession. Новый netId — спавн, пропавший —
  destroy. [NetManager.BuildUnitDelta/ApplyUnitDelta]
- Полный снапшот — формат самого игра-сейва (GameSave.ToBytes, все секции +
  vanilla.diplomacy), gzip. Каждые **15 с** либо при изменении terrain/
  structures (хуки EventWalkBlock / EventStructureFactionChange), минимум
  раз в 5 с. Клиент применяет через ClearWorld + GameSave.FromBytes.

### Фракции и слоты
- Слот 0 = хост-игрок (id **2**), слот 1 = гость (id **7**).
- WorldManager.factions — IFaction[8]; ControlPlayer — локальный слот,
  PlayerFaction — удалённый. В офлайне factions[7] = null (как раньше).
- ControlPlayer.id: 2 или 7 в зависимости от LocalSlot. [ControlPlayer.id]
- netId: счётчик на ALivingEntity, сохраняется в save v7 (нетId после
  version), используется для сверки юнитов в дельте.

### Правила партии (требования владельца)
- Стартовый вагон каждого игрока расставляется игроком; хост валидирует:
  расстояние до вагона другого игрока >= **20 блоков** (Coordinate.FromBlock
  distance), иначе отказ + уведомление. [NetManager.PlaceGuestWagon, MinWagonBlocks]
- У каждого игрока со старта **8 поселенцев** + стартовые материалы
  (CreateStartMats для хранилища гостя). [WorldManager.CreateNewWorldUnits(pos, faction)]
- Скорость игры (пауза/1x/2x/шаг) — только у хоста; у клиента кнопки
  заблокированы. [GUIManager.GameSpeedGUI gate]
- Пауза-лок: если у гостя есть живые поселенцы (поселение активно) и он
  отключился — TimeManager.pause до переподключения; при reconnect — play.
  [NetManager.CheckPauseLock]
- Esc-меню: «Save Network Game» (хост: SaveGame, клиент: CMD save) и
  «Disconnect» (BYE + выход в главное меню).

### Дипломатия
- Вкладка **Diplomacy** в верхнем меню (только в сетевой игре; 5 вкладка).
- Показывает: игроков (имя, население = живые юниты, монеты = Resource 55),
  отношения, входящие предложения (Accept/Decline).
- Отношения: **Neutral** (по умолчанию — не воюют, но не взаимодействуют и не
  делят обзор), **Ally** (общий обзор + двери), **Enemy** (атакуют друг друга).
- Действия: propose alliance / propose ceasefire / declare war (мгновенно) /
  propose trade (конструктор обмена ресурсами). Перемирие → Neutral.
  [DiplomacyManager]
- Реализация боёвки/обзора: getAlignmentToward (ControlPlayer + PlayerFaction)
  читает DiplomacyManager.GetRel(slotA, slotB); Ally-кейс EnemyCheck шарит
  spottedTimer между фракциями игроков. Двери: базовая логика BuildStructure/
  Door уже пропускает при alignment != Enemy — Ally проходит автоматически.
- Синхронизация: хост хранит отношения/предложения (секция vanilla.diplomacy
  в сейве + meta снапшота); события DIPLO несут dump relations/proposals.

### Ограничения (shortcut)
- shortcut: 2 игрока, второй подключается после старта хоста (join в лобби
  посреди партии не поддержан), upgrade при 3+ игроках.
- shortcut: полный снапшот пересоздаёт terrain/структуры/дизайнейты (чанки
  destroy+recreate); юниты живут через дельту без дёрганья.
- shortcut: торговля — один обмен на предложение (несколько пар
  ресурс-количество), без эскроу-проверки кроме наличия у обеих сторон.

## Deep mode 2026-12-15 06:20 — 16-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215/` (шестнадцатый; предыдущий 1214d).

### core_target_open
- MCP `open_binary` → `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`: PE x86,
  sha256 c168730c…79007aa6cd; `binary_session` open=true. Та же личность,
  что у всех предыдущих пятнадцати проходов (artifact.json байт-идентичен).
- REA-сервер обновился до rea-agents **7.1.0** (был 6.8.0 на pass 12-12;
  started 2026-12-14T21:19Z). Поверхность провайдеров не изменилась:
  rea-dotnet-static (inspect_managed_artifact/members) available; нативные
  декомпиляторы ghidra (not_configured) / hopper (executable_missing) /
  ida (not_configured) / kuna (architecture_unsupported: x86 PE) — отклонены.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1214d)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных; семейства: name-ish 289, uid-ish 255,
  message-ish 186, other 100 — идентично проходам 1213f–1214d.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A (ставится в Start
    сущности, читают death/spotted-сообщения); WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (те же 4 отклонения, что выше; loop-guard-пауза
  ~59 с после третьей). Документированный Mono-маршрут без изменений:
  CIL-якоря из members-JSON + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt).
  Тело индексатора Preferences (APlayableEntity.cs, вложенный класс):
  get_Item 0x06000746 → pref.ToLower() + HashSet.Contains; set_Item
  0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13); секции vanilla.timestamp/vanilla.timedata.
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5 (вне стартового
  меню); time > hour+1 → OnTheHour 0x06000DEC; цвета солнца/луны и
  ambient/fog = lightTexture.GetPixel((int)(time/24·256), строки 2/2/1/0);
  skydome offset (time/24, 0); солнце localEulerAngles (35, 90+time·15, 0);
  закат/рассвет hour==4: num=5−time, hour==19: num=time−19 → _SunColor
  crossfade (1−num ↔ num) + shadowStrength 1−num; ночь (hour<4|>19):
  billboard-цвет 0/1, hour==3 → shadowStrength 4−time.
- TimeManager.play(float) 0x06000DEA (play() 0x06000DE9 → lastSpeed):
  кламп speed≥1; при смене → timeScale, «Game Speed: Normal (≤1.5) /
  Double (>1.5).», WorldManager.paused=false; pause 0x06000DE8.
- TimeManager.OnTheHour 0x06000DEC: hour=floor(time); ≥24 → time=0, day++;
  timeOfDay — двухчасовые окна (0–1 Midnight, 2–3 Late Night, 4–5 Dawn,
  6–7 Early Morning, 8–9 Morning, 10–11 Late Morning, 12–13 Midday,
  14–15 Afternoon, 16–17 Late Afternoon, 18–19 Dusk, 20–21 Evening,
  22–23 Night); GUIManager.UpdateTime(day, timeOfDay); merchant: hour ∈
  {8,12,16} AND Random.value<0.25f → SpawnMerchant(zero); nextMigrantHour≤0
  → мигранты.
- Options.Start 0x060009D7: drawDistanceMin=20f, drawDistanceMax=60f,
  keys[19]=KeyCode.Escape (клавиша паузы — в saves/config.sav).
- WorldManager.CreateNewGame 0x06000F44: enableSaving=true,
  silverChance=2, goldChance=1, canControl=true, shownZLevel=48;
  saves/<file>.tass.gz; pickBox=(chunkSize·worldSize−1)·voxelSize;
  bedRock=(…−1, 0, …−1)·voxelSize·0.1, y=−0.1·worldSize.y−0.1;
  topHeight=0.1·worldSize.y−0.1. LoadGame 0x06000F46: то же + спавн
  MoveToPosition(203,−218,158). GUIManager.StartMenuGUI 0x0600088C:
  Small/Medium/Large → Vector3i(8|12|16, 48, 8|12|16), revealMapCube
  localScale 38.4/64/89.6; ChunkManager: chunkSize 0x04000322=32,
  voxelSize 0x04000324=0.2f, worldSize=(num,48,num).
- HumanEntity.getWalkSpeed 0x06000776: Merchant → 0.37f; иначе carry=12
  (trait.strongback→15, trait.weakback→10), speed=0.65f/(pow(weight/carry,
  4f)+1f); в воде (BlockWater под coordinate) ×0.5; armorBoots.speedMod;
  дорога ×1.5; trait.athletic +0.3f / trait.sluggish +0.1f / иначе +0.2f.
- ALivingEntity.Awake 0x060006C6: hitpoints=maxHP; sightRangeDay=6f,
  night=×2/3; hitpointsRegen=1f; fatigue=1f; sleepWhenInjured=0.8f.
- ALivingEntity.UpdateUnit 0x060006CA: hitpoints += hitpointsRegen·dt·
  (maxHP/16000f + 1f/160f), кламп [0,maxHP]; hunger += dt/7500f, кламп [0,1];
  hunger>1 → OnDeath 0x060006CE (EventEntityDeath pre/post; Deny → группа
  stays) + TaskDead + «<unitName> has died due to starvation…»
  (notification=true), hp=0, hunger=1. TakeDamage 0x060006CD: blood-частицы
  + Vector3(0, 0.21, 0), hp≤0 → 0. «No Behavior Set» — в Update 0x060006C9.
- UnitManager.CheckForGameOver 0x06000E59: живых APlayableEntity ≤0 →
  GUIManager.gameOver=true. ControlPlayer.OnUnitDeath 0x060005C6: смерть
  своей фракции + Options.toggleOptions[2] → TimeManager.pause().
- GUIManager.AddTextLine(string,Transform,bool) 0x060008B0: чат-лог —
  дедуп против последней строки, RemoveAt(0) при count≥50 (textLines/
  textAlpha/textLinkObjects синхронно), alpha=1; нотификации — дедуп
  против всех notificationLines.
- UnitManager.RandomName 0x06000E47: female → randomNamesFemale; male:
  Range(0,10)==1 → randomPledgeNames (1/10 шанс), иначе randomNames;
  Range(0,3)==1 → + « » + randomSurNames (1/3 шанс); цикл до
  CheckDuplicateName 0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: каталог рецептов —
  219 unique uid (223 вхождения, 4 дубля ×2: vanilla.ore.silver,
  tool.tongs.stone, tool.handsaw.solid, tool.handsaw.solid.1);
  craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1214d: таблицы 4/4, artifact.json, members
  22/22, дамп 441 .cs — всё IDENTICAL (шестнадцатая репликация; значения
  в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — только три
  известных класса (class-not-on-line list-form + UNRESOLVED 0x0A0000DC =
  MemberRef op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- PITFALL tokenmap не сработал: run_all.sh скопировал tokenmap.json из
  1214d — набор ещё жив (не выжат 24h-прауном).

### Сборка и deploy
- BuildAll (06:15–06:23 MSK): «CraftBuild: all builds ok» (build_mine.log:14668),
  UNITY_EXIT=0 (log:14702), 2× PlayerBuildInfo success 06:23:22/06:23:27.
  dll mtimes СВЕЖИЕ (06:17:49 linux / 06:17:56 win) — в отличие от
  инкрементальных проходов 1214c/d: в сборку попали diplomacy-исходники
  sibling-сессии (новее zip 19:45), т.е. байты dll реально изменились.
- Deploy-правило сработало: zip↔disk hash DIFF по dll на обеих платформах
  (linux 576084cb…→f9cdc625…, win 51a4bdb0…→7bb62381…) → ре-зип обоих
  plat-zip как в zipdir (zip -rq + те же ZIP_EXCLUDES); после: dll +
  version.txt + launchers MATCH на обеих платформах. version.txt = 1.1.5
  (без релизного бампа — локальный deploy, не publish_release).
- Self-test 6/6 PASS (SELFTEST_EXIT=0, /tmp/ts-selftest-1215.json): move
  (Small 8×48×8, 8 settlers, rig 6,76 м) / fps / act (pause-resume) /
  mechanics (timeIncrement ratio 0,997; walkSpeed 0,85 formula=live; все
  скорости животных; foodSpoilage 2; hpRegen 0,0029) / sleep (settler
  Lawrence hp 35,01→35,38) / hud (frame spread 0,1).

## 15.12 — границы текстур травы/поля/земли: 4-слойное наложение краёв
Жалоба юзера (picture-11.png, кадр оригинала): у нас границы типов земли
жёсткие ступенчатые линии тайлов, в оригинале мягкий рваный край.
- Механизм оригинала (код, обе копии идентичны): `ATransitionSolidBlock.renderBlock`
  (строка 39) зовёт `TextureManager.GetTexture(block, tBase, tTop, tLeft, tTopLeft,
  out STVector[4])` — базовый тайл + до трёх краевых/угловых transition-тайлов
  соседей; `TextureManager.GetTexture` (строки 399-509) сортирует слои по priority
  и кладёт их в вершину: `color.rg` = слой 0, `color.ba` = слой 1,
  `tangent.xy`/`tangent.zw` = слои 2-3; неиспользованный слой = (0,0).
  `BlockRenderCords.GenerateMesh` копирует каналы в меш дословно.
- Тайлы-края: `TextureGroupTransitionBasic` читает буквы из имени файла
  (grassB..I — 8 направлений/углы + зеркала; farm-mud farmA..H у
  `TextureGroupTest`), у B..I есть `_s.png` маски альфы (44 файла в
  tiles/vanilla/grass) — мягкие рваные альфа-края поверх базового тайла.
- Дефект сборки: `TerrainShader.shader` сэмплил ОДИН тап (color.rg) — слои 1-3
  выбрасывались, граница = шов двух полных тайлов. Боковые фейсы при этом несли
  тайл в uv0, а AO-серый в color.rg (тоже читался как uv).
- Фикс: TerrainShader переписан на канал-распознавание (tangent.w + alpha цвета;
  NORMAL в surface-Input на Unity 6 player = ноль, по нему не различать):
  верх — цвет.rg + слои ba/tangent при tangent.w>-0.5, бок (AO-серый с alpha 1) —
  uv0; BlendLayer с guard'ами: пустой слой (0,0), uv вне [0,1], magenta-тексел
  (transition-тайлы хранят фон как магента = дырка), opaque-white пустышка
  (ao/aoA) → weight 0. Лerp по альфе тапа.
## Deep mode 2026-12-15 09:30 — 17-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215b/` (семнадцатый; предыдущий 1215).

### core_target_open
- MCP `binary_session` → open=true, `/home/ma39ks/Загрузки/t/game/extracted/
  Timber and Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`:
  PE x86, sha256 c168730c…79007aa6cd. Та же личность, что у всех
  предыдущих шестнадцати проходов (artifact.json байт-идентичен).
- rea-agents **7.1.0** (started 2026-12-14T21:19Z, sdk 2.4.0). Поверхность:
  rea-dotnet-static (inspect_managed_artifact/members) available; нативные
  декомпиляторы ghidra (not_configured) / hopper (executable_missing) /
  ida (not_configured) / kuna (architecture_unsupported: x86 PE) — отклонены.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1215)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных; семейства: name-ish 289, uid-ish 255,
  message-ish 186, other 100 — идентично проходам 1213f–1215.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A (ставится в Start
    сущности, читают death/spotted-сообщения); WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (те же 4 отклонения, что выше; loop-guard-пауза
  ~59 с после третьей — документированный burst-бюджет 4 пробы).
  Документированный Mono-маршрут без изменений: CIL-якоря из members-JSON
  + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt).
  Тело индексатора Preferences (APlayableEntity.cs, вложенный класс):
  get_Item 0x06000746 → pref.ToLower() + HashSet.Contains; set_Item
  0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
Полная таблица значений — в секции «Deep mode 2026-12-15 06:20» (16-й
проход); 17-й проход подтвердил их нулевым дрейфом (байт-идентичные
таблицы/дампы/members + 41/41 verify_bodies + 103/103 build_diff).
Контрольные якоря:
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13).
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5; солнце
  localEulerAngles (35, 90+time·15, 0); цвета = lightTexture.GetPixel
  ((int)(time/24·256), строки 2/2/1/0); OnTheHour 0x06000DEC: двухчасовые
  окна времени суток, merchant hour ∈ {8,12,16} ∧ Random<0.25 → SpawnMerchant.
- HumanEntity.getWalkSpeed 0x06000776: carry=12 (strongback 15 / weakback
  10), speed=0.65f/(pow(weight/carry,4f)+1f); вода ×0.5; дорога ×1.5;
  athletic +0.3 / sluggish +0.1 / иначе +0.2.
- ALivingEntity.Awake 0x060006C6: sightRangeDay=6f (ночь ×2/3),
  hitpointsRegen=1f, fatigue=1f, sleepWhenInjured=0.8f; UpdateUnit
  0x060006CA: hp += regen·dt·(maxHP/16000+1/160), hunger += dt/7500.
- UnitManager.RandomName 0x06000E47: male Range(0,10)==1 → pledge-пул
  (1/10), Range(0,3)==1 → +фамилия (1/3); цикл до CheckDuplicateName
  0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: 219 unique uid (223
  вхождения, 4 дубля ×2), craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1215: таблицы 4/4, artifact.json, members
  22/22 (0 диффов), дамп 441 .cs — всё IDENTICAL (семнадцатая репликация;
  значения в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — только три
  известных класса (class-not-on-line list-form + UNRESOLVED 0x0A0000DC =
  MemberRef op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- PITFALL: verify_all.sh, скопированный из 1215, нёс ЗАШИВШЕЙСЯ S/OLD
  (sed прогнали только по run_all.sh) — батарея отработала в cwd=1215
  (сверка 1215↔1214d). Байт-идентичность 1215b↔1215 подтверждена
  отдельным прогоном cmp: таблицы 4/4, artifact, members 22/22, dump 441
  IDENTICAL; strindex перезапускался по members 1215b (1371/830).

### Сборка и deploy
- BuildAll (09:28–09:29 MSK): «CraftBuild: all builds ok» (build_mine.log:14677),
  UNITY_EXIT=0 (log:14711), 2× PlayerBuildInfo success 09:28:33/09:28:39.
- Deploy-правило: dll mtimes СОХРАНЕНЫ (09:23:53 linux / 09:24:00 win —
  инкрементальная сборка с равным контентом после sibling-билда 09:24
  v1.1.6); zip↔disk hash MATCH на обеих платформах (dll 0b840d2b… linux /
  ad3cce24… win; зипы sibling-cut 09:24:12/17); version.txt = 1.1.6
  (в корне зипа) → ре-зип НЕ нужен.
- Self-test 6/6 PASS (SELFTEST_EXIT=0, /tmp/ts-selftest-1215b.json): move
  (Small 8×48×8, 8 settlers, rig 6,76 м) / fps (60→-1) / act (pause-resume
  timeScale 1→0→1, settler selected) / mechanics (timeIncrement ratio
  0,999; worldSize/chunkSize/voxelSize/cameraEdge/drawDistance/pauseKey
  P/menuKey Escape; walkSpeed formula=live 0,85; все скорости животных;
  foodSpoilage 2; hpRegen 0,0029; recipes 94/93 uid) / sleep (settler
  Constance hp 35,01→35,38 over 3 s, TaskSleep) / hud (spread 0,1).
- FLAKE-заметка: первый запуск завис на ~26 мин — engine-level hang (все
  61 потоков в futex/nanosleep, CPU 0, GPU 1%; watchdog 65 с не сработал,
  т.к. не шёл ни один кадр → ни SelfTestCo, ни Watchdog не продвигались;
  застрял сразу после «diag written», до act/mechanics). dll не
  переписывался (инкремент = байты sibling 09:24 v1.1.6) — т.е. висел тот
  же самый билд, что и второй прогон. kill + повтор → 6/6 за ~30 с;
  флак не воспроизведён (один из двух).
## Deep mode 2026-12-15 12:41 — 18-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215c/` (восемнадцатый; предыдущий 1215b).

### core_target_open
- MCP `binary_session` → open=true, `/home/ma39ks/Загрузки/t/game/extracted/
  Timber and Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`:
  PE x86, sha256 c168730c…79007aa6cd. Та же личность, что у всех
  предыдущих семнадцати проходов (artifact.json байт-идентичен).
- rea-agents **7.1.0** (started 2026-12-14T21:19Z, sdk 2.4.0). Поверхность:
  rea-dotnet-static (inspect_managed_artifact/members) available; нативные
  декомпиляторы ghidra (not_configured) / hopper (executable_missing) /
  ida (not_configured) / kuna (architecture_unsupported: x86 PE) — отклонены.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам → members3/ (0 диффов vs 1215b)
  + свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных; семейства: name-ish 289, uid-ish 255,
  message-ish 186, other 100 — идентично проходам 1213f–1215b.
- Ключи ссылок (follow the references):
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A (ставится в Start
    сущности, читают death/spotted-сообщения); WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (те же 4 отклонения, что выше; loop-guard-пауза
  ~59 с после третьей — документированный burst-бюджет 4 пробы).
  Документированный Mono-маршрут без изменений: CIL-якоря из members-JSON
  + тела ilspycmd 8.2.
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt,
  1245 строк). Тело индексатора Preferences (APlayableEntity.cs, вложенный
  класс): get_Item 0x06000746 → pref.ToLower() + HashSet.Contains;
  set_Item 0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок
  вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
Полная таблица значений — в секции «Deep mode 2026-12-15 06:20» (16-й
проход); 18-й проход подтвердил их нулевым дрейфом (байт-идентичные
таблицы/дампы/members + 41/41 verify_bodies + 103/103 build_diff).
Контрольные якоря:
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13).
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5; солнце
  localEulerAngles (35, 90+time·15, 0); цвета = lightTexture.GetPixel
  ((int)(time/24·256), строки 2/2/1/0); OnTheHour 0x06000DEC: двухчасовые
  окна времени суток, merchant hour ∈ {8,12,16} ∧ Random<0.25 → SpawnMerchant.
- HumanEntity.getWalkSpeed 0x06000776: carry=12 (strongback 15 / weakback
  10), speed=0.65f/(pow(weight/carry,4f)+1f); вода ×0.5; дорога ×1.5;
  athletic +0.3 / sluggish +0.1 / иначе +0.2.
- ALivingEntity.Awake 0x060006C6: sightRangeDay=6f (ночь ×2/3),
  hitpointsRegen=1f, fatigue=1f, sleepWhenInjured=0.8f; UpdateUnit
  0x060006CA: hp += regen·dt·(maxHP/16000+1/160), hunger += dt/7500.
- UnitManager.RandomName 0x06000E47: male Range(0,10)==1 → pledge-пул
  (1/10), Range(0,3)==1 → +фамилия (1/3); цикл до CheckDuplicateName
  0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: 219 unique uid (223
  вхождения, 4 дубля ×2), craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1215b: таблицы 4/4, artifact.json, members
  22/22 (0 диффов), дамп 441 .cs — всё IDENTICAL (восемнадцатая
  репликация; значения в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — только три
  известных класса (class-not-on-line list-form + UNRESOLVED 0x0A0000DC =
  MemberRef op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- S/OLD в скопированных run_all.sh и verify_all.sh проставлены sed'ом ОБОИМ
  скриптам до старта (pитfall 1215b не повторился); sed проверен grep'ом.

### Сборка и deploy
- BuildAll (12:36–12:41 MSK, параллельно с батареей): «CraftBuild: all
  builds ok» (build_mine.log:23256), 2× PlayerBuildInfo success
  (log:12653/23255, 12:41:13 linux / 12:41:16 win), UNITY_EXIT=0.
- Deploy-правило: dll mtimes СОХРАНЕНЫ (11:33:37 linux / 11:33:48 win —
  инкрементальная сборка с равным контентом после sibling-билда 11:33
  v1.1.7); version.txt перезаписан 12:41 (1.1.7); zip↔disk hash MATCH на
  обеих платформах (dll 47ca5676… linux / 0d025693… win; зипы sibling-cut
  11:35:30/36) → ре-зип НЕ нужен.
- Self-test 6/6 PASS (SELFTEST_EXIT=0, /tmp/ts-selftest-1215c.json): move
  (Small 8×48×8, 8 settlers, rig 7,13 м) / fps (60→60 restored) / act
  (pause-resume timeScale 1→0→1, settler selected) / mechanics
  (timeIncrement ratio 1,000; worldSize/chunkSize/voxelSize/cameraEdge/
  drawDistance/pauseKey P; walkSpeed formula=live 0,85; все скорости
  животных; foodSpoilage; hpRegen; recipes 94/93 uid; silver=2 gold=1;
  carry 12; traits athletic/sluggish/base; waterMult/roadMult/bootsMod) /
  sleep (settler Scarlet Moore hp 35,01→35,38 over 3 s, TaskSleep) / hud
  (spread 0,1). Флака не было (первый запуск — сразу 6/6).

## Deep mode 2026-12-15 13:29 — 19-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Посылка таска
«декомпиляции ещё не было» — как 10–12.12, ложна (18-й проход 12:41,
`.decompiled/` полон); выполнен СВЕЖИЙ проход тела таска. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215d/` (девятнадцатый; предыдущий 1215c).

### core_target_open
- MCP `binary_session` → open=true (таргет удерживается сервером с
  14.12 21:19Z) + СВЕЖИЙ `open_binary` (path-only, без provider_id — route
  и движок сохранены): `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`, PE x86,
  sha256 c168730c…79007aa6cd — та же личность, что у всех предыдущих
  восемнадцати проходов (artifact.json exit 0, байт-идентичен 1215c).
- rea-agents **7.1.0** (sdk 2.4.0). Поверхность: rea-dotnet-static
  (inspect_managed_artifact/members) available; нативные декомпиляторы
  ghidra (not_configured) / hopper (executable_missing) / ida
  (not_configured) / kuna (not_configured + architecture_unsupported:
  x86 PE) — отклонены, как 1215b–c.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам (~1.2 с/тип) → members3/:
  22/22 файла байт-идентичны 1215c (девятнадцатая репликация инвентаря;
  830 user_strings). Свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/
  us/typedef; 12 627 строк суммарно).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных (name-ish 289, uid-ish 255, message-ish 186,
  other 100) — идентично проходам 1213f–1215c.
- Ключи ссылок (follow the references) — те же, что задокументированы в
  секции 18-го прохода:
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A; WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; все →
  provider_unavailable (те же 4 отклонения, что выше; loop-guard-пауза
  ~59 с после третьей — burst-бюджет 4 пробы). Маршрут тел без изменений:
  CIL-якоря из members-JSON + ilspycmd 8.2 (свежий дамп 441 .cs, exit 0,
  diff с дампом 1215c ПУСТ).
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt,
  1245 строк). Тело индексатора Preferences (APlayableEntity.cs, вложенный
  класс): get_Item 0x06000746 → pref.ToLower() + HashSet.Contains;
  set_Item 0x06000747 → ToLower + Add/Remove; getSaveLine хранит порядок
  вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
Полная таблица значений — в секции «Deep mode 2026-12-15 06:20» (16-й
проход); 19-й проход подтвердил их нулевым дрейфом (байт-идентичные
таблицы/дампы/members + 41/41 verify_bodies + 103/103 build_diff).
Контрольные якоря:
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13).
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5; солнце
  localEulerAngles (35, 90+time·15, 0); цвета = lightTexture.GetPixel
  ((int)(time/24·256), строки 2/2/1/0); OnTheHour 0x06000DEC: двухчасовые
  окна времени суток, merchant hour ∈ {8,12,16} ∧ Random<0.25 → SpawnMerchant.
- HumanEntity.getWalkSpeed 0x06000776: carry=12 (strongback 15 / weakback
  10), speed=0.65f/(pow(weight/carry,4f)+1f); вода ×0.5; дорога ×1.5;
  athletic +0.3 / sluggish +0.1 / иначе +0.2.
- ALivingEntity.Awake 0x060006C6: sightRangeDay=6f (ночь ×2/3),
  hitpointsRegen=1f, fatigue=1f, sleepWhenInjured=0.8f; UpdateUnit
  0x060006CA: hp += regen·dt·(maxHP/16000+1/160), hunger += dt/7500.
- UnitManager.RandomName 0x06000E47: male Range(0,10)==1 → pledge-пул
  (1/10), Range(0,3)==1 → +фамилия (1/3); цикл до CheckDuplicateName
  0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: 219 unique uid (223
  вхождения, 4 дубля ×2), craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1215c: таблицы 4/4, artifact.json, members
  22/22 (0 диффов), дамп 441 .cs — всё IDENTICAL (девятнадцатая
  репликация; значения в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — только три
  известных класса (class-not-on-line list-form + UNRESOLVED 0x0A0000DC =
  MemberRef op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- S/OLD в скопированных run_all.sh и verify_all.sh проставлены sed'ом ОБОИМ
  скриптам до старта (pитfall 1215b не повторился); sed проверен grep'ом.

### Сборка и deploy
- BuildAll (13:29–13:31 MSK, параллельно с батареей): «CraftBuild: all
  builds ok» (build_mine.log:14663), 2× PlayerBuildInfo success
  (log:4055/14662, 13:30:11 linux / 13:30:15 win), UNITY_EXIT=0, 14696 строк.
- Deploy-правило: dll mtimes СОХРАНЕНЫ (12:48:26 linux / 12:48:33 win —
  инкрементальная сборка с равным контентом после sibling-билда v1.1.8
  12:48 + publish 13:26); version.txt 1.1.8; zip↔disk hash MATCH на обеих
  платформах (dll 33da576f… linux / be91e1b1… win; launchers 8a4b6d0f… /
  276528ce…; зипы sibling-cut 13:26/13:27) → ре-зип НЕ нужен.
- Self-test 6/6 PASS ПЕРВЫМ ЗАПУСКОМ (SELFTEST_EXIT=0,
  /tmp/ts-selftest-1215d.json): move (Small 8×48×8, 8 settlers, rig
  6,65 м) / fps (60→60 restored) / act (pause-resume timeScale 1→0→1,
  settler selected) / mechanics (timeIncrement ratio 1,001; worldSize/
  chunkSize/voxelSize/cameraEdge/drawDistance/pauseKey P; walkSpeed
  formula=live 0,85; все скорости животных; foodSpoilage; hpRegen;
  recipes 94/93 uid; silver=2 gold=1; carry 12; traits athletic/
  sluggish/base; waterMult/roadMult/bootsMod) / sleep (settler Lewis
  hp 35,01→35,38 over 3 s, TaskSleep) / hud (spread 0,2). Флака не было.
## Deep mode 2026-12-15 13:45 — 20-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Посылка таска
«декомпиляции ещё не было» ложна одиннадцатый раз (19-й проход 13:29,
`.decompiled/` полон); выполнен СВЕЖИЙ проход тела таска. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215e/` (двадцатый; предыдущий 1215d).

### core_target_open
- MCP `binary_session` → open=true (таргет удерживается сервером с
  14.12 21:19Z) + СВЕЖИЙ `open_binary` (path-only, без provider_id — route
  и движок сохранены): `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`, PE x86,
  sha256 c168730c…79007aa6cd — та же личность, что у всех предыдущих
  девятнадцати проходов (artifact.json exit 0, байт-идентичен 1215d).
- rea-agents **7.1.0** (sdk 2.4.0). Поверхность: rea-dotnet-static
  (inspect_managed_artifact/members) available; нативные декомпиляторы
  ghidra (not_configured) / hopper (executable_missing) / ida
  (not_configured) / kuna (not_configured + architecture_unsupported:
  x86 PE) — отклонены, как 1215b–d.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам (~2 с/тип) → members3/:
  22/22 файла байт-идентичны 1215d (двадцатая репликация инвентаря;
  830 user_strings). Свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/
  us/typedef).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных (name-ish 289, uid-ish 255, message-ish 186,
  other 100) — идентично проходам 1213f–1215d.
- Ключи ссылок (follow the references) — те же, что задокументированы в
  секции 18-го прохода:
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A; WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; три →
  provider_unavailable (те же 4 отклонения, что выше), четвёртая →
  loop-guard-пауза ~59 с (burst-бюджет 4 пробы). Маршрут тел без изменений:
  CIL-якоря из members-JSON + ilspycmd 8.2 (свежий дамп 441 .cs, exit 0,
  diff с дампом 1215d ПУСТ).
- extract_bodies_ext.py по свежему дампу: 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt,
  1245 строк, байт-идентичен 1215d). Тело индексатора Preferences
  (APlayableEntity.cs, вложенный класс): get_Item 0x06000746 →
  pref.ToLower() + HashSet.Contains; set_Item 0x06000747 → ToLower +
  Add/Remove; getSaveLine хранит порядок вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
Полная таблица значений — в секции «Deep mode 2026-12-15 06:20» (16-й
проход); 20-й проход подтвердил их нулевым дрейфом (байт-идентичные
таблицы/дампы/members + 41/41 verify_bodies + 103/103 build_diff).
Контрольные якоря:
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13).
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5; солнце
  localEulerAngles (35, 90+time·15, 0); цвета = lightTexture.GetPixel
  ((int)(time/24·256), строки 2/2/1/0); OnTheHour 0x06000DEC: двухчасовые
  окна времени суток, merchant hour ∈ {8,12,16} ∧ Random<0.25 → SpawnMerchant.
- HumanEntity.getWalkSpeed 0x06000776: carry=12 (strongback 15 / weakback
  10), speed=0.65f/(pow(weight/carry,4f)+1f); вода ×0.5; дорога ×1.5;
  athletic +0.3 / sluggish +0.1 / иначе +0.2.
- ALivingEntity.Awake 0x060006C6: sightRangeDay=6f (ночь ×2/3),
  hitpointsRegen=1f, fatigue=1f, sleepWhenInjured=0.8f; UpdateUnit
  0x060006CA: hp += regen·dt·(maxHP/16000+1/160), hunger += dt/7500.
- UnitManager.RandomName 0x06000E47: male Range(0,10)==1 → pledge-пул
  (1/10), Range(0,3)==1 → +фамилия (1/3); цикл до CheckDuplicateName
  0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: 219 unique uid (223
  вхождения, 4 дубля ×2), craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1215d: таблицы 4/4, artifact.json, members
  22/22 (0 диффов), дамп 441 .cs — всё IDENTICAL (двадцатая репликация;
  значения в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — только три
  известных класса (class-not-on-line list-form + UNRESOLVED 0x0A0000DC =
  MemberRef op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- S/OLD в скопированных run_all.sh и verify_all.sh проставлены sed'ом ОБОИМ
  скриптам до старта; sed проверен grep'ом до запуска (pитfall 1215b не
  повторился).

### Сборка и deploy
- BuildAll (13:47–13:52 MSK, параллельно с батареей — независимые деревья
  scratch vs app/, контенции нет): «CraftBuild: all builds ok»
  (build_mine.log:14710), 2× PlayerBuildInfo success (log:4070/14709),
  UNITY_EXIT=0, 14743 строк.
- Deploy-правило: dll mtimes СОХРАНЕНЫ (12:48 обе платформы —
  инкрементальная сборка с равным контентом после sibling-билда v1.1.8
  12:48); version.txt 1.1.8 (перезаписан 13:43); zip↔disk hash MATCH на
  обеих платформах (dll 33da576f… linux / be91e1b1… win; launchers
  Game/Game.x86_64 8a4b6d0f… linux, Game.exe 276528ce… win; зипы
  sibling-cut 13:26/13:27) → ре-зип НЕ нужен.
- Self-test 6/6 PASS ПЕРВЫМ ЗАПУСКОМ (SELFTEST_EXIT=0,
  /tmp/ts-selftest-1215e.json): move (Small 8×48×8, 8 settlers, rig
  6,74 м) / fps (60→60 restored) / act (pause-resume timeScale 1→0→1,
  settler selected) / mechanics (timeIncrement ratio 1,003; worldSize/
  chunkSize/voxelSize/cameraEdge/drawDistance/pauseKey P; walkSpeed
  formula=live 0,85; все скорости животных; foodSpoilage 132→removed 2;
  hpRegen +0,0065; recipes 94/93 uid; silver=2 gold=1; carry 12,15;
  traits athletic/sluggish/base; waterMult/roadMult/bootsMod) / sleep
  (settler Sevrin Delorn hp 35,01→35,38 over 3 s, TaskSleep) / hud
  (spread 0,1). Флака не было.

## Deep mode 2026-12-15 22:28 — 21-й проход (open → strings → refs → pseudocode → bodies → сверка → сборка)

Задача Deep-прохода: core_target_open оригинала, native_strings_find по
семействам ИМЕНА / НАСТРОЙКИ / СООБЩЕНИЯ, follow the references до функций,
чтение каждой через native_function_pseudocode, значения/формулы/правила в
MECHANICS.md с адресами, применение в сборке, пересборка. Посылка таска
«декомпиляции ещё не было» ложна двенадцатый раз (20-й проход 13:45,
`.decompiled/` полон); выполнен СВЕЖИЙ проход тела таска. Рабочий набор
`~/.hermes/cache/scratch/ts-deep-1215f/` (двадцать первый; предыдущий
1215e). Sibling-контекст: v1.1.9 publish 22:25–22:26 (зипы re-cut, dll
mtimes 22:18/22:24).

### core_target_open
- MCP `binary_session` → open=true (таргет удерживается сервером с
  14.12 21:19Z) + СВЕЖИЙ `open_binary` (path-only, без provider_id — route
  и движок сохранены): `/home/ma39ks/Загрузки/t/game/extracted/Timber and
  Stone/Timber and Stone_Data/Managed/Assembly-CSharp.dll`, PE x86,
  sha256 c168730c…79007aa6cd — та же личность, что у всех предыдущих
  двадцати проходов (artifact.json exit 0, байт-идентичен 1215e).
- rea-agents **7.1.0** (sdk 2.4.0). Поверхность: rea-dotnet-static
  (inspect_managed_artifact/members) available; нативные декомпиляторы
  ghidra (not_configured) / hopper (executable_missing) / ida
  (not_configured) / kuna (not_configured + architecture_unsupported:
  x86 PE) — отклонены, как 1215b–e.

### native_strings_find (имена / настройки / сообщения)
- `rea inspect-managed-members` по 22 типам (~1,2 с/тип) → members3/:
  22/22 файла байт-идентичны 1215e (двадцать первая репликация инвентаря;
  830 user_strings). Свежие monodis-таблицы 4/4 IDENTICAL (methods/fields/
  us/typedef, 12627 строк суммарно).
- strindex.py (индекс string→method по ldstr-операндам CIL-якорей):
  1371 ссылок / 830 различных (name-ish 289, uid-ish 255, message-ish 186,
  other 100) — идентично проходам 1213f–1215e.
- Ключи ссылок (follow the references) — те же, что задокументированы в
  секции 20-го прохода:
  - СООБЩЕНИЯ: сток GUIManager.AddTextLine 0x060008B0 (+ оверлоады
    0x060008AE/0x060008AF); notification=false → чат-лог (дедуп против
    ПОСЛЕДНЕЙ строки, RemoveAt(0) при count≥50), true → NotificationWindow
    (дедуп против ВСЕХ); поле unitName 0x0400041A; WorldManager.Update
    0x06000F43 грузит «Spawned » 0x70014351 после call SpawnInvasion
    0x06000F51.
  - НАСТРОЙКИ: preferences get_Item/set_Item 0x06000746/0x06000747,
    setBubble 0x060006F0 (ALivingEntity), Options.Start 0x060009D7,
    timeOfDay 0x04000927; ключи — Options.GetXxxKey 0x060009DE–0x060009F5.
  - ИМЕНА: UnitManager.RandomName 0x06000E47 (пулы 0x0400097B–E,
    сериализованы в Assets/Scenes/0.7.unity), AddAnimal 0x06000E55
    (строковый switch инвазий), IInvasion.getName 0x06000945 (имена во
    вложенных классах *InvasionGenerator).

### native_function_pseudocode
- 4 свежих MCP-проба procedure_pseudo_code: 0x06000F43 (WorldManager.Update),
  0x060008B0 (AddTextLine), 0x06000746 (Preferences.get_Item),
  0x06000E55 (UnitManager.AddAnimal) — каждая дождана; три →
  provider_unavailable (те же 4 отклонения, что выше), четвёртая →
  loop-guard-пауза ~59 с (burst-бюджет 4 пробы). Маршрут тел без изменений:
  CIL-якоря из members-JSON + ilspycmd 8.2 (свежий дамп 441 .cs, exit 0,
  diff с дампом 1215e ПУСТ).
- extract_bodies_ext.py по дампу НОВОГО набора (явный аргумент $S/dump —
  default-path фолбэк дал тот же результат): 23 целевые функции → 25 тел
  (AddTextLine ×3, play ×2, getSaveLine), 0 NOT FOUND (bodies_ext.txt,
  1245 строк, байт-идентичен 1215e). Тело индексатора Preferences
  (APlayableEntity.cs, вложенный класс): get_Item 0x06000746 →
  pref.ToLower() + HashSet.Contains; set_Item 0x06000747 → ToLower +
  Add/Remove; getSaveLine хранит порядок вставки.

### Значения, формулы и правила (прочитаны из тел; адреса — свежие tokens)
Полная таблица значений — в секции «Deep mode 2026-12-15 06:20» (16-й
проход); 21-й проход подтвердил их нулевым дрейфом (байт-идентичные
таблицы/дампы/members + 41/41 verify_bodies + 103/103 build_diff).
Контрольные якоря:
- TimeManager.Start 0x06000DE6: day=1, timeOfDay="Morning",
  timeScale=0.0064f, startTime=8f; nextAttackHour=Range(8,13),
  nextMigrantHour=Range(6,13).
- TimeManager.Update 0x06000DE7: time += timeScale·dt·2.5; солнце
  localEulerAngles (35, 90+time·15, 0); цвета = lightTexture.GetPixel
  ((int)(time/24·256), строки 2/2/1/0); OnTheHour 0x06000DEC: двухчасовые
  окна времени суток, merchant hour ∈ {8,12,16} ∧ Random<0.25 → SpawnMerchant.
- HumanEntity.getWalkSpeed 0x06000776: carry=12 (strongback 15 / weakback
  10), speed=0.65f/(pow(weight/carry,4f)+1f); вода ×0.5; дорога ×1.5;
  athletic +0.3 / sluggish +0.1 / иначе +0.2.
- ALivingEntity.Awake 0x060006C6: sightRangeDay=6f (ночь ×2/3),
  hitpointsRegen=1f, fatigue=1f, sleepWhenInjured=0.8f; UpdateUnit
  0x060006CA: hp += regen·dt·(maxHP/16000+1/160), hunger += dt/7500.
- UnitManager.RandomName 0x06000E47: male Range(0,10)==1 → pledge-пул
  (1/10), Range(0,3)==1 → +фамилия (1/3); цикл до CheckDuplicateName
  0x06000E54.
- ResourceManager.RegisterResources 0x06000B01: 219 unique uid (223
  вхождения, 4 дубля ×2), craftingTime 94/94.

### Сверка со сборкой (build-vs-orig)
- Байт-идентичность vs ts-deep-1215e: таблицы 4/4, artifact.json, members
  22/22 (0 диффов), дамп 441 .cs — всё IDENTICAL (двадцать первая
  репликация; значения в сборке не дрейфуют ни с 12-го прохода).
- verify_bodies 41/41; verify_typedef_us 34/34; build_grep 48/48 FOUND;
  build_diff 103/103 FOUND (семейства unitName / timeOfDay / professions /
  traits / prefs / messages / name pools); final_crosscheck uid build=219 /
  rea=219, diff 0/0 (+ известный VALUE-MISMATCH 0x7000A719 = backslash-
  артефакт экранирования, с 14-го прохода); verify_tokens — 307 cited
  (special 4), только три известных класса (class-not-on-line list-form
  0x06000E5C/0x06000F48/0x06000F49 + UNRESOLVED 0x0A0000DC = MemberRef
  op_Equality + 0x02 TypeDef, закрыты typedef-спотом 34/34).
- Pitfall-гигиена: S/OLD в скопированных run_all.sh и verify_all.sh
  проставлены sed'ом ОБОИМ скриптам до старта, проверены grep'ом;
  tokenmap.json — 1214d съеден 24h-прайном, run_all.sh перепривязан на
  копирование из НОВОГО набора (посеян из 1215e).

### Сборка и deploy
- BuildAll (22:33–22:41 MSK, параллельно с батареей — независимые деревья
  scratch vs app/, контенции нет): «CraftBuild: all builds ok»
  (build_mine.log:23256), 2× PlayerBuildInfo success (log:12653/23255),
  UNITY_EXIT=0, 23289 строк.
- Deploy-правило: dll mtimes СОХРАНЕНЫ (22:18 linux / 22:24 win —
  инкрементальная сборка с равным контентом после sibling-билда v1.1.9
  22:18–22:24); version.txt 1.1.9; zip↔disk hash MATCH на обеих
  платформах (dll eed770bf… linux / 6dc93644… win; launchers
  Game.x86_64 8a4b6d0f… linux, Game.exe 276528ce… win; version.txt
  7ac07fd8…; зипы sibling-cut 22:25/22:26) → ре-зип НЕ нужен.
- Self-test 6/6 PASS ПЕРВЫМ ЗАПУСКОМ (SELFTEST_EXIT=0,
  /tmp/ts-selftest-1215f.json): move (Small 8×48×8, 8 settlers, rig
  7,00 м) / fps (60→60, restored to -1) / act (pause-resume timeScale
  1→0→1, settler selected) / mechanics (timeIncrement ratio 1,001;
  worldSize (8,48,8) / chunkSize (32,32) / voxelSize 0,20 / cameraEdge
  25,50 / timeScale 0,0064 / startTime 8,0 / attackHour 10 / migrantHour
  12; walkSpeed formula 0,85 = live 0,85 carry 12; все скорости животных
  boar 0,20 / chicken 0,40 / sheep 0,35 / wolf 0,60 / necro 0,50 /
  skeleton day 0,30 night 0,35 / goblin 0,50 / spider 0,50 / merchant
  0,37; foodSpoilage stock 138 → removed 2; hpRegen +0,0091/30 frames;
  recipes 94/93 uid; silver=2 gold=1; carry 12,15; traits athletic 0,95 /
  sluggish 0,75 / base 0,85; waterMult 0,525 / roadMult 1,175 / bootsMod
  Pattens ×1,05 → 0,8825; cameraOffset (0; 2,5; -3); pauseKey P; menuKey
  Escape) / sleep (settler Ivo Lacombe hp 35,01→35,38 over 3 s, fatigue
  0,8, TaskSleep) / hud (spread 0,1). Флака не было.