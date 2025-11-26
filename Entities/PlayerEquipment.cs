namespace StarWarsSystem.Entities
{
    public class PlayerEquipment
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public int EquipmentId { get; set; }
        public bool IsEquipped { get; set; }
        public DateTime AcquiredAt { get; set; } = DateTime.Now;
    }
}