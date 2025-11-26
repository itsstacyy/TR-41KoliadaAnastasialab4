namespace StarWarsSystem.Entities
{
    public enum EquipmentType
    {
        Weapon,
        Armor,
        Accessory
    }

    public class EquipmentEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public EquipmentType Type { get; set; }
        public int Power { get; set; }
        public int RequiredLevel { get; set; }
    }
}