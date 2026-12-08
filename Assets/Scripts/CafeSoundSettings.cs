using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public enum CafeSoundCue
{
    CoffeeCollect, CoffeePour, MedalEarned, Hint, Shuffle,
    BoosterReveal, RewardClaim, Purchase, Equip, LowTime
}

public sealed class CafeSoundSettings : ScriptableObject
{
    [Header("Ca phe")]
    [Tooltip("Giọt ca phe cham may. Phat toi da moi 0.18 giay, khong phat tung giot.")]
    public EventReference coffeeCollect;
    [Tooltip("Bat dau rot coc cuoi. Nen dung tieng khoang 1.65 giay, khong loop.")]
    public EventReference coffeePour;

    [Header("Gameplay va booster")]
    public EventReference medalEarned;
    public EventReference hint;
    public EventReference shuffle;
    public EventReference boosterReveal;
    [Tooltip("Canh bao mot lan moi man khi con 10 giay.")]
    public EventReference lowTime;

    [Header("Qua, mua va trang bi")]
    public EventReference rewardClaim;
    public EventReference purchase;
    public EventReference equip;

    public EventReference Resolve(CafeSoundCue cue)
    {
        switch (cue)
        {
            case CafeSoundCue.CoffeeCollect: return coffeeCollect;
            case CafeSoundCue.CoffeePour: return coffeePour;
            case CafeSoundCue.MedalEarned: return medalEarned;
            case CafeSoundCue.Hint: return hint;
            case CafeSoundCue.Shuffle: return shuffle;
            case CafeSoundCue.BoosterReveal: return boosterReveal;
            case CafeSoundCue.RewardClaim: return rewardClaim;
            case CafeSoundCue.Purchase: return purchase;
            case CafeSoundCue.Equip: return equip;
            case CafeSoundCue.LowTime: return lowTime;
            default: return default;
        }
    }
}

public static class CafeSound
{
    static CafeSoundSettings settings;
    static bool loaded;
    static float nextCollect;
    static readonly Dictionary<FMOD.GUID, int> playedFrames = new Dictionary<FMOD.GUID, int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        settings = null;
        loaded = false;
        nextCollect = 0;
        playedFrames.Clear();
    }

    public static bool Play(CafeSoundCue cue)
    {
        if (!Application.isPlaying) return false;
        if (!loaded) { settings = Resources.Load<CafeSoundSettings>("CafeSoundSettings"); loaded = true; }
        if (!settings) return false;
        if (cue == CafeSoundCue.CoffeeCollect && Time.unscaledTime < nextCollect) return false;
        bool played = PlayEvent(settings.Resolve(cue));
        if (played && cue == CafeSoundCue.CoffeeCollect) nextCollect = Time.unscaledTime + .18f;
        return played;
    }

    public static bool PlayEvent(EventReference sound)
    {
        if (!Application.isPlaying || sound.IsNull) return false;
        if (playedFrames.TryGetValue(sound.Guid, out int frame) && frame == Time.frameCount) return false;
        var instance = RuntimeManager.CreateInstance(sound);
        var result = instance.start();
        instance.release();
        if (result != FMOD.RESULT.OK) return false;
        playedFrames[sound.Guid] = Time.frameCount;
        return true;
    }
}