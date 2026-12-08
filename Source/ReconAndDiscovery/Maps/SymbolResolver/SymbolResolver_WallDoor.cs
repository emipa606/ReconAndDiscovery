using RimWorld;
using RimWorld.BaseGen;
using Verse;

namespace ReconAndDiscovery.Maps.SymbolResolver;

public class SymbolResolver_WallDoor : RimWorld.BaseGen.SymbolResolver
{
    public override void Resolve(ResolveParams rp)
    {
        if (rp.rect is { Width: > 1, Height: > 1 })
        {
            return;
        }

        rp.wallStuff ??= BaseGenUtility.RandomCheapWallStuff(Faction.OfPlayer);

        var randomCell = rp.rect.RandomCell;
        TryPlaceDoor(randomCell);
    }

    private static void TryPlaceDoor(IntVec3 loc)
    {
        MapGenUtility.PushDoor(loc);
    }
}