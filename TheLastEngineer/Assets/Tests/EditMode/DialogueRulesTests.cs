using DialogueSystem;
using NUnit.Framework;

public class DialogueRulesTests
{
    private const float Tolerance = 0.0001f;
    private const int Capacity = 3;

    private sealed class Item
    {
        public readonly string Name;
        public Item(string name) => Name = name;
    }

    // --- DialogueArbitration -------------------------------------------------

    [Test]
    public void Decide_NoActiveDialogue_StartsNow([Values] DialogueConflictPolicy policy)
    {
        Assert.AreEqual(DialogueAdmission.StartNow, DialogueArbitration.Decide(policy, false, 0, 0, true, true));
    }

    [Test]
    public void Decide_Ignore_RejectsWhileActive()
    {
        Assert.AreEqual(DialogueAdmission.Reject,
            DialogueArbitration.Decide(DialogueConflictPolicy.Ignore, true, 0, 10, true, true));
    }

    [Test]
    public void Decide_Queue_EnqueuesOrRejectsWhenFull()
    {
        Assert.AreEqual(DialogueAdmission.Enqueue,
            DialogueArbitration.Decide(DialogueConflictPolicy.Queue, true, 5, 0, false, true));
        Assert.AreEqual(DialogueAdmission.Reject,
            DialogueArbitration.Decide(DialogueConflictPolicy.Queue, true, 5, 0, false, false));
    }

    [Test]
    public void Decide_Interrupt_OnlyWithStrictlyHigherPriority()
    {
        const DialogueConflictPolicy policy = DialogueConflictPolicy.InterruptIfHigherPriority;
        Assert.AreEqual(DialogueAdmission.InterruptAndStart, DialogueArbitration.Decide(policy, true, 1, 2, false, true));
        Assert.AreEqual(DialogueAdmission.Reject, DialogueArbitration.Decide(policy, true, 2, 2, false, true));
        Assert.AreEqual(DialogueAdmission.Enqueue, DialogueArbitration.Decide(policy, true, 2, 2, true, true));
        Assert.AreEqual(DialogueAdmission.Reject, DialogueArbitration.Decide(policy, true, 2, 1, true, false));
    }

    // --- PriorityFifoQueue ---------------------------------------------------

    [Test]
    public void Queue_OrdersByPriorityThenArrival()
    {
        var queue = new PriorityFifoQueue<Item>(Capacity);
        var low = new Item("low");
        var highFirst = new Item("highFirst");
        var highSecond = new Item("highSecond");

        queue.TryEnqueue(low, 0);
        queue.TryEnqueue(highFirst, 5);
        queue.TryEnqueue(highSecond, 5);

        Assert.IsTrue(queue.TryDequeue(out Item first));
        Assert.IsTrue(queue.TryDequeue(out Item second));
        Assert.IsTrue(queue.TryDequeue(out Item third));
        Assert.AreEqual("highFirst", first.Name);
        Assert.AreEqual("highSecond", second.Name);
        Assert.AreEqual("low", third.Name);
        Assert.IsFalse(queue.TryDequeue(out _));
    }

    [Test]
    public void Queue_RejectsDuplicatesNullAndOverflow()
    {
        var queue = new PriorityFifoQueue<Item>(Capacity);
        var item = new Item("a");

        Assert.IsTrue(queue.TryEnqueue(item, 0));
        Assert.IsFalse(queue.TryEnqueue(item, 1), "duplicado");
        Assert.IsFalse(queue.TryEnqueue(null, 0), "null");

        queue.TryEnqueue(new Item("b"), 0);
        queue.TryEnqueue(new Item("c"), 0);
        Assert.IsFalse(queue.HasRoom);
        Assert.IsFalse(queue.TryEnqueue(new Item("d"), 99), "llena");
        Assert.AreEqual(Capacity, queue.Count);
    }

    [Test]
    public void Queue_RemoveTakesItemOut()
    {
        var queue = new PriorityFifoQueue<Item>(Capacity);
        var item = new Item("a");
        queue.TryEnqueue(item, 0);

        Assert.IsTrue(queue.Remove(item));
        Assert.IsFalse(queue.Remove(item));
        Assert.AreEqual(0, queue.Count);
    }

    // --- TypewriterRules -----------------------------------------------------

    private static readonly PunctuationPause[] Pauses =
    {
        new PunctuationPause(".!?", 0.3f),
        new PunctuationPause(",", 0.1f)
    };

    [Test]
    public void SecondsPerCharacter_UsesLineSpeedOrDefault()
    {
        Assert.AreEqual(1f / 20f, TypewriterRules.SecondsPerCharacter(20f, 40f), Tolerance);
        Assert.AreEqual(1f / 40f, TypewriterRules.SecondsPerCharacter(0f, 40f), Tolerance);
        Assert.AreEqual(1f / TypewriterRules.MinCharactersPerSecond, TypewriterRules.SecondsPerCharacter(0f, 0f), Tolerance);
    }

    [Test]
    public void ExtraPause_AppliesToConfiguredPunctuation()
    {
        Assert.AreEqual(0.3f, TypewriterRules.GetExtraPause('.', true, Pauses, true), Tolerance);
        Assert.AreEqual(0.1f, TypewriterRules.GetExtraPause(',', true, Pauses, true), Tolerance);
        Assert.AreEqual(0f, TypewriterRules.GetExtraPause('a', true, Pauses, true), Tolerance);
    }

    [Test]
    public void ExtraPause_SkipsMidWordPunctuationWhenRequired()
    {
        // "3.14" o "..." en el medio: lo que sigue no es espacio.
        Assert.AreEqual(0f, TypewriterRules.GetExtraPause('.', false, Pauses, true), Tolerance);
        Assert.AreEqual(0.3f, TypewriterRules.GetExtraPause('.', false, Pauses, false), Tolerance);
    }

    [Test]
    public void IsSilent_ForWhitespaceAndLineBreaks()
    {
        Assert.IsTrue(TypewriterRules.IsSilent(' '));
        Assert.IsTrue(TypewriterRules.IsSilent('\n'));
        Assert.IsTrue(TypewriterRules.IsSilent('\t'));
        Assert.IsFalse(TypewriterRules.IsSilent('a'));
        Assert.IsFalse(TypewriterRules.IsSilent('.'));
    }

    // --- DialogueTriggerRules ------------------------------------------------

    [Test]
    public void CanActivate_PlayOnceBlocksAfterConsumed()
    {
        Assert.IsTrue(DialogueTriggerRules.CanActivate(true, false, 0f, float.NegativeInfinity, 0f));
        Assert.IsFalse(DialogueTriggerRules.CanActivate(true, true, 100f, float.NegativeInfinity, 0f));
        Assert.IsTrue(DialogueTriggerRules.CanActivate(false, true, 0f, float.NegativeInfinity, 0f));
    }

    [Test]
    public void CanActivate_RespectsCooldown()
    {
        Assert.IsFalse(DialogueTriggerRules.CanActivate(false, false, 11f, 10f, 2f));
        Assert.IsTrue(DialogueTriggerRules.CanActivate(false, false, 12f, 10f, 2f));
        Assert.IsTrue(DialogueTriggerRules.CanActivate(false, false, 0f, float.NegativeInfinity, 5f));
    }

    // --- DeathDialogueRules --------------------------------------------------

    [Test]
    public void ShouldSpeak_MultipleOfN_ReturnsTrue()
    {
        Assert.IsFalse(DeathDialogueRules.ShouldSpeak(1, 3, false));
        Assert.IsFalse(DeathDialogueRules.ShouldSpeak(2, 3, false));
        Assert.IsTrue(DeathDialogueRules.ShouldSpeak(3, 3, false));
        Assert.IsFalse(DeathDialogueRules.ShouldSpeak(4, 3, false));
        Assert.IsTrue(DeathDialogueRules.ShouldSpeak(6, 3, false));
    }

    [Test]
    public void ShouldSpeak_FirstDeathOrBadInput_FollowsFlags()
    {
        Assert.IsTrue(DeathDialogueRules.ShouldSpeak(1, 3, true));
        Assert.IsFalse(DeathDialogueRules.ShouldSpeak(2, 3, true));
        Assert.IsFalse(DeathDialogueRules.ShouldSpeak(0, 1, true));
        Assert.IsTrue(DeathDialogueRules.ShouldSpeak(2, 0, false), "N below 1 means every death");
    }

    [Test]
    public void NextInOrder_AtEndOrEmpty_WrapsOrReturnsNoIndex()
    {
        Assert.AreEqual(0, DeathDialogueRules.NextInOrder(DeathDialogueRules.NoIndex, 3));
        Assert.AreEqual(1, DeathDialogueRules.NextInOrder(0, 3));
        Assert.AreEqual(0, DeathDialogueRules.NextInOrder(2, 3));
        Assert.AreEqual(DeathDialogueRules.NoIndex, DeathDialogueRules.NextInOrder(0, 0));
    }

    [Test]
    public void NextRandom_WithPrevious_NeverRepeatsIt([Values(0f, 0.3f, 0.5f, 0.99f, 1f)] float random)
    {
        for (int previous = 0; previous < 3; previous++)
        {
            int next = DeathDialogueRules.NextRandom(previous, 3, random);
            Assert.AreNotEqual(previous, next);
            Assert.That(next, Is.InRange(0, 2));
        }
    }

    [Test]
    public void NextRandom_EmptyOrSingleList_ReturnsNoIndexOrZero()
    {
        Assert.AreEqual(DeathDialogueRules.NoIndex, DeathDialogueRules.NextRandom(0, 0, 0.5f));
        Assert.AreEqual(0, DeathDialogueRules.NextRandom(0, 1, 0.5f));
        Assert.AreEqual(2, DeathDialogueRules.NextRandom(DeathDialogueRules.NoIndex, 3, 0.99f));
    }

    // --- DialogueTextGlitchRules ---------------------------------------------

    [Test]
    public void Hash01_SameInputs_ReturnsSameValueInZeroToOne()
    {
        for (int a = -5; a < 20; a++)
        {
            for (int b = 0; b < 20; b++)
            {
                float value = DialogueTextGlitchRules.Hash01(a, b);
                Assert.AreEqual(value, DialogueTextGlitchRules.Hash01(a, b));
                Assert.GreaterOrEqual(value, 0f);
                Assert.Less(value, 1f);
            }
        }
    }

    [Test]
    public void JitterStep_TimeAcrossRate_ChangesOncePerPeriod()
    {
        const float rate = 10f;
        Assert.AreEqual(0, DialogueTextGlitchRules.JitterStep(0.05f, rate));
        Assert.AreEqual(0, DialogueTextGlitchRules.JitterStep(0.099f, rate));
        Assert.AreEqual(1, DialogueTextGlitchRules.JitterStep(0.1f, rate));
        Assert.AreEqual(2, DialogueTextGlitchRules.JitterStep(2.5f, 0f)); // clamped to MinJitterRate
    }

    [Test]
    public void JitterOffset_AnyCharacter_StaysWithinPixels()
    {
        const float pixels = 3f;
        const float verticalRatio = 0.5f;
        for (int character = 0; character < 30; character++)
        {
            UnityEngine.Vector2 offset = DialogueTextGlitchRules.JitterOffset(character, 4, pixels, verticalRatio);
            Assert.LessOrEqual(UnityEngine.Mathf.Abs(offset.x), pixels);
            Assert.LessOrEqual(UnityEngine.Mathf.Abs(offset.y), pixels * verticalRatio);
        }
        Assert.AreEqual(UnityEngine.Vector2.zero, DialogueTextGlitchRules.JitterOffset(3, 4, 0f, verticalRatio));
    }

    [Test]
    public void BurstStrength_InsideBurst_FadesFromOneToZero()
    {
        Assert.AreEqual(0f, DialogueTextGlitchRules.BurstStrength(0.9f, 1f, 2f), Tolerance);
        Assert.AreEqual(1f, DialogueTextGlitchRules.BurstStrength(1f, 1f, 2f), Tolerance);
        Assert.AreEqual(0.5f, DialogueTextGlitchRules.BurstStrength(1.5f, 1f, 2f), Tolerance);
        Assert.AreEqual(0f, DialogueTextGlitchRules.BurstStrength(2f, 1f, 2f), Tolerance);
        Assert.AreEqual(0f, DialogueTextGlitchRules.BurstStrength(1f, 1f, 1f), Tolerance);
    }

    [Test]
    public void IsInSlice_YOnOrOutsideEdges_IncludesOnlyInside()
    {
        Assert.IsTrue(DialogueTextGlitchRules.IsInSlice(0f, 0f, 10f));
        Assert.IsTrue(DialogueTextGlitchRules.IsInSlice(10f, 0f, 10f));
        Assert.IsFalse(DialogueTextGlitchRules.IsInSlice(10.1f, 0f, 10f));
    }

    // --- TextGlitchSettings --------------------------------------------------

    [Test]
    public void Validate_InvalidValues_ClampsToValidRanges()
    {
        // Serialized field names, as an asset would store them.
        TextGlitchSettings settings = UnityEngine.JsonUtility.FromJson<TextGlitchSettings>(
            "{\"_idlePixels\":-2,\"_jitterRate\":0,\"_verticalRatio\":3," +
            "\"_burstInterval\":{\"x\":4,\"y\":1},\"_burstDuration\":{\"x\":-1,\"y\":-2}," +
            "\"_burstOffsetPixels\":-5,\"_burstStretch\":9,\"_sliceHeight\":-1}");

        settings.Validate();

        Assert.AreEqual(0f, settings.IdlePixels, Tolerance);
        Assert.AreEqual(DialogueTextGlitchRules.MinJitterRate, settings.JitterRate, Tolerance);
        Assert.AreEqual(1f, settings.VerticalRatio, Tolerance);
        Assert.AreEqual(new UnityEngine.Vector2(4f, 4f), settings.BurstInterval);
        Assert.AreEqual(UnityEngine.Vector2.zero, settings.BurstDuration);
        Assert.AreEqual(0f, settings.BurstOffsetPixels, Tolerance);
        Assert.AreEqual(TextGlitchSettings.MaxBurstStretch, settings.BurstStretch, Tolerance);
        Assert.AreEqual(0f, settings.SliceHeight, Tolerance);
    }

    [Test]
    public void Validate_DefaultValues_LeavesThemUnchanged()
    {
        TextGlitchSettings settings = new TextGlitchSettings();
        UnityEngine.Vector2 interval = settings.BurstInterval;
        float stretch = settings.BurstStretch;

        settings.Validate();

        Assert.AreEqual(interval, settings.BurstInterval);
        Assert.AreEqual(stretch, settings.BurstStretch, Tolerance);
    }
}
