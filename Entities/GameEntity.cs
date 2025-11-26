namespace StarWarsSystem.Entities
{
    public class GameEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Player1Id { get; set; }
        public int Player2Id { get; set; }
        public int? WinnerId { get; set; }
        public int PlanetId { get; set; }
        public int RatingChange { get; set; }
        public string BattleLog { get; set; } = string.Empty;
        public DateTime PlayedAt { get; set; } = DateTime.Now;
    }
}