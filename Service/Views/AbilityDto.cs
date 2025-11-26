namespace StarWarsSystem.Service.Views
{
    public class AbilityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Damage { get; set; }
        public int ManaCost { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}