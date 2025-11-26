namespace StarWarsSystem.Service.Views
{
    public class EquipmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Power { get; set; }
        public int RequiredLevel { get; set; }
    }
}