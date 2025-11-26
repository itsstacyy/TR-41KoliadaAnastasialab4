namespace StarWarsSystem.Entities
{
    public class PlayerEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty; // JediOrder, GalacticEmpire, RebelAlliance
        public int Rating { get; set; } = 1000;
        public int Level { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}