using StarWarsSystem.Entities;

namespace StarWarsSystem.Repository.Base
{
    public interface IPlayerRepository : IRepository<PlayerEntity>
    {
        PlayerEntity? GetByName(string name);
        IEnumerable<PlayerEntity> GetByAccountType(string accountType);
        IEnumerable<PlayerEntity> GetTopByRating(int count);
        void UpdateRating(int playerId, int newRating);
    }
}