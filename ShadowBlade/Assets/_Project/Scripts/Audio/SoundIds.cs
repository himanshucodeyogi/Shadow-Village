namespace Game.Audio
{
    /// <summary>Sound effects (PRD 6.9). Clips are assigned per id in the SoundLibrary asset.</summary>
    public enum SfxId
    {
        Jump,
        SwordSwoosh,
        ShurikenThrow,
        CoinClink,
        GemPickup,
        ScrollCollect,
        HitImpact,
        Death,
        Checkpoint,
        ButtonClick,
        ShieldClank,
        DartThrow,
        Disguise,
        GateOpen,
        EnemySwing,
    }

    public enum MusicId
    {
        None,
        Menu,
        Gameplay,
    }
}
