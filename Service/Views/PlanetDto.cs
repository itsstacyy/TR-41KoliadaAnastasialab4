namespace StarWarsSystem.Service.Views
{
    public class PlanetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DifficultyLevel { get; set; }
        public string Environment { get; set; } = string.Empty;
    }
}