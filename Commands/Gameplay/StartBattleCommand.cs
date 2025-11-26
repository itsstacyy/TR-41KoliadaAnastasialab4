using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для запуску битви між гравцями (складний функціонал)
    /// </summary>
    public class StartBattleCommand : BaseCommand
    {
        private readonly IGameService _gameService;
        private readonly IPlayerService _playerService;

        public override string Name => "battle";
        public override string Description => "Розпочати битву між двома гравцями";

        public StartBattleCommand(IGameService gameService, IPlayerService playerService)
        {
            _gameService = gameService;
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 3)
            {
                PrintError("Необхідно вказати ID двох гравців та ID планети");
                ShowHelp();
                return;
            }

            if (!int.TryParse(args[0], out int player1Id) ||
                !int.TryParse(args[1], out int player2Id) ||
                !int.TryParse(args[2], out int planetId))
            {
                PrintError("ID повинні бути числами");
                return;
            }

            try
            {
                var result = _gameService.StartBattle(player1Id, player2Id, planetId);

                Console.WriteLine("\n═══════════════════════════════════════════════════════════");
                Console.WriteLine($"              {result.GameName}");
                Console.WriteLine("═══════════════════════════════════════════════════════════\n");

                Console.WriteLine(result.BattleLog);

                Console.WriteLine($"\nПереможець: {result.WinnerName}");
                Console.WriteLine($"Планета: {result.PlanetName}");
                Console.WriteLine($"Зміна рейтингу: ±{result.RatingChange}");

                PrintSuccess("Битву завершено!");
            }
            catch (Exception ex)
            {
                PrintError($"Помилка під час битви: {ex.Message}");
            }
        }

        protected override string GetUsage()
        {
            return "battle <player1_id> <player2_id> <planet_id>";
        }

        protected override void ShowExamples()
        {
            Console.WriteLine("\nПриклади:");
            Console.WriteLine("  battle 1 2 1  - Luke vs Vader на Yavin 4");
            Console.WriteLine("  battle 3 4 4  - Leia vs Han на Tatooine");
        }
    }
}