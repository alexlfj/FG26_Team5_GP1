using System;
using UnityEngine;
public enum SoundType
{
    Attack,
    Pickup,
    LaneSwitch,
    Turn,
    SpecialAttack,
    PlayerHit,
    Footsteps,
    Intro,
    UltimateCharged,
    ObstacleHit,
    GreenMonsterDeath,
    GrayMonsterDeath,
    PurpleMonsterDeath,
    FireWorks,
    Cheering,
    Trap
}

[System.Serializable]
public class Sound
{
    public SoundType soundType;
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 1f;

}