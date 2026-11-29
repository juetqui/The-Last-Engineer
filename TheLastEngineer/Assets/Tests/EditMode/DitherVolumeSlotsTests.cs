using System;
using NUnit.Framework;

public class DitherVolumeSlotsTests
{
    private const float Tolerance = 1e-5f;
    private const float HalfStep = 0.5f;
    private const float FullStep = 1f;

    private static DitherVolumeSlots SlotsWithRequested(params int[] volumeIds)
    {
        var slots = new DitherVolumeSlots();
        slots.BeginFrame();
        foreach (var id in volumeIds) slots.Request(id);
        return slots;
    }

    [Test]
    public void Request_FreeSlot_AssignsVolume()
    {
        var slots = SlotsWithRequested(7);

        Assert.AreEqual(7, slots.OwnerAt(0));
        Assert.IsTrue(slots.IsDithering(7));
    }

    [Test]
    public void IsDithering_NeverRequested_ReturnsFalse()
    {
        var slots = new DitherVolumeSlots();

        Assert.IsFalse(slots.IsDithering(7));
    }

    [Test]
    public void Request_SameVolumeTwice_KeepsOneSlot()
    {
        var slots = SlotsWithRequested(7, 7);

        Assert.AreEqual(7, slots.OwnerAt(0));
        Assert.AreEqual(DitherVolumeSlots.NoOwner, slots.OwnerAt(1));
    }

    [Test]
    public void Request_AllSlotsTaken_ReturnsFalse()
    {
        var slots = SlotsWithRequested(1, 2, 3, 4);

        Assert.IsFalse(slots.Request(5));
        Assert.IsFalse(slots.IsDithering(5));
    }

    [Test]
    public void Request_ReservedId_Throws()
    {
        var slots = new DitherVolumeSlots();

        Assert.Throws<ArgumentOutOfRangeException>(() => slots.Request(DitherVolumeSlots.NoOwner));
    }

    [Test]
    public void Advance_Requested_ProgressGrowsAndStopsAtOne()
    {
        var slots = SlotsWithRequested(7);

        slots.Advance(HalfStep);
        Assert.AreEqual(HalfStep, slots.ProgressAt(0), Tolerance);

        slots.Advance(FullStep);
        Assert.AreEqual(1f, slots.ProgressAt(0), Tolerance);
    }

    [Test]
    public void Advance_NoLongerRequested_FadesOutBeforeFreeing()
    {
        var slots = SlotsWithRequested(7);
        slots.Advance(FullStep);

        slots.BeginFrame();
        slots.Advance(HalfStep);

        Assert.AreEqual(7, slots.OwnerAt(0));
        Assert.AreEqual(HalfStep, slots.ProgressAt(0), Tolerance);
    }

    [Test]
    public void Advance_FadedOut_FreesSlotForAnotherVolume()
    {
        var slots = SlotsWithRequested(1, 2, 3, 4);
        slots.Advance(FullStep);

        slots.BeginFrame();
        slots.Request(2);
        slots.Request(3);
        slots.Request(4);
        slots.Advance(FullStep);

        Assert.IsFalse(slots.IsDithering(1));
        Assert.IsTrue(slots.Request(5));
    }

    [Test]
    public void Request_WhileFadingOut_ReversesWithoutRestarting()
    {
        var slots = SlotsWithRequested(7);
        slots.Advance(FullStep);
        slots.BeginFrame();
        slots.Advance(HalfStep);

        slots.BeginFrame();
        slots.Request(7);

        Assert.AreEqual(HalfStep, slots.ProgressAt(0), Tolerance);
    }

    [Test]
    public void Advance_NegativeStep_Throws()
    {
        var slots = new DitherVolumeSlots();

        Assert.Throws<ArgumentOutOfRangeException>(() => slots.Advance(-HalfStep));
    }
}
