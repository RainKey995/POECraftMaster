# Lua API

本文对应当前项目的 MoonSharp 2.0.0 运行时及 poe 绑定。

## 文件和执行入口

脚本放在配置目录下的 lua 文件夹。开发时为根目录 Configs/lua，发布后为可执行文件旁的 Configs/lua。在「Lua 方案」页选择文件、填写界面参数，然后点击「执行 Lua 方案」。

包含界面绑定的脚本在顶层声明控件，并返回执行函数。选择文件或点击「刷新 Lua 文件」时，程序加载声明并构建界面。点击执行后，程序使用当前控件值和背包选择的快照重新加载脚本，再调用返回的函数。游戏操作放在该函数内。

```lua
local number = poe.bind_slider("匹配条数", 1, 2, 1)
local bag = poe.bind_bag
local affixes = poe.bind_affixes

return function()
    assert(affixes.target_affixes ~= "", "请先填写目标词缀")
    poe.wait(1000)
    for _, slot in ipairs(bag.selected_slots) do
        local item = poe.read_item(slot)
        local count = poe.count_matching_affixes(item, affixes.target_affixes)
        if count >= number then
            -- 当前装备已达到目标，可执行后续分支。
        end
    end
end
```

所有 poe 方法使用点号调用。绑定属性使用直接访问。

## GUI 绑定

| Lua 写法 | 界面及返回值 |
| --- | --- |
| poe.bind_slider(label, min, max, default) | 整数滑块，返回执行时的数值。后三项可省略，依次默认为 1、10、最小值 |
| poe.bind_radioButton(label, default) | 单选按钮，同一脚本内互斥，返回执行时选中状态的布尔值；default 默认为 false |
| poe.bind_checkbox(label, default) | 独立复选框，各选项互不影响，返回执行时选中状态的布尔值；default 默认为 false |
| poe.bind_bag | 背包多选界面，返回含 selected_slots、columns、rows 的表 |
| poe.bind_affixes | 词缀方案筛选、应用、保存、删除和目标词缀编辑，返回含 target_affixes 的表 |
| poe.bind_config_hotkey | 快捷键配置界面，返回空表 |
| poe.bind_config_account | 账号配置及角色选择界面，返回空表 |
| poe.bind_config_coordinates | 坐标文件选择及另存为界面，返回含 coordinates_path 的表 |
| poe.bind_config_affixes | 词缀 JSON 文件选择及另存为界面，返回含 profiles_path 的表 |

滑块标签是唯一键。范围和默认值必须为整数，最小值不能超过最大值，默认值必须位于范围内。当前方法名是 bind_slider。

背包界面与制作页共享选择，词缀界面与制作页共享目标词缀。执行中修改控件用于下一次任务。坐标和词缀配置路径在执行加载脚本时读取。返回的路径字符串用于了解当前选择，文件读取由应用配置模块负责。

```lua
local hotkey = poe.bind_config_hotkey
local account = poe.bind_config_account
local coordinates = poe.bind_config_coordinates
local profiles = poe.bind_config_affixes

return function()
    assert(coordinates.coordinates_path ~= "")
    assert(profiles.profiles_path ~= "")
end
```

## 背包编号

背包为 12 列、5 行。Lua 格号是 0～59，按列排列，计算方式为「零基列号 × 5 + 零基行号」。第一列是 0～4，第二列是 5～9。

bag.selected_slots 是 Lua 数组，数组索引从 1 开始，其中保存的格号从 0 开始。用 ipairs 遍历即可。

poe.selected_slot 是本次任务第一个所选格号。未声明背包绑定时，任务使用界面单格输入的格子。读取或使用通货的目标必须属于本次任务选中的格子。

## 单元操作

| 方法 | 参数、返回值及行为 |
| --- | --- |
| poe.wait(ms) | 等待非负整数毫秒，期间检查停止及游戏状态 |
| poe.select_currency_stash() | 打开通货仓库区域选择，用户拖动框选后继续 |
| poe.read_item(slot) | 读取目标格装备，返回新复制的装备文本字符串 |
| poe.is_rarity(rarity, itemText) | 根据装备文本判断指定稀有度，返回布尔值。rarity 为字符串：Normal（普通）、Magic（魔法）、Rare（稀有）、Unique（传奇）、Unknow（返回 false），不区分大小写 |
| poe.get_rarity(itemText) | 解析中文或英文稀有度行，返回字符串 Normal、Magic、Rare、Unique；无法识别或缺少稀有度时返回 Unknow。结果可直接传给 poe.is_rarity |
| poe.count_matching_affixes(text, rules) | 返回命中的规则数量。rules 为每行一条的字符串，去重后逐条做区分大小写的包含匹配 |
| poe.use_currency(currency, slot) | 使用指定坐标的一次通货；currency 为 CraftOptions 中的坐标属性名（区分大小写），如 "OrbofAlteration"、"OrbofAugmentation"、"ChaosOrb"。使用本次执行的坐标快照和操作间隔，slot 必须属于本次选中格子；未知名称或无效坐标会报错 |
| poe.use_alteration(slot) | 已弃用，请使用 poe.use_currency("OrbofAlteration", slot) |
| poe.use_augmentation(slot) | 已弃用，请使用 poe.use_currency("OrbofAugmentation", slot) |
| poe.check_cancellation() | 检查停止请求，停止时终止脚本 |

使用通货前需要打开游戏背包、通货仓库，并调用 select_currency_stash 完成区域选择。读取装备和使用通货会操作系统鼠标、键盘或剪贴板，执行期间需要保持游戏前台。游戏失焦、窗口变化和读取失败等错误会停止任务。

## 改造与增幅示例

此示例会消耗通货。先编辑或应用目标词缀，再选择目标装备格。每轮改造后使用增幅石，重新读取并检查结果，每件装备最多执行 1000 轮。

```lua
local bag = poe.bind_bag
local affixes = poe.bind_affixes
local required = poe.bind_slider("匹配条数", 1, 2, 1)

return function()
    assert(affixes.target_affixes ~= "", "请先填写目标词缀")
    poe.wait(1000)
    poe.select_currency_stash()

    for _, slot in ipairs(bag.selected_slots) do
        for attempt = 0, 1000 do
            local item = poe.read_item(slot)
            if not poe.is_rarity("Magic", item) then
                break
            end
            if poe.count_matching_affixes(item, affixes.target_affixes) >= required then
                break
            end
            if attempt == 1000 then
                error("当前装备已达到次数上限")
            end
            poe.use_currency("OrbofAlteration", slot)
            poe.use_currency("OrbofAugmentation", slot)
        end
    end
end
```

## 停止及错误

点击停止按钮、托盘停止菜单或使用覆盖层快捷键可停止任务。游戏操作还会检查 F12。运行时每 1000 条指令让出执行权检查取消令牌，普通 Lua 无限循环也可以响应停止按钮。

Lua 可使用 assert 和 error 主动报错，错误会显示在任务状态中。声明阶段有指令限制，顶层只进行短小的控件声明和数据初始化。沙箱开放的标准库由 CoreModules.Preset_HardSandbox 决定，扩展功能通过当前文档中的 poe 接口调用。

## 实现位置

- POECraftMaster/Lua/LuaStrategyRuntime.cs 负责执行及单元操作绑定。
- POECraftMaster/Lua/Bindings/LuaBindings.cs 统一处理注册、绘制和快照。
- LuaBindings_<Name>.cs 分别实现各绑定类型。
- POECraftMaster/AtomicOperations/AtomicOperations.cs 实现游戏单元操作。
- Modules/Bag、Modules/Affixes、Modules/Configs 提供共享模块。

## 单选按钮

`poe.bind_radioButton(label, default)` 渲染一个单选按钮，返回执行快照中的布尔值。default 可省略，默认为 false；label 为非空唯一键。同一脚本的所有此类按钮互斥，最多一个默认值为 true。允许初始均未选中，点击后保持一个选中项。

与滑块相同，在脚本顶层声明按钮并返回执行函数；运行期间修改界面用于下次执行。示例见 `Configs/lua/radio-button-example.lua`：

```lua
local first = poe.bind_radioButton("方案一", true)
local second = poe.bind_radioButton("方案二")
return function()
    if first then
        poe.wait(100)
    elseif second then
        poe.wait(200)
    end
end
```

## 独立复选框

`poe.bind_checkbox(label, default)` 渲染独立复选框，返回执行时选中状态的布尔值。default 可省略或为 nil，默认为 false；显式默认值必须为布尔值。label 是非空唯一键，同名声明复用一个控件。各复选框互不影响，可同时选中，也可全部取消。

在脚本顶层声明并返回执行函数，执行时读取 GUI 快照；运行期间修改用于下次执行。示例见 `Configs/lua/checkbox-example.lua`：

```lua
local first = poe.bind_checkbox("选项一", true)
local second = poe.bind_checkbox("选项二")
return function()
    if first then
        poe.wait(100)
    end
    if second then
        poe.wait(200)
    end
end
```
