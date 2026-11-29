using POECraftMaster.Operations;
using POECraftMaster.Lua;
using System.Drawing;

namespace POECraftMaster.Crafting;

public sealed class CraftRunner : IDisposable
{
    private readonly object _gate = new();
    private CancellationTokenSource? _cancellation;
    private Thread? _thread;
    private CraftProgress _progress = new();
    public CraftProgress Progress => Volatile.Read(ref _progress);

    internal void Start(CraftOptions options, IntPtr gameWindow, Rectangle bounds, string? luaSource = null, LuaBindings? bindings = null)
    {
        string? error = options.Validate();
        if (error != null) throw new ArgumentException(error);
        lock (_gate)
        {
            if (_thread?.IsAlive == true) throw new InvalidOperationException("制作任务正在运行。");
            _cancellation?.Dispose();
            _cancellation = new CancellationTokenSource();
            global::System.Threading.CancellationToken token = _cancellation.Token;
            _progress = new CraftProgress(true, "1 秒后开始；F12 或托盘菜单停止", Total: options.SelectedSlots.Distinct().Count());
            _thread = new Thread(() =>
            {
                try
                {
                    global::POECraftMaster.Crafting.GameAutomation game = new GameAutomation(gameWindow, bounds);
                    if (luaSource == null)
                        Execute(options, game, token, progress => Volatile.Write(ref _progress, progress));
                    else
                    {
                        LuaStrategyRuntime.Instance.Execute(luaSource,
                            AtomicOperationManager.Instance.Create(game, options, token), token, options.SelectedSlots[0], bindings);
                        Volatile.Write(ref _progress, Progress with { Running = false, Message = "Lua 方案执行完成" });
                    }
                }
                catch (OperationCanceledException e)
                {
                    Volatile.Write(ref _progress, Progress with
                    {
                        Running = false,
                        Message = token.IsCancellationRequested ? "任务已停止" : e.Message
                    });
                }
                catch (Exception e)
                {
                    Volatile.Write(ref _progress, Progress with { Running = false, Message = $"已停止：{e.Message}" });
                }
            })
            { IsBackground = true, Name = "POE crafting" };
            // Clipboard access must run on an STA thread, independent of ImGui's render thread.
            _thread.SetApartmentState(ApartmentState.STA);
            _thread.Start();
        }
    }

    public static void Execute(CraftOptions options, IGameAutomation game, CancellationToken token,
        Action<CraftProgress> report)
    {
        string? error = options.Validate();
        if (error != null) throw new ArgumentException(error);
        int[] slots = options.SelectedSlots.Distinct().Order().ToArray();
        global::POECraftMaster.Operations.AtomicOperations operations = AtomicOperationManager.Instance.Create(game, options, token);
        int completed = 0, attempts = 0;
        global::System.Collections.Generic.List<int> rejectedSlots = new List<int>();
        // Publish fresh snapshots so cancellation/error handlers retain all detected rejections.
        void Publish(CraftProgress progress) => report(progress with { RejectedSlots = rejectedSlots.ToArray() });
        string lastText = "";
        operations.Wait(1000);
        Publish(new(true, "请拖动框选通货仓库区域；Esc / F12 取消", Total: slots.Length));
        operations.SelectCurrencyStash();
        foreach (int slot in slots)
        {
            RelativePoint point = options.SlotPoint(slot);
            // Verify fresh item text before spending currency, and skip already matching items.
            string text = operations.ReadItem(slot);
            for (int attempt = 0; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                if (options.Mode == CraftMode.Alteration && !operations.IsMagic(text))
                {
                    rejectedSlots.Add(slot);
                    Publish(new(true, $"格子 {slot + 1} 不是魔法物品，已跳过", completed,
                        slots.Length, attempts, slot, text));
                    break;
                }
                if (options.Mode == CraftMode.Alteration && operations.CountMatchingAffixes(text, options.Affixes) >= options.RequiredMatches)
                    break;
                if (options.Mode == CraftMode.ScouringAndChance && attempt >= options.MaxAttempts) break;
                if (attempt >= options.MaxAttempts)
                    throw new InvalidOperationException($"格子 {slot + 1} 已达到次数上限，未匹配词缀。");
                if (options.Mode == CraftMode.ScouringAndChance)
                {
                    string rarity = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                        .FirstOrDefault(line => line.Replace(" ", "").StartsWith("Rarity:", StringComparison.OrdinalIgnoreCase)
                            || line.Replace(" ", "").StartsWith("稀有度", StringComparison.Ordinal)) ?? "";
                    if (rarity.Contains("Unique", StringComparison.OrdinalIgnoreCase)
                        || rarity.Contains("传奇", StringComparison.Ordinal) || rarity.Contains("傳奇", StringComparison.Ordinal)) break;
                }
                Publish(new(true, "制作中；F12 或托盘菜单停止", completed, slots.Length, attempts, slot, text));
                if (options.Mode == CraftMode.Alteration)
                {
                    operations.UseAlteration(slot);
                    if (options.UseAugmentation)
                        operations.UseAugmentation(slot);
                }
                else
                {
                    game.UseCurrency(options.OrbofScouring, point, options.IntervalMs, token);
                    game.UseCurrency(options.OrbofChance,
                        point, options.IntervalMs, token);
                }
                attempts++;
                text = operations.ReadItem(slot);
                Publish(new(true, "已读取装备信息", completed, slots.Length, attempts, slot, text));
            }
            completed++;
            lastText = text;
            Publish(new(true, rejectedSlots.Contains(slot) ? "非魔法物品已跳过" : "当前物品已完成",
                completed, slots.Length, attempts, slot, text));
        }
        Publish(new(false, $"全部任务已完成，跳过 {rejectedSlots.Count} 个非魔法格子",
            completed, slots.Length, attempts, ItemText: lastText));
    }

    public void Stop()
    {
        lock (_gate) _cancellation?.Cancel();
    }

    public void Dispose()
    {
        Stop();
        _thread?.Join();
        _cancellation?.Dispose();
    }
}
