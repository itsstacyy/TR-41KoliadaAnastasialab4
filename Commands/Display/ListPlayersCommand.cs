using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для відображення списку гравців
    /// </summary>
    public class ListPlayersCommand : BaseCommand
    {
        private readonly IPlayerService _playerService;

        public override string Name => "list-players";
        public override string Description => "Показати список всіх гравців";

        public ListPlayersCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine("                      СПИСОК ГРАВЦІВ");
            Console.WriteLine("═══════════════════════════════════════════════════════════\n");

            var players = _playerService.GetAllPlayers().ToList();

            if (!players.Any())
            {
                PrintInfo("Список гравців порожній.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Ім'я",-25} {"Фракція",-20} {"Рейтинг",-10} {"Рівень",-8} {"W/L",-10}");
            Console.WriteLine(new string('─', 85));

            foreach (var player in players)
            {
                string wl = $"{player.Wins}/{player.Losses}";
                Console.WriteLine($"{player.Id,-5} {player.Name,-25} {player.AccountType,-20} {player.Rating,-10} {player.Level,-8} {wl,-10}");
            }

            Console.WriteLine($"\nВсього гравців: {players.Count}");
        }

        protected override string GetUsage()
        {
            return "list-players";
        }
    }
}