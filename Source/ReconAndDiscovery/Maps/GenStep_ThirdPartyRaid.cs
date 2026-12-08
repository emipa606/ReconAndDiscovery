using RimWorld.BaseGen;
using Verse;

namespace ReconAndDiscovery.Maps;

public class GenStep_ThirdPartyRaid : GenStep
{
    public override int SeedPart => 341541510;

    public override void Generate(Map map, GenStepParams parms)
    {
        if (!map.TileInfo.WaterCovered)
        {
            BaseGen.Generate();
        }
    }
}