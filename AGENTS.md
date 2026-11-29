# POECraftMaster

## C# 代码组织

- 已通过 `using` 引入或可由当前命名空间直接解析的类型，使用简短类型名，避免重复书写完整命名空间及 `global::`。存在同名歧义时使用明确的别名或必要的限定名。

- 每个源文件仅实现一个类型，类、记录、结构和接口分别放入独立文件。嵌套类型通过外层 partial 类型放入独立文件，保留原有访问范围。
- 所有变量使用显式类型，禁止使用 `var`，包含 foreach、using、out 和解构声明。

- 当前 Lua API、参数及示例统一记录在 `Docs/LuaAPI.md`。修改或新增 Lua 绑定、操作时同步维护该文档。

## 词缀模块

- `Lua/Bindings/LuaBindings_Affixes.cs` 提供 `local affixes = poe.bind_affixes` 属性绑定。声明后在 Lua 页显示共用的方案筛选、应用、保存、删除及目标词缀编辑区域。执行时通过 `affixes.target_affixes` 读取目标词缀字符串快照，可传给 `poe.count_matching_affixes`。示例为 `Configs/lua/affixes-example.lua`，游戏操作放在返回函数内。

- 词缀方案和目标词缀界面集中在 `Modules/Affixes/AffixManager.cs`，通过继承 `Singleton<AffixManager>` 的 `AffixManager.Instance` 使用。制作页调用 `RenderTarget()` 和 `RenderProfiles()`，执行参数读取 `TargetAffixes`。
- 方案读写复用配置管理器的 Profiles，选择文件后使用当前方案集合。应用方案只修改目标词缀，保存更新目标词缀并保留已有方案的其他字段。新方案使用原有文件格式的默认参数，以兼容历史配置。
- 匹配条数、增幅开关、操作间隔、每格次数上限继续由制作页管理，应用词缀方案时不会改动它们及背包选择。

## 背包模块

- `Modules/Bag/BagManager_View.cs` 负责公共背包选择界面。覆盖层初始化时调用 `InitializeImages` 加载 Grid 和 GridSelected 美术资源；制作页和 Lua 绑定统一调用 `RenderSelection(id, rejectedSlots)`，共用选择状态并保留制作跳过标记。

- `Lua/Bindings/LuaBindings_Bag.cs` 提供属性 `poe.bind_bag`。顶层声明后 Lua 页显示 12×5 多选背包。执行时所选格子形成任务和绑定快照，Lua 通过 `bag.selected_slots` 遍历零基格号，`bag.columns`、`bag.rows` 获取布局。示例为 `Configs/lua/bag-example.lua`。

- 背包通用逻辑位于根目录 `Modules/Bag/`，命名空间为 `POECraftMaster.Modules.Bag`。`BagManager : Singleton<BagManager>` 是统一入口。
- 通过 `BagManager.Instance` 完成格子校验、行列转编号、编号转相对坐标、选择集合提取及应用。背包为 12 列 5 行，零基编号按列排列。制作、Lua 和配置校验均复用此入口。
- 背包布局由模块维护，坐标值由配置模块提供。所有界面共用 BagManager 中的背包选择状态，通过 SelectedSlots 获取独立快照。执行任务及 Lua 绑定快照固定本次选择，避免界面修改影响运行。

## Lua 运行时与原子操作（临时拆分示例）


- Lua 专属代码统一放在 `POECraftMaster/Lua/`，命名空间为 `POECraftMaster.Lua`。运行时、GUI 绑定和方案界面分别位于 `LuaStrategyRuntime.cs`、`Bindings/LuaBindings.cs`、`LuaStrategyPanel.cs`。通用制作原子操作继续位于 `AtomicOperations/AtomicOperationManager.cs`。

- 动态 GUI 示例为 `Configs/lua/gui-example.lua`。`poe.binding_slider(label, min, max, default)` 注册整数滑块，后三个参数可省略，默认为 1、10、最小值。标签是控件的唯一键。
- 含绑定控件的脚本顶层只声明控件并返回执行函数。选择文件时执行声明阶段，点击执行时重新声明并使用 GUI 值快照，再调用返回的函数。游戏操作应写在返回函数内。运行期间编辑的控件值用于下次执行。选择文件会重新加载内容并重置控件。

- `LuaStrategyRuntime.Instance.Execute(source, operations, token)` 使用 MoonSharp 2.0.0 执行脚本。每次创建独立沙箱，通过显式的 `poe` 表绑定原子操作。运行器 `CraftRunner.Start(..., luaSource)` 可传入脚本文本，在现有 STA 制作线程执行，使用既有停止和错误反馈流程。
- Lua 方法使用 snake_case，分别为 `poe.wait(ms)`、`poe.select_currency_stash()`、`poe.read_item(slot)`、`poe.is_magic(text)`、`poe.count_matching_affixes(text, rules)`、`poe.use_alteration(slot)`、`poe.use_augmentation(slot)` 和 `poe.check_cancellation()`，使用点号调用。脚本顶层直接编写流程。
- 运行时每 1000 条指令让出执行权检查取消，可停止普通 Lua 无限循环。原子操作继续使用执行令牌。「Lua 方案」页列出配置目录下 `lua/*.lua`，通过制作线程执行所选文件。`poe.selected_slot` 是界面选中格子的零基编号。临时示例为 `Configs/lua/alteration-example.lua`，发布包附带该目录。

- `AtomicOperations/AtomicOperationManager.cs` 是原子操作入口，继承 `Singleton<T>`。通过 `AtomicOperationManager.Instance.Create(game, options, token)` 为每次执行创建独立的 `AtomicOperations`，执行实例包含本次游戏适配器、坐标参数和取消令牌。
- 后续 Lua API 在原子模块添加，并在运行时显式绑定单元方法，使用本次执行的实例。
- 原子方法包括 `Wait(ms)`、`SelectCurrencyStash()`、`ReadItem(slot)`、`IsMagic(text)`、`CountMatchingAffixes(text, rules)`、`UseAlteration(slot)`、`UseAugmentation(slot)` 和 `CheckCancellation()`。slot 使用现有零基编号 0～59，必须在本次选中的格子内，编号为列索引乘 5 加行索引。rules 使用每行一条的词缀文本。
- 修改游戏状态的操作复用 `IGameAutomation`，保留焦点检查、停止请求、间隔和剪贴板行为。读取返回新的装备文本，稀有度和词缀判断由调用者显式传入文本。
- `CraftRunner.Execute` 中的「改造 + 增幅」作为临时示例已调用这些方法。流程为选择仓库、逐格读取、跳过非魔法、检查目标词缀、检查次数上限、改造、按开关增幅、重新读取并循环。次数和进度仍由执行器管理。保持现有每轮改造后直接按开关增幅的行为，具体原子边界及策略后续由人工整合。

## 单例

- 所有的单例类都需要继承于 `Singleton<T>`，基类位于 `POECraftMaster/Singleton/Singleton.cs`。
- 通过基类提供的 `Instance` 访问，调用方统一使用该属性获取实例。单例类型提供基类所需的无参构造函数。

## POE API

- 应用内所有 POE API 接口统一在 `POECraftMaster/PoeApiClient.cs` 中实现，通过 `PoeApiClient.Instance` 调用。
- 后续接入角色、背包、市集等接口时，在该类中处理请求、认证和响应解析。界面和制作模块调用客户端方法。

## 应用配置

- 配置源码模块统一位于仓库根目录 `Modules/Configs/`，命名空间为 `POECraftMaster.Modules.Configs`，由应用项目显式编译。模块包含 `ConfigurationManager`、`AccountConfig`、`HotkeySettings`、`CoordinateConfig` 和 `CraftProfileStore`。
- 配置生命周期、默认路径和读写入口集中在继承 `Singleton<ConfigurationManager>` 的管理器中，通过 `ConfigurationManager.Instance` 访问。设置面板负责界面和用户输入，全局快捷键注册由 `OverlayHotkey` 处理。新增配置类型和持久化逻辑放入该模块。

- 应用入口在创建覆盖层和托盘前初始化 `ConfigurationManager.Instance`。默认配置放在 `POECraftMaster.sln` 同级的 `Configs/`。独立发布时使用可执行文件旁的 `Configs/`。
- 使用管理器持有的配置实例。设置页和制作页共用 `Profiles`，使导入的词缀方案立即可用。新配置应在管理器中登记路径、启动加载和持久化方式。
- `account.json` 首次运行时创建，含 `AccountName` 和 `Cookie`。账号设置通过管理器读取和保存用户选中的文件。Cookie 是敏感凭据，避免在日志、测试样本或提交中记录真实值。
- `hotkey.json` 缺失时使用默认快捷键。托盘线程先注册新的全局快捷键，再调用管理器持久化。保存失败时保留原注册。
- `coordinates.json` 启动时加载并校验，缺失或无效时显示加载错误并阻止制作。可在设置中选择有效文件立即切换。示例位于 `examples/coordinates.json`，实际坐标需要按游戏界面校准。
- `craft-profiles.json` 缺失时使用空方案集合，保存或导入方案时写入文件。各配置类型维护自身的 JSON 格式和校验，默认路径及初始化由管理器统一负责。

- 单元操作代码统一放在 "POECraftMaster/AtomicOperations/" 文件夹，命名空间为 "POECraftMaster.Operations"。管理器和执行实例分别位于同名文件。

- Lua GUI 绑定使用 Lua/Bindings 下的 LuaBindings partial 类。每种绑定独立为 LuaBindings_<Name>.cs，例如 LuaBindings_Slider.cs。公共入口文件负责统一注册、渲染和快照，各绑定文件负责自身的控件状态与实现。

- 配置绑定按类型拆分为 LuaBindings_Configs_<Type>.cs。Lua 声明 poe.bind_config_hotkey、poe.bind_config_account、poe.bind_config_coordinates、poe.bind_config_affixes，分别显示热键、账号、坐标、词缀界面。均为属性访问，顶层声明并返回执行函数。坐标对象提供 coordinates_path，词缀对象提供 profiles_path（执行时读取当前路径）。公共文件只负责注册分派和复制绑定状态。
