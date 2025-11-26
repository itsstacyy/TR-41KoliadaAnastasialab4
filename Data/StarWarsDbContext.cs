using StarWarsSystem.Entities;

namespace StarWarsSystem.Data
{
    public class StarWarsDbContext
    {
        public List<PlayerEntity> Players { get; set; }
        public List<AccountTypeEntity> AccountTypes { get; set; }
        public List<EquipmentEntity> Equipment { get; set; }
        public List<AbilityEntity> Abilities { get; set; }
        public List<PlanetEntity> Planets { get; set; }
        public List<PlayerEquipment> PlayerEquipments { get; set; }
        public List<PlayerAbility> PlayerAbilities { get; set; }
        public List<GameEntity> Games { get; set; }

        private int _playerIdCounter = 1;
        private int _accountTypeIdCounter = 1;
        private int _equipmentIdCounter = 1;
        private int _abilityIdCounter = 1;
        private int _planetIdCounter = 1;
        private int _playerEquipmentIdCounter = 1;
        private int _playerAbilityIdCounter = 1;
        private int _gameIdCounter = 1;

        public StarWarsDbContext()
        {
            Players = new List<PlayerEntity>();
            AccountTypes = new List<AccountTypeEntity>();
            Equipment = new List<EquipmentEntity>();
            Abilities = new List<AbilityEntity>();
            Planets = new List<PlanetEntity>();
            PlayerEquipments = new List<PlayerEquipment>();
            PlayerAbilities = new List<PlayerAbility>();
            Games = new List<GameEntity>();
            SeedData();
        }

        public int GetNextPlayerId() => _playerIdCounter++;
        public int GetNextAccountTypeId() => _accountTypeIdCounter++;
        public int GetNextEquipmentId() => _equipmentIdCounter++;
        public int GetNextAbilityId() => _abilityIdCounter++;
        public int GetNextPlanetId() => _planetIdCounter++;
        public int GetNextPlayerEquipmentId() => _playerEquipmentIdCounter++;
        public int GetNextPlayerAbilityId() => _playerAbilityIdCounter++;
        public int GetNextGameId() => _gameIdCounter++;

        private void SeedData()
        {
            // Seed Account Types
            AccountTypes.AddRange(new[]
            {
                new AccountTypeEntity { Id = GetNextAccountTypeId(), Name = "JediOrder", Description = "Guardians of peace and justice", AttackBonus = 5, DefenseBonus = 10 },
                new AccountTypeEntity { Id = GetNextAccountTypeId(), Name = "GalacticEmpire", Description = "Rulers through fear and power", AttackBonus = 15, DefenseBonus = 5 },
                new AccountTypeEntity { Id = GetNextAccountTypeId(), Name = "RebelAlliance", Description = "Freedom fighters", AttackBonus = 10, DefenseBonus = 8 }
            });

            // Seed Equipment
            Equipment.AddRange(new[]
            {
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Lightsaber (Blue)", Type = EquipmentType.Weapon, Power = 50, RequiredLevel = 1 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Lightsaber (Red)", Type = EquipmentType.Weapon, Power = 55, RequiredLevel = 1 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Blaster Rifle", Type = EquipmentType.Weapon, Power = 40, RequiredLevel = 1 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Jedi Robes", Type = EquipmentType.Armor, Power = 30, RequiredLevel = 1 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Stormtrooper Armor", Type = EquipmentType.Armor, Power = 35, RequiredLevel = 1 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Force Crystal", Type = EquipmentType.Accessory, Power = 25, RequiredLevel = 3 },
                new EquipmentEntity { Id = GetNextEquipmentId(), Name = "Kyber Crystal", Type = EquipmentType.Accessory, Power = 30, RequiredLevel = 5 }
            });

            // Seed Abilities
            Abilities.AddRange(new[]
            {
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Force Push", Damage = 35, ManaCost = 20, Description = "Push enemies with the Force" },
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Force Lightning", Damage = 60, ManaCost = 40, Description = "Channel dark side lightning" },
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Force Choke", Damage = 50, ManaCost = 35, Description = "Choke enemies with the Force" },
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Saber Throw", Damage = 45, ManaCost = 25, Description = "Throw your lightsaber" },
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Mind Trick", Damage = 20, ManaCost = 15, Description = "Confuse your enemy" },
                new AbilityEntity { Id = GetNextAbilityId(), Name = "Force Heal", Damage = -30, ManaCost = 30, Description = "Heal wounds with the Force" }
            });

            // Seed Planets
            Planets.AddRange(new[]
            {
                new PlanetEntity { Id = GetNextPlanetId(), Name = "Yavin 4", Description = "Jungle moon, Rebel base", DifficultyLevel = 3, Environment = "Jungle" },
                new PlanetEntity { Id = GetNextPlanetId(), Name = "Dagobah", Description = "Swamp planet, Yoda's home", DifficultyLevel = 5, Environment = "Swamp" },
                new PlanetEntity { Id = GetNextPlanetId(), Name = "Hoth", Description = "Ice planet, Echo Base", DifficultyLevel = 4, Environment = "Ice" },
                new PlanetEntity { Id = GetNextPlanetId(), Name = "Tatooine", Description = "Desert planet, twin suns", DifficultyLevel = 2, Environment = "Desert" },
                new PlanetEntity { Id = GetNextPlanetId(), Name = "Death Star", Description = "Space station superweapon", DifficultyLevel = 10, Environment = "Space Station" }
            });

            // Seed Players
            var players = new[]
            {
                new PlayerEntity { Id = GetNextPlayerId(), Name = "Luke Skywalker", AccountType = "JediOrder", Rating = 1200, Level = 5 },
                new PlayerEntity { Id = GetNextPlayerId(), Name = "Darth Vader", AccountType = "GalacticEmpire", Rating = 1500, Level = 10 },
                new PlayerEntity { Id = GetNextPlayerId(), Name = "Leia Organa", AccountType = "RebelAlliance", Rating = 1100, Level = 4 },
                new PlayerEntity { Id = GetNextPlayerId(), Name = "Han Solo", AccountType = "RebelAlliance", Rating = 1000, Level = 3 },
                new PlayerEntity { Id = GetNextPlayerId(), Name = "Yoda", AccountType = "JediOrder", Rating = 2000, Level = 15 }
            };
            Players.AddRange(players);

            // Seed PlayerEquipment (Luke: Lightsaber Blue, Jedi Robes)
            PlayerEquipments.AddRange(new[]
            {
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 1, EquipmentId = 1, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 1, EquipmentId = 4, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 2, EquipmentId = 2, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 2, EquipmentId = 5, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 3, EquipmentId = 3, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 4, EquipmentId = 3, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 5, EquipmentId = 1, IsEquipped = true },
                new PlayerEquipment { Id = GetNextPlayerEquipmentId(), PlayerId = 5, EquipmentId = 6, IsEquipped = true }
            });

            // Seed PlayerAbilities
            PlayerAbilities.AddRange(new[]
            {
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 1, AbilityId = 1, Level = 3 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 1, AbilityId = 4, Level = 2 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 2, AbilityId = 2, Level = 5 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 2, AbilityId = 3, Level = 4 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 3, AbilityId = 1, Level = 2 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 5, AbilityId = 1, Level = 5 },
                new PlayerAbility { Id = GetNextPlayerAbilityId(), PlayerId = 5, AbilityId = 6, Level = 5 }
            });
        }
    }
}