using System;
using System.Text;
using StarWarsSystem.Commands;
using StarWarsSystem.Data;
using StarWarsSystem.Repository;
using StarWarsSystem.Repository.Base;
using StarWarsSystem.Service;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // === DEPENDENCY INJECTION ===
            var dbContext = new StarWarsDbContext();

            // Repositories
            IPlayerRepository playerRepo = new PlayerRepository(dbContext);
            var accountTypeRepo = new AccountTypeRepository(dbContext);
            var equipmentRepo = new EquipmentRepository(dbContext);
            var abilityRepo = new AbilityRepository(dbContext);
            var planetRepo = new PlanetRepository(dbContext);
            IGameRepository gameRepo = new GameRepository(dbContext);

            // Services
            IPlayerService playerService = new PlayerService(playerRepo, equipmentRepo, abilityRepo, gameRepo, dbContext);
            IGameService gameService = new GameService(playerRepo, planetRepo, gameRepo, equipmentRepo, abilityRepo, accountTypeRepo);

            // === COMMAND REGISTRY ===
            var commands = new Dictionary<string, ICommand>();

            // Register all commands
            RegisterCommand(commands, new ListPlayersCommand(playerService));
            RegisterCommand(commands, new ShowPlayerCommand(playerService));
            RegisterCommand(commands, new CreatePlayerCommand(playerService));
            RegisterCommand(commands, new StartBattleCommand(gameService, playerService));
            RegisterCommand(commands, new TrainingCommand(gameService));
            RegisterCommand(commands, new ListDataCommand(dbContext));
            RegisterCommand(commands, new StatisticsCommand(gameService));
            RegisterCommand(commands, new EquipCommand(playerService));
            RegisterCommand(commands, new LearnCommand(playerService));
            RegisterCommand(commands, new HelpCommand(commands));

            // === WELCOME MESSAGE ===
            ShowWelcomeMessage();

            // === COMMAND LOOP ===
            Console.WriteLine("Введіть 'help' для списку команд або 'exit' для виходу\n");

            while (true)
            {
                Console.Write("\n> ");
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.ToLower() == "exit" || input.ToLower() == "quit")
                {
                    Console.WriteLine("\n👋 До побачення! May the Force be with you!");
                    break;
                }

                if (input.ToLower() == "clear" || input.ToLower() == "cls")
                {
                    Console.Clear();
                    ShowWelcomeMessage();
                    continue;
                }

                ExecuteCommand(commands, input);
            }
        }

        static void RegisterCommand(Dictionary<string, ICommand> commands, ICommand command)
        {
            commands[command.Name] = command;
        }

        static void ExecuteCommand(Dictionary<string, ICommand> commands, string input)
        {
            var parts = ParseInput(input);
            if (parts.Length == 0) return;

            var commandName = parts[0].ToLower();
            var commandArgs = parts.Skip(1).ToArray();

            if (commands.TryGetValue(commandName, out var command))
            {
                try
                {
                    command.Execute(commandArgs);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Помилка виконання команди: {ex.Message}");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"⚠️  Невідома команда: {commandName}");
                Console.WriteLine("Введіть 'help' для списку доступних команд");
                Console.ResetColor();
            }
        }

        static string[] ParseInput(string input)
        {
            var parts = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in input)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ' ' && !inQuotes)
                {
                    if (current.Length > 0)
                    {
                        parts.Add(current.ToString());
                        current.Clear();
                    }
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.Length > 0)
                parts.Add(current.ToString());

            return parts.ToArray();
        }

        static void ShowWelcomeMessage()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════════╗
║                                                               ║
║          ⭐  STAR WARS BATTLE SYSTEM  ⭐                     ║
║                                                               ║
║          Система управління з командним інтерфейсом          ║
║                                                               ║
╚═══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
        }

    }
}