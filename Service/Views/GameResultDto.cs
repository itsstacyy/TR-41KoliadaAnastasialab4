namespace StarWarsSystem.Service.Views
{
    public class GameResultDto
    {
        public int GameId { get; set; }
        public string GameName { get; set; } = string.Empty;
        public string Player1Name { get; set; } = string.Empty;
        public string Player2Name { get; set; } = string.Empty;
        public string WinnerName { get; set; } = string.Empty;
        public string PlanetName { get; set; } = string.Empty;
        public int RatingChange { get; set; }
        public string BattleLog { get; set; } = string.Empty;
        public DateTime PlayedAt { get; set; }
    }
}