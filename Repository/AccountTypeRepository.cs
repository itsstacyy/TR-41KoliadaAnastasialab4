using StarWarsSystem.Data;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository.Base;

namespace StarWarsSystem.Repository
{
    public class AccountTypeRepository : IRepository<AccountTypeEntity>
    {
        private readonly StarWarsDbContext _context;

        public AccountTypeRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public AccountTypeEntity? GetById(int id) => _context.AccountTypes.FirstOrDefault(a => a.Id == id);
        public IEnumerable<AccountTypeEntity> GetAll() => _context.AccountTypes.ToList();
        
        public void Add(AccountTypeEntity entity)
        {
            entity.Id = _context.GetNextAccountTypeId();
            _context.AccountTypes.Add(entity);
        }

        public void Update(AccountTypeEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Description = entity.Description;
                existing.AttackBonus = entity.AttackBonus;
                existing.DefenseBonus = entity.DefenseBonus;
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null) _context.AccountTypes.Remove(entity);
        }

        public AccountTypeEntity? GetByName(string name) =>
            _context.AccountTypes.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}