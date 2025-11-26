namespace StarWarsSystem.Service.Views
{
    public class SystemStatisticsDto
    {
        public int TotalPlayers { get; set; }
        public int TotalGames { get; set; }
        public int TotalEquipment { get; set; }
        public int TotalAbilities { get; set; }
        public int TotalPlanets { get; set; }
        public PlayerDto? TopPlayer { get; set; }
        public Dictionary<string, int> PlayersByAccountType { get; set; } = new();
        public PlanetDto? MostPopularPlanet { get; set; }
    }
}