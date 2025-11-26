using StarWarsSystem.Commands.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для відображення довідки
    /// </summary>
    public class HelpCommand : BaseCommand
    {
        private readonly Dictionary<string, ICommand> _commands;

        public override string Name => "help";
        public override string Description => "Показати список доступних команд";

        public HelpCommand(Dictionary<string, ICommand> commands)
        {
            _commands = commands;
        }

        public override void Execute(string[] args)
        {
            if (args.Length > 0)
            {
                // Show help for specific command
                if (_commands.TryGetValue(args[0], out var cmd))
                {
                    cmd.ShowHelp();
                }
                else
                {
                    PrintError($"Команду '{args[0]}' не знайдено");
                }
                return;
            }

            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine("                ДОСТУПНІ КОМАНДИ");
            Console.WriteLine("═══════════════════════════════════════════════════════════\n");

            foreach (var cmd in _commands.Values.OrderBy(c => c.Name))
            {
                Console.WriteLine($"{cmd.Name,-20} - {cmd.Description}");
            }

            Console.WriteLine("\nДля детальної інформації: help <command>");
        }

        protected override string GetUsage()
        {
            return "help [command]";
        }
    }
}