namespace Momentum.Systems.ProgressionSystem
{
    /// <summary>
    /// Mappe un CharacterState vers les identifiants d'assets Unity
    /// (sprites, animations, tilesets monde).
    /// </summary>
    public static class CharacterStateMapper
    {
        public static string GetSpriteKey(CharacterState state) => state switch
        {
            CharacterState.Vibrant => "character_vibrant",
            CharacterState.Normal  => "character_normal",
            CharacterState.Fatigue => "character_fatigue",
            CharacterState.Epuise  => "character_epuise",
            _                      => "character_normal"
        };

        public static string GetWorldTilesetKey(CharacterState state) => state switch
        {
            CharacterState.Vibrant => "world_radieux",
            CharacterState.Normal  => "world_florissant",
            CharacterState.Fatigue => "world_brumeux",
            CharacterState.Epuise  => "world_tenebreux",
            _                      => "world_florissant"
        };

        public static string GetAnimatorTrigger(CharacterState state) => state switch
        {
            CharacterState.Vibrant => "ToVibrant",
            CharacterState.Normal  => "ToNormal",
            CharacterState.Fatigue => "ToFatigue",
            CharacterState.Epuise  => "ToEpuise",
            _                      => "ToNormal"
        };

        /// <summary>
        /// Retourne la couleur d'ambiance associée à l'état (hex string).
        /// Correspond à la palette définie dans docs/art/charte-graphique-mvp.md.
        /// </summary>
        public static string GetAmbientColorHex(CharacterState state) => state switch
        {
            CharacterState.Vibrant => "#FFD166",
            CharacterState.Normal  => "#F0EBD8",
            CharacterState.Fatigue => "#8D99AE",
            CharacterState.Epuise  => "#2D3047",
            _                      => "#F0EBD8"
        };
    }
}
