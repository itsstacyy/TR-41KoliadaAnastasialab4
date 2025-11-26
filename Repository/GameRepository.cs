using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class GameRepository : IGameRepository
    {
        private readonly StarWarsDbContext _context;

        public GameRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public GameEntity? GetById(int id) => _context.Games.FirstOrDefault(g => g.Id == id);
        public IEnumerable<GameEntity> GetAll() => _context.Games.ToList();

        public void Add(GameEntity entity)
        {
            entity.Id = _context.GetNextGameId();
            _context.Games.Add(entity);
        }

        public void Update(GameEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.WinnerId = entity.WinnerId;
                existing.BattleLog = entity.BattleLog;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.Games.Remove(entity);
        }

        public IEnumerable<GameEntity> GetGamesForPlayer(int playerId) =>
            _context.Games.Where(g => g.Player1Id == playerId || g.Player2Id == playerId);

        public IEnumerable<GameEntity> GetWinsForPlayer(int playerId) =>
            _context.Games.Where(g => g.WinnerId == playerId);

        public int GetWinCount(int playerId) => _context.Games.Count(g => g.WinnerId == playerId);
        public int GetLossCount(int playerId) => 
            _context.Games.Count(g => (g.Player1Id == playerId || g.Player2Id == playerId) && g.WinnerId != playerId && g.WinnerId != null);
    }
}