using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class PlanetRepository : IRepository<PlanetEntity>
    {
        private readonly StarWarsDbContext _context;

        public PlanetRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public PlanetEntity? GetById(int id) => _context.Planets.FirstOrDefault(p => p.Id == id);
        public IEnumerable<PlanetEntity> GetAll() => _context.Planets.ToList();
        
        public void Add(PlanetEntity entity)
        {
            entity.Id = _context.GetNextPlanetId();
            _context.Planets.Add(entity);
        }

        public void Update(PlanetEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Description = entity.Description;
                existing.DifficultyLevel = entity.DifficultyLevel;
                existing.Environment = entity.Environment;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.Planets.Remove(entity);
        }
    }
}