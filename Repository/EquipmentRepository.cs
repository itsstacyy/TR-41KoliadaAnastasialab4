using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class EquipmentRepository : IRepository<EquipmentEntity>
    {
        private readonly StarWarsDbContext _context;

        public EquipmentRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public EquipmentEntity? GetById(int id) => _context.Equipment.FirstOrDefault(e => e.Id == id);
        public IEnumerable<EquipmentEntity> GetAll() => _context.Equipment.ToList();
        
        public void Add(EquipmentEntity entity)
        {
            entity.Id = _context.GetNextEquipmentId();
            _context.Equipment.Add(entity);
        }

        public void Update(EquipmentEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Type = entity.Type;
                existing.Power = entity.Power;
                existing.RequiredLevel = entity.RequiredLevel;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.Equipment.Remove(entity);
        }

        public IEnumerable<EquipmentEntity> GetPlayerEquipment(int playerId)
        {
            var equipIds = _context.PlayerEquipments
                .Where(pe => pe.PlayerId == playerId)
                .Select(pe => pe.EquipmentId);
            return _context.Equipment.Where(e => equipIds.Contains(e.Id));
        }
    }
}