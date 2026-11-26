# Night Kitchen — правила проекта

Сеттинг: повар днём обустраивает кухню кафе, ночью защищает кладовую от крыс и тараканов. Кор взят у Duck Survival (день — стройка, ночь — волны, навыки 1 из 3), тема заменена осознанно.

Файл для всех, кто работает с проектом (люди и AI-агенты). Перед любыми изменениями — прочитать.

## 1. Код — только в `Assets/Scripts`
- Один скрипт = одна ответственность. Никаких «GameManager на 2000 строк».
  Ориентир: до ~150 строк; вырос — дробим.
- Подпапки по зонам: `Core` (жизненный цикл, фазы день/ночь, события), `Player`, `Enemies`,
  `Buildings`, `Combat` (здоровье, урон, снаряды, наведение), `Economy` (золото, кристаллы),
  `Progression` (опыт, выпадение навыков), `Skills` (навыки повара: `SkillDefinition` — описание и цифры, `Skill<T>` — поведение, `Objects` — их снаряды и зоны), `Feedback` (отклик на удары: цифры урона, вспышки, смерть), `UI`, `Data` (классы ScriptableObject-конфигов),
  `Utils`, `Editor` (только editor-скрипты).
- Namespace = `SurvivalGame.<Папка>` (например `SurvivalGame.Combat`). Root Namespace проекта — `SurvivalGame`.
- Общее поведение выносим в абстрактные классы/интерфейсы и переиспользуем:
  например `Building` → `Tower`, `Mine` (касса);
  `EnemyBase` → `MeleeEnemy`, `RangedEnemy`; `Projectile` → `Bullet`, `Shell`;
  `UpgradeCard` → конкретные карточки. Компоненты вроде `Health`, `Targeting` — общие для всех.
- Цифры баланса (здоровье, урон, цены, волны, главы) не хардкодим в коде —
  держим в ScriptableObject-ассетах в `Assets/Content/Configs` (Player, Enemies, Waves, Buildings, Skills, Economy, Progression, Feedback).
- Связи между системами — через события/интерфейсы, а не прямые ссылки «все на всех».

## 2. Все файлы игры — в `Assets/Content`
- `Scenes`, `Models`, `Materials`, `Textures`, `Prefabs/{Player,Enemies,Buildings,Projectiles,UI}`,
  `Animations`, `Audio/{Music,SFX}`, `VFX`, `UI/{Sprites,Fonts}`, `Configs`, `Settings` (URP).
- Импортированные ассеты сразу настраиваем (сжатие текстур, импорт моделей, аудио).
- Исключение: служебные папки пакетов, которые Unity создаёт сам (например `TextMesh Pro`).

## 3. Иерархия сцены — сгруппирована
Корневые группы (пустые объекты), порядок сверху вниз:
- `Managers` — системные объекты и менеджеры
- `Cameras`
- `Lighting` — свет, Volume
- `Environment` — земля, декор
- `Gameplay` → `Player`, `Base`, `Buildings` (площадки), `Enemies`, `Projectiles`, `Pickups`, `Effects`
- `UI` — канвасы и EventSystem
Объекты, создаваемые во время игры, спавним в соответствующую группу.

## 4. UI — через Canvas, адаптивно под портрет
- Весь UI — uGUI Canvas + префабы в `Content/Prefabs/UI`, чтобы правки можно было делать руками в редакторе.
  Не строим UI целиком из кода и не рисуем через OnGUI.
- Canvas Scaler: Scale With Screen Size, референс 1080×1920, Match = 0.5.
- Элементы привязываем якорями к краям/углам, а не абсолютными координатами.
- Учитываем safe area (вырезы, скругления) — HUD внутри контейнера с компонентом SafeArea.
- Проверяем на 9:16, 9:19.5, 9:20 и 3:4 (планшет).
- Полоски здоровья над персонажами — не отдельные world-space канвасы, а виджеты `HealthBarView` (UI Slider) на общем слое `Canvas/WorldBars`, ими управляет `HealthBarSystem` с пулом. Персонажу нужен `HealthBarAnchor` (префаб полоски + высота).
- Текст — TextMeshPro, шрифт `Content/UI/Fonts/Main SDF` (есть кириллица).

## Платформа
Android, портретная ориентация. Основная сцена: `Assets/Content/Scenes/Game.unity`.

## Слои
- 8 `Player` — повар
- 9 `Enemy` — враги (по нему ищут цели повар и башни)
- 10 `Pickup` — монеты и другие подбираемые предметы (физически ни с чем не сталкиваются)

## Сторонние плагины (`Assets/ExternalAssets`, не редактируем)
- **DamageNumbersPro** — цифры урона. Только через префаб с `enablePooling` (`Content/Prefabs/Effects/DamageNumber`), спавн `prefab.Spawn(...)`, пул прогревается `PrewarmPool()`. Свои настройки — в копии префаба в Content, оригиналы плагина не трогаем.
- **DOTween** — все программные анимации. Твины привязываем к объекту `SetLink(gameObject)`, чтобы они умирали вместе с ним. Ёмкость задаёт `TweenSetup` в `Managers`.

## Навигация (AI Navigation)
- Враги ходят через `NavMeshAgent` (обёртка `EnemyMovement`), сами `transform` не двигают — так они не входят друг в друга и обходят препятствия.
- NavMesh запекается компонентом `NavMeshSurface` на `Environment/NavMesh` (только слой Default, физ. коллайдеры), данные — `Content/Scenes/Game_NavMesh.asset`. Поменяли землю — перезапечь.
- Кладовая и постройки не запекаются, а вырезают навмеш в рантайме через `NavMeshObstacle` (Carve).
- Перед анимациями, которые двигают врага (смерть), агент отключается: `EnemyMovement.Disable()`.

## Обновление врагов
- У врагов нет своего `Update`. Вся покадровая логика — в `EnemyBase.ManagedUpdate(dt)`, её вызывает `EnemyManager` (в `Managers`) в одном цикле.
- `EnemyManager` — единый список живых врагов: регистрация при спавне, удаление при смерти, событие `Removed`. Нужен список врагов — берём его отсюда, а не `FindObjectsOfType`.
- Новые покадровые компоненты врагов тоже вешаем на этот цикл, а не через `Update`.

## Строительство
- Участки `BuildPad` (префаб в `Content/Prefabs/Buildings`) — универсальные: список разрешённых построек задаётся полем `options` (конфиги `BuildingConfig`).
- `BuildingSystem` следит, на каком участке стоит повар (только днём), и сообщает `ActivePadChanged`. `BuildMenu` (Canvas) показывает выбор/улучшение над участком. Оплата разовая, через `Wallet.TrySpend`.
- Новая постройка = конфиг-наследник `BuildingConfig` + компонент-наследник `Building` + префаб. Описания уровней — в `levelDescriptions` конфига.

## Модели и анимации персонажей
- Исходники моделей — `ArtSource/*.blend` (повар: `Chef_Source.blend`, текст `chef_export.py` внутри — повторный экспорт; крыса: `Rat_Source.blend` + `ArtSource/rat_build.py` — модель, риг и анимации строятся скриптом).
- Экспорт в `Assets/Content/Models/<Имя>/`: один материал, текстура-палитра (без UV-развёртки), анимации в том же FBX.
- Массовые враги: ≤ ~400 треугольников, ≤ 12 костей, 2 кости на вершину, `Optimize Game Objects`, Animator `CullUpdateTransforms`, материал с GPU Instancing.
- Анимация врагов — `EnemyAnimator` без своего Update: его вызывает `EnemyBase.ManagedUpdate` (Speed, Attack, Dead).

## Локация и волны
- Старт: на сцене только участок `BuildPad_Pantry` (продуктовый склад, бесплатно). Остальные участки закрыты (`BuildPad.requires`) и открываются после постройки склада. Кнопка волны появляется только когда склад построен (`WaveController.CanStartWave`).
- Склад — постройка `Pantry` (`PantryConfig`); после постройки регистрируется в `GameContext.SetBase` (событие `BaseChanged`).
- Враги выходят из зон `SpawnZone` (Environment/SpawnZones), список зон — в `WaveSpawner.zones`; волна с N направлениями берёт первые N зон.
- Путь атаки днём рисует `Indicators/AttackPathView` (стрелки по навмешу от каждой зоны до склада), зону отмечает `SpawnZoneView`.
