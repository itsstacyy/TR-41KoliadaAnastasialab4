namespace StarWarsSystem.Service.Views
{
    public class PlayerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int Level { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public List<EquipmentDto> Equipment { get; set; } = new();
        public List<AbilityDto> Abilities { get; set; } = new();
    }
}