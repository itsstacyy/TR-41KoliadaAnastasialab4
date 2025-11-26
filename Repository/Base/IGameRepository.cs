using StarWarsSystem.Entities;

namespace StarWarsSystem.Repository.Base
{
    public interface IGameRepository : IRepository<GameEntity>
    {
        IEnumerable<GameEntity> GetGamesForPlayer(int playerId);
        IEnumerable<GameEntity> GetWinsForPlayer(int playerId);
        int GetWinCount(int playerId);
        int GetLossCount(int playerId);
    }
}