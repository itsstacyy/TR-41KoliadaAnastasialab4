using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для тренування гравця
    /// </summary>
    public class TrainingCommand : BaseCommand
    {
        private readonly IGameService _gameService;

        public override string Name => "training";
        public override string Description => "Розпочати тренування на планеті";

        public TrainingCommand(IGameService gameService)
        {
            _gameService = gameService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 2)
            {
                PrintError("Необхідно вказати ID гравця та ID планети");
                ShowHelp();
                return;
            }

            if (!int.TryParse(args[0], out int playerId) || !int.TryParse(args[1], out int planetId))
            {
                PrintError("ID повинні бути числами");
                return;
            }

            try
            {
                var result = _gameService.StartTraining(playerId, planetId);

                Console.WriteLine("\n" + result.BattleLog);
                PrintSuccess("Тренування завершено!");
            }
            catch (Exception ex)
            {
                PrintError($"Помилка під час тренування: {ex.Message}");
            }
        }

        protected override string GetUsage()
        {
            return "training <player_id> <planet_id>";
        }

        protected override void ShowExamples()
        {
            Console.WriteLine("\nПриклади:");
            Console.WriteLine("  training 1 2  - Luke тренується на Dagobah");
        }
    }
}