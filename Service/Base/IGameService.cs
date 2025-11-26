using StarWarsSystem.Service.Views;

namespace StarWarsSystem.Service.Base
{
    public interface IGameService
    {
        GameResultDto StartBattle(int player1Id, int player2Id, int planetId);
        GameResultDto StartTraining(int playerId, int planetId);
        IEnumerable<GameResultDto> GetPlayerGameHistory(int playerId);
        SystemStatisticsDto GetSystemStatistics();
    }
}