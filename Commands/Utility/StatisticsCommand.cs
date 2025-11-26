using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для відображення статистики системи
    /// </summary>
    public class StatisticsCommand : BaseCommand
    {
        private readonly IGameService _gameService;

        public override string Name => "stats";
        public override string Description => "Показати статистику системи";

        public StatisticsCommand(IGameService gameService)
        {
            _gameService = gameService;
        }

        public override void Execute(string[] args)
        {
            var stats = _gameService.GetSystemStatistics();

            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine("                    СТАТИСТИКА СИСТЕМИ");
            Console.WriteLine("═══════════════════════════════════════════════════════════\n");

            Console.WriteLine($"Всього гравців:     {stats.TotalPlayers}");
            Console.WriteLine($"Всього ігор:        {stats.TotalGames}");
            Console.WriteLine($"Екіпірування:       {stats.TotalEquipment}");
            Console.WriteLine($"Здібностей:         {stats.TotalAbilities}");
            Console.WriteLine($"Планет:             {stats.TotalPlanets}");

            if (stats.TopPlayer != null)
            {
                Console.WriteLine($"\n🏆 ТОП ГРАВЕЦЬ:");
                Console.WriteLine($"  {stats.TopPlayer.Name} ({stats.TopPlayer.AccountType})");
                Console.WriteLine($"  Рейтинг: {stats.TopPlayer.Rating}");
                Console.WriteLine($"  Перемоги/Поразки: {stats.TopPlayer.Wins}/{stats.TopPlayer.Losses}");
            }

            if (stats.PlayersByAccountType.Any())
            {
                Console.WriteLine($"\nГРАВЦІВ ЗА ФРАКЦІЯМИ:");
                foreach (var kv in stats.PlayersByAccountType)
                {
                    Console.WriteLine($"  {kv.Key}: {kv.Value}");
                }
            }

            if (stats.MostPopularPlanet != null)
            {
                Console.WriteLine($"\nНАЙПОПУЛЯРНІША ПЛАНЕТА:");
                Console.WriteLine($"  {stats.MostPopularPlanet.Name}");
            }
        }

        protected override string GetUsage()
        {
            return "stats";
        }
    }
}