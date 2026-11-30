using POECraftMaster.Operations;
using POECraftMaster.Crafting;
using MoonSharp.Interpreter;
using POECraftMaster.Singleton;

namespace POECraftMaster.Lua;

internal sealed class LuaStrategyRuntime : Singleton<LuaStrategyRuntime>
{
    public void Execute(string source, AtomicOperations operations, CancellationToken token, int? selectedSlot = null,
        LuaBindings? bindings = null)
    {
        token.ThrowIfCancellationRequested();
        Script script = new Script(CoreModules.Preset_HardSandbox);
        Table api = new Table(script);
        bindings?.Bind(api);
        if (selectedSlot.HasValue)
            api["selected_slot"] = selectedSlot.Value;
        api["wait"] = (Action<int>)operations.Wait;
        api["select_currency_stash"] = (Action)operations.SelectCurrencyStash;
        api["read_item"] = (Func<int, string>)operations.ReadItem;
        api["is_rarity"] = (Func<string, string, bool>)((rarity, itemText) =>
            operations.IsRarity(Enum.Parse<ItemRarity>(rarity, true), itemText));
        api["get_rarity"] = (Func<string, string>)(itemText => operations.GetRarity(itemText).ToString());
        api["count_matching_affixes"] = (Func<string, string, int>)operations.CountMatchingAffixes;
        api["use_alteration"] = (Action<int>)operations.UseAlteration;
        api["use_currency"] = (Action<string, int>)operations.UseCurrency;
        api["use_augmentation"] = (Action<int>)operations.UseAugmentation;
        api["check_cancellation"] = (Action)operations.CheckCancellation;
        script.Globals["poe"] = api;

        try
        {
            Coroutine coroutine = script.CreateCoroutine(script.LoadString(source)).Coroutine;
            coroutine.AutoYieldCounter = 1000;
            bool entryStarted = false;
            do
            {
                token.ThrowIfCancellationRequested();
                DynValue result = coroutine.Resume();
                if (!entryStarted && coroutine.State == CoroutineState.Dead && result.Type == DataType.Function)
                {
                    entryStarted = true;
                    coroutine = script.CreateCoroutine(result).Coroutine;
                    coroutine.AutoYieldCounter = 1000;
                }
            } while (coroutine.State != CoroutineState.Dead);
        }
        catch (InterpreterException exception)
        {
            token.ThrowIfCancellationRequested();
            throw new InvalidOperationException($"Lua 方案执行失败：{exception.DecoratedMessage}", exception);
        }
    }

    public LuaBindings LoadBindings(string source)
    {
        Script script = new Script(CoreModules.Preset_HardSandbox);
        LuaBindings bindings = new LuaBindings();
        Table api = new Table(script);
        bindings.Bind(api);
        script.Globals["poe"] = api;
        Coroutine coroutine = script.CreateCoroutine(script.LoadString(source)).Coroutine;
        coroutine.AutoYieldCounter = 10000;
        coroutine.Resume();
        if (coroutine.State != CoroutineState.Dead)
            throw new InvalidOperationException("Lua 控件声明超过指令限制。");
        return bindings;
    }
}
