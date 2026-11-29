using POECraftMaster.Crafting;
using POECraftMaster.Singleton;

namespace POECraftMaster.Operations;

/// <summary>Creates an isolated API object for each strategy execution.</summary>
internal sealed class AtomicOperationManager : Singleton<AtomicOperationManager>
{
    public AtomicOperations Create(IGameAutomation game, CraftOptions options, CancellationToken token)
        => new(game, options, token);
}

