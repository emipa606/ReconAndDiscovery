using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace ReconAndDiscovery;

public class JobDriver_TakeBodyToOsirisCasket : JobDriver
{
    private const TargetIndex CorpseIndex = TargetIndex.A;

    private const TargetIndex GraveIndex = TargetIndex.B;

    public JobDriver_TakeBodyToOsirisCasket()
    {
        rotateToFace = GraveIndex;
    }

    private Corpse Corpse => (Corpse)pawn.CurJob.GetTarget(CorpseIndex).Thing;

    private Building_CryptosleepCasket Casket =>
        (Building_CryptosleepCasket)pawn.CurJob.GetTarget(GraveIndex).Thing;

    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Reserve.Reserve(CorpseIndex);
        yield return Toils_Reserve.Reserve(GraveIndex);
        yield return Toils_Goto.GotoThing(CorpseIndex, PathEndMode.ClosestTouch);
        yield return Toils_Haul.StartCarryThing(CorpseIndex);
        yield return Toils_Haul.CarryHauledThingToCell(GraveIndex);
        yield return Toils_Haul.DepositHauledThingInContainer(GraveIndex, CorpseIndex);
        yield return Toils_Reserve.Release(CorpseIndex);
        yield return Toils_Reserve.Release(GraveIndex);
    }
}