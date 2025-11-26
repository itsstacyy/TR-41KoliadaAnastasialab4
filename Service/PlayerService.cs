using StarWarsSystem.Entities;
using StarWarsSystem.Repository;
using StarWarsSystem.Repository.Base;
using StarWarsSystem.Service.Base;
using StarWarsSystem.Service.Views;
using StarWarsSystem.Data;

namespace StarWarsSystem.Service
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly EquipmentRepository _equipmentRepo;
        private readonly AbilityRepository _abilityRepo;
        private readonly IGameRepository _gameRepo;
        private readonly StarWarsDbContext _context;

        public PlayerService(
            IPlayerRepository playerRepo,
            EquipmentRepository equipmentRepo,
            AbilityRepository abilityRepo,
            IGameRepository gameRepo,
            StarWarsDbContext context)
        {
            _playerRepo = playerRepo;
            _equipmentRepo = equipmentRepo;
            _abilityRepo = abilityRepo;
            _gameRepo = gameRepo;
            _context = context;
        }

        public PlayerDto? GetPlayerById(int id)
        {
            var player = _playerRepo.GetById(id);
            if (player == null) return null;

            return new PlayerDto
            {
                Id = player.Id,
                Name = player.Name,
                AccountType = player.AccountType,
                Rating = player.Rating,
                Level = player.Level,
                Wins = _gameRepo.GetWinCount(id),
                Losses = _gameRepo.GetLossCount(id),
                Equipment = _equipmentRepo.GetPlayerEquipment(id).Select(e => new EquipmentDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Type = e.Type.ToString(),
                    Power = e.Power,
                    RequiredLevel = e.RequiredLevel
                }).ToList(),
                Abilities = _abilityRepo.GetPlayerAbilities(id).Select(a => new AbilityDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Damage = a.Damage,
                    ManaCost = a.ManaCost,
                    Description = a.Description
                }).ToList()
            };
        }

        public PlayerDto? GetPlayerByName(string name)
        {
            var player = _playerRepo.GetByName(name);
            return player != null ? GetPlayerById(player.Id) : null;
        }

        public IEnumerable<PlayerDto> GetAllPlayers()
        {
            return _playerRepo.GetAll().Select(p => GetPlayerById(p.Id)!);
        }

        public IEnumerable<PlayerDto> GetPlayersByAccountType(string accountType)
        {
            return _playerRepo.GetByAccountType(accountType).Select(p => GetPlayerById(p.Id)!);
        }

        public IEnumerable<PlayerDto> GetTopPlayers(int count)
        {
            return _playerRepo.GetTopByRating(count).Select(p => GetPlayerById(p.Id)!);
        }

        public PlayerDto CreatePlayer(CreatePlayerDto dto)
        {
            var entity = new PlayerEntity
            {
                Name = dto.Name,
                AccountType = dto.AccountType,
                Rating = 1000,
                Level = 1
            };
            _playerRepo.Add(entity);
            return GetPlayerById(entity.Id)!;
        }

        public void EquipItem(int playerId, int equipmentId)
        {
            var pe = new PlayerEquipment
            {
                Id = _context.GetNextPlayerEquipmentId(),
                PlayerId = playerId,
                EquipmentId = equipmentId,
                IsEquipped = true
            };
            _context.PlayerEquipments.Add(pe);
        }

        public void LearnAbility(int playerId, int abilityId)
        {
            var pa = new PlayerAbility
            {
                Id = _context.GetNextPlayerAbilityId(),
                PlayerId = playerId,
                AbilityId = abilityId,
                Level = 1
            };
            _context.PlayerAbilities.Add(pa);
        }
    }
}