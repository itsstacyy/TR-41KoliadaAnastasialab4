using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;
using StarWarsSystem.Service.Views;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для додавання нового гравця
    /// </summary>
    public class CreatePlayerCommand : BaseCommand
    {
        private readonly IPlayerService _playerService;

        public override string Name => "create-player";
        public override string Description => "Створити нового гравця";

        public CreatePlayerCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 2)
            {
                PrintError("Необхідно вказати ім'я та фракцію");
                ShowHelp();
                return;
            }

            string name = args[0];
            string accountType = args[1];

            var validTypes = new[] { "JediOrder", "GalacticEmpire", "RebelAlliance" };
            if (!validTypes.Contains(accountType, StringComparer.OrdinalIgnoreCase))
            {
                PrintError($"Невірна фракція. Доступні: {string.Join(", ", validTypes)}");
                return;
            }

            try
            {
                var newPlayer = _playerService.CreatePlayer(new CreatePlayerDto
                {
                    Name = name,
                    AccountType = accountType
                });

                PrintSuccess($"Гравця створено!");
                Console.WriteLine($"ID: {newPlayer.Id}");
                Console.WriteLine($"Ім'я: {newPlayer.Name}");
                Console.WriteLine($"Фракція: {newPlayer.AccountType}");
                Console.WriteLine($"Початковий рейтинг: {newPlayer.Rating}");
            }
            catch (Exception ex)
            {
                PrintError($"Не вдалося створити гравця: {ex.Message}");
            }
        }

        protected override string GetUsage()
        {
            return "create-player <name> <faction>";
        }

        protected override void ShowExamples()
        {
            Console.WriteLine("\nДоступні фракції: JediOrder, GalacticEmpire, RebelAlliance");
            Console.WriteLine("\nПриклади:");
            Console.WriteLine("  create-player \"Obi-Wan\" JediOrder");
            Console.WriteLine("  create-player \"Palpatine\" GalacticEmpire");
        }
    }
}