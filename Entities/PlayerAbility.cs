namespace StarWarsSystem.Entities
{
    public class PlayerAbility
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public int AbilityId { get; set; }
        public int Level { get; set; } = 1;
        public DateTime LearnedAt { get; set; } = DateTime.Now;
    }
}