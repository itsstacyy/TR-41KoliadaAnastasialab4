using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для детального відображення інформації про гравця
    /// </summary>
    public class ShowPlayerCommand : BaseCommand
    {
        private readonly IPlayerService _playerService;

        public override string Name => "show-player";
        public override string Description => "Показати детальну інформацію про гравця";

        public ShowPlayerCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 1)
            {
                PrintError("Необхідно вказати ID або ім'я гравця");
                ShowHelp();
                return;
            }

            var player = int.TryParse(args[0], out int id)
                ? _playerService.GetPlayerById(id)
                : _playerService.GetPlayerByName(string.Join(" ", args));

            if (player == null)
            {
                PrintError("Гравця не знайдено");
                return;
            }

            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine($"                ПРОФІЛЬ ГРАВЦЯ: {player.Name}");
            Console.WriteLine("═══════════════════════════════════════════════════════════\n");

            Console.WriteLine($"ID:          {player.Id}");
            Console.WriteLine($"Фракція:     {player.AccountType}");
            Console.WriteLine($"Рейтинг:     {player.Rating}");
            Console.WriteLine($"Рівень:      {player.Level}");
            Console.WriteLine($"Перемоги:    {player.Wins}");
            Console.WriteLine($"Поразки:     {player.Losses}");

            if (player.Equipment.Any())
            {
                Console.WriteLine("\nЕКІПІРУВАННЯ:");
                foreach (var item in player.Equipment)
                {
                    Console.WriteLine($"  • {item.Name} ({item.Type}) - Сила: {item.Power}");
                }
            }

            if (player.Abilities.Any())
            {
                Console.WriteLine("\nЗДІБНОСТІ:");
                foreach (var ability in player.Abilities)
                {
                    Console.WriteLine($"  • {ability.Name} - Шкода: {ability.Damage}, Мана: {ability.ManaCost}");
                }
            }
        }

        protected override string GetUsage()
        {
            return "show-player <id|name>";
        }

        protected override void ShowExamples()
        {
            Console.WriteLine("\nПриклади:");
            Console.WriteLine("  show-player 1");
            Console.WriteLine("  show-player Luke Skywalker");
        }
    }
}