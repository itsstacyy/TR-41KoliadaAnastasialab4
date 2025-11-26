using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class AbilityRepository : IRepository<AbilityEntity>
    {
        private readonly StarWarsDbContext _context;

        public AbilityRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public AbilityEntity? GetById(int id) => _context.Abilities.FirstOrDefault(a => a.Id == id);
        public IEnumerable<AbilityEntity> GetAll() => _context.Abilities.ToList();
        
        public void Add(AbilityEntity entity)
        {
            entity.Id = _context.GetNextAbilityId();
            _context.Abilities.Add(entity);
        }

        public void Update(AbilityEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Damage = entity.Damage;
                existing.ManaCost = entity.ManaCost;
                existing.Description = entity.Description;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.Abilities.Remove(entity);
        }

        public IEnumerable<AbilityEntity> GetPlayerAbilities(int playerId)
        {
            var abilityIds = _context.PlayerAbilities
                .Where(pa => pa.PlayerId == playerId)
                .Select(pa => pa.AbilityId);
            return _context.Abilities.Where(a => abilityIds.Contains(a.Id));
        }
    }
}