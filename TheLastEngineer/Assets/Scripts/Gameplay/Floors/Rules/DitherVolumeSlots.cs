using System;

/// <summary>
/// Assigns dither volumes to the fixed shader slots and moves each slot's transition progress.
/// Each frame: <see cref="BeginFrame"/>, one <see cref="Request"/> per volume that should dither, then
/// <see cref="Advance"/>. A requested slot moves toward 1, an unrequested one toward 0 and is freed when
/// it gets there, so a volume that stops dithering (or goes away) fades out instead of popping.
/// </summary>
public sealed class DitherVolumeSlots
{
    /// <summary>The shader packs one fade per slot into a float4, so there are at most 4 slots.</summary>
    public const int SlotCount = 4;

    public const int NoOwner = -1;

    private readonly int[] _owners = new int[SlotCount];
    private readonly float[] _progress = new float[SlotCount];
    private readonly bool[] _requested = new bool[SlotCount];

    public DitherVolumeSlots()
    {
        for (var slot = 0; slot < SlotCount; slot++) _owners[slot] = NoOwner;
    }

    /// <summary>Volume id holding the slot, or <see cref="NoOwner"/>.</summary>
    public int OwnerAt(int slot) => _owners[slot];

    /// <summary>Transition progress of the slot, 0 (not dithering) to 1 (fully dithering).</summary>
    public float ProgressAt(int slot) => _progress[slot];

    public bool IsDithering(int volumeId) => SlotOf(volumeId) != NoOwner;

    public void BeginFrame()
    {
        Array.Clear(_requested, 0, SlotCount);
    }

    /// <summary>
    /// Marks the volume as wanting to dither this frame. Returns false when every slot is taken by
    /// other volumes; the volume waits until one frees up.
    /// </summary>
    public bool Request(int volumeId)
    {
        if (volumeId == NoOwner)
            throw new ArgumentOutOfRangeException(nameof(volumeId), volumeId, "Reserved for empty slots.");

        var slot = SlotOf(volumeId);
        if (slot == NoOwner)
        {
            slot = FreeSlot();
            if (slot == NoOwner) return false;

            _owners[slot] = volumeId;
            _progress[slot] = 0f;
        }

        _requested[slot] = true;
        return true;
    }

    /// <summary>Moves every taken slot by <paramref name="step"/> (fraction of a full transition).</summary>
    public void Advance(float step)
    {
        if (step < 0f) throw new ArgumentOutOfRangeException(nameof(step), step, "Must not be negative.");

        for (var slot = 0; slot < SlotCount; slot++)
        {
            if (_owners[slot] == NoOwner) continue;

            if (_requested[slot])
            {
                _progress[slot] = Math.Min(1f, _progress[slot] + step);
                continue;
            }

            _progress[slot] = Math.Max(0f, _progress[slot] - step);
            if (_progress[slot] <= 0f) _owners[slot] = NoOwner;
        }
    }

    private int SlotOf(int volumeId)
    {
        for (var slot = 0; slot < SlotCount; slot++)
            if (_owners[slot] == volumeId) return slot;
        return NoOwner;
    }

    private int FreeSlot()
    {
        for (var slot = 0; slot < SlotCount; slot++)
            if (_owners[slot] == NoOwner) return slot;
        return NoOwner;
    }
}
