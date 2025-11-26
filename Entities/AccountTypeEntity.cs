namespace StarWarsSystem.Entities
{
    public class AccountTypeEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // JediOrder, GalacticEmpire, RebelAlliance
        public string Description { get; set; } = string.Empty;
        public int AttackBonus { get; set; }
        public int DefenseBonus { get; set; }
    }
}