using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly StarWarsDbContext _context;

        public PlayerRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public PlayerEntity? GetById(int id) => _context.Players.FirstOrDefault(p => p.Id == id);
        public IEnumerable<PlayerEntity> GetAll() => _context.Players.ToList();

        public void Add(PlayerEntity entity)
        {
            entity.Id = _context.GetNextPlayerId();
            _context.Players.Add(entity);
        }

        public void Update(PlayerEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.AccountType = entity.AccountType;
                existing.Rating = entity.Rating;
                existing.Level = entity.Level;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.Players.Remove(entity);
        }

        public PlayerEntity? GetByName(string name) =>
            _context.Players.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<PlayerEntity> GetByAccountType(string accountType) =>
            _context.Players.Where(p => p.AccountType.Equals(accountType, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<PlayerEntity> GetTopByRating(int count) =>
            _context.Players.OrderByDescending(p => p.Rating).Take(count);

        public void UpdateRating(int playerId, int newRating)
        {
            var player = GetById(playerId);
            if (player != null) player.Rating = Math.Max(0, newRating);
        }
    }
}