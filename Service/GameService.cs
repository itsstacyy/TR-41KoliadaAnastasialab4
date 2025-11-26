using System.Text;
using StarWarsSystem.Entities;
using StarWarsSystem.Repository;
using StarWarsSystem.Repository.Base;
using StarWarsSystem.Service.Base;
using StarWarsSystem.Service.Views;

namespace StarWarsSystem.Service
{
    public class GameService : IGameService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly PlanetRepository _planetRepo;
        private readonly IGameRepository _gameRepo;
        private readonly EquipmentRepository _equipmentRepo;
        private readonly AbilityRepository _abilityRepo;
        private readonly AccountTypeRepository _accountTypeRepo;
        private readonly Random _rand = new();

        public GameService(
            IPlayerRepository playerRepo,
            PlanetRepository planetRepo,
            IGameRepository gameRepo,
            EquipmentRepository equipmentRepo,
            AbilityRepository abilityRepo,
            AccountTypeRepository accountTypeRepo)
        {
            _playerRepo = playerRepo;
            _planetRepo = planetRepo;
            _gameRepo = gameRepo;
            _equipmentRepo = equipmentRepo;
            _abilityRepo = abilityRepo;
            _accountTypeRepo = accountTypeRepo;
        }

        public GameResultDto StartBattle(int player1Id, int player2Id, int planetId)
        {
            var p1 = _playerRepo.GetById(player1Id) ?? throw new ArgumentException("Player 1 not found");
            var p2 = _playerRepo.GetById(player2Id) ?? throw new ArgumentException("Player 2 not found");
            var planet = _planetRepo.GetById(planetId) ?? throw new ArgumentException("Planet not found");

            var log = new StringBuilder();
            log.AppendLine($"⚔️ Battle on {planet.Name}");
            log.AppendLine($"{p1.Name} ({p1.AccountType}) vs {p2.Name} ({p2.AccountType})\n");

            int health1 = 100, health2 = 100;
            int round = 1;

            var abilities1 = _abilityRepo.GetPlayerAbilities(p1.Id).ToList();
            var abilities2 = _abilityRepo.GetPlayerAbilities(p2.Id).ToList();

            while (health1 > 0 && health2 > 0 && round <= 10)
            {
                log.AppendLine($"--- Round {round} ---");

                // Player 1 attacks
                var ability1 = abilities1.Any() ? abilities1[_rand.Next(abilities1.Count)] : null;
                int dmg1 = CalculateDamage(p1, ability1);
                health2 = Math.Max(0, health2 - dmg1);
                log.AppendLine($"{p1.Name} uses {ability1?.Name ?? "Basic Attack"}: {dmg1} damage [{p2.Name} HP: {health2}]");

                if (health2 <= 0) break;

                // Player 2 attacks
                var ability2 = abilities2.Any() ? abilities2[_rand.Next(abilities2.Count)] : null;
                int dmg2 = CalculateDamage(p2, ability2);
                health1 = Math.Max(0, health1 - dmg2);
                log.AppendLine($"{p2.Name} uses {ability2?.Name ?? "Basic Attack"}: {dmg2} damage [{p1.Name} HP: {health1}]");

                round++;
            }

            var (winnerId, ratingChange) = health1 > 0 ? (p1.Id, 30) : (p2.Id, 30);
            var loserId = winnerId == p1.Id ? p2.Id : p1.Id;
            var winner = _playerRepo.GetById(winnerId)!;
            var loser = _playerRepo.GetById(loserId)!;

            log.AppendLine($"\n🏆 Winner: {winner.Name}!");

            // Update ratings
            _playerRepo.UpdateRating(winnerId, winner.Rating + ratingChange);
            _playerRepo.UpdateRating(loserId, loser.Rating - ratingChange);

            // Save game
            var game = new GameEntity
            {
                Name = $"Battle at {planet.Name}",
                Player1Id = player1Id,
                Player2Id = player2Id,
                WinnerId = winnerId,
                PlanetId = planetId,
                RatingChange = ratingChange,
                BattleLog = log.ToString()
            };
            _gameRepo.Add(game);

            return new GameResultDto
            {
                GameId = game.Id,
                GameName = game.Name,
                Player1Name = p1.Name,
                Player2Name = p2.Name,
                WinnerName = winner.Name,
                PlanetName = planet.Name,
                RatingChange = ratingChange,
                BattleLog = log.ToString(),
                PlayedAt = game.PlayedAt
            };
        }

        public GameResultDto StartTraining(int playerId, int planetId)
        {
            var player = _playerRepo.GetById(playerId) ?? throw new ArgumentException("Player not found");
            var planet = _planetRepo.GetById(planetId) ?? throw new ArgumentException("Planet not found");

            var log = new StringBuilder();
            log.AppendLine($"🎓 Training on {planet.Name}");
            log.AppendLine($"{player.Name} begins training...\n");

            int xpGained = planet.DifficultyLevel * 10;
            log.AppendLine($"Experience gained: {xpGained} XP");
            log.AppendLine($"Rating bonus: +{planet.DifficultyLevel * 5}");

            _playerRepo.UpdateRating(playerId, player.Rating + planet.DifficultyLevel * 5);

            var game = new GameEntity
            {
                Name = $"Training on {planet.Name}",
                Player1Id = playerId,
                Player2Id = playerId,
                WinnerId = playerId,
                PlanetId = planetId,
                RatingChange = planet.DifficultyLevel * 5,
                BattleLog = log.ToString()
            };
            _gameRepo.Add(game);

            return new GameResultDto
            {
                GameId = game.Id,
                GameName = game.Name,
                Player1Name = player.Name,
                Player2Name = "Training",
                WinnerName = player.Name,
                PlanetName = planet.Name,
                RatingChange = planet.DifficultyLevel * 5,
                BattleLog = log.ToString(),
                PlayedAt = game.PlayedAt
            };
        }

        public IEnumerable<GameResultDto> GetPlayerGameHistory(int playerId)
        {
            return _gameRepo.GetGamesForPlayer(playerId).Select(g =>
            {
                var p1 = _playerRepo.GetById(g.Player1Id)!;
                var p2 = _playerRepo.GetById(g.Player2Id)!;
                var winner = g.WinnerId.HasValue ? _playerRepo.GetById(g.WinnerId.Value) : null;
                var planet = _planetRepo.GetById(g.PlanetId)!;

                return new GameResultDto
                {
                    GameId = g.Id,
                    GameName = g.Name,
                    Player1Name = p1.Name,
                    Player2Name = p2.Name,
                    WinnerName = winner?.Name ?? "Draw",
                    PlanetName = planet.Name,
                    RatingChange = g.RatingChange,
                    BattleLog = g.BattleLog,
                    PlayedAt = g.PlayedAt
                };
            });
        }

        public SystemStatisticsDto GetSystemStatistics()
        {
            var topPlayer = _playerRepo.GetTopByRating(1).FirstOrDefault();
            var allGames = _gameRepo.GetAll().ToList();
            
            var mostPopularPlanetId = allGames
                .GroupBy(g => g.PlanetId)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key;

            var mostPopularPlanet = mostPopularPlanetId.HasValue ? _planetRepo.GetById(mostPopularPlanetId.Value) : null;

            return new SystemStatisticsDto
            {
                TotalPlayers = _playerRepo.GetAll().Count(),
                TotalGames = allGames.Count,
                TotalEquipment = _equipmentRepo.GetAll().Count(),
                TotalAbilities = _abilityRepo.GetAll().Count(),
                TotalPlanets = _planetRepo.GetAll().Count(),
                TopPlayer = topPlayer != null ? new PlayerDto
                {
                    Id = topPlayer.Id,
                    Name = topPlayer.Name,
                    AccountType = topPlayer.AccountType,
                    Rating = topPlayer.Rating,
                    Level = topPlayer.Level,
                    Wins = _gameRepo.GetWinCount(topPlayer.Id),
                    Losses = _gameRepo.GetLossCount(topPlayer.Id)
                } : null,
                PlayersByAccountType = _playerRepo.GetAll()
                    .GroupBy(p => p.AccountType)
                    .ToDictionary(g => g.Key, g => g.Count()),
                MostPopularPlanet = mostPopularPlanet != null ? new PlanetDto
                {
                    Id = mostPopularPlanet.Id,
                    Name = mostPopularPlanet.Name,
                    Description = mostPopularPlanet.Description,
                    DifficultyLevel = mostPopularPlanet.DifficultyLevel,
                    Environment = mostPopularPlanet.Environment
                } : null
            };
        }

        private int CalculateDamage(PlayerEntity player, AbilityEntity? ability)
        {
            int baseDamage = ability?.Damage ?? 20;
            var accountType = _accountTypeRepo.GetByName(player.AccountType);
            int bonus = accountType?.AttackBonus ?? 0;
            return baseDamage + bonus + _rand.Next(0, 10);
        }
    }
}