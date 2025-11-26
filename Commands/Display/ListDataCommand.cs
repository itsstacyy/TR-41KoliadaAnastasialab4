using StarWarsSystem.Commands.Base;
using StarWarsSystem.Data;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для відображення різних даних з БД
    /// </summary>
    public class ListDataCommand : BaseCommand
    {
        private readonly StarWarsDbContext _context;

        public override string Name => "list";
        public override string Description => "Показати списки даних (planets, equipment, abilities)";

        public ListDataCommand(StarWarsDbContext context)
        {
            _context = context;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 1)
            {
                PrintError("Необхідно вказати тип даних");
                ShowHelp();
                return;
            }

            switch (args[0].ToLower())
            {
                case "planets":
                    ListPlanets();
                    break;
                case "equipment":
                    ListEquipment();
                    break;
                case "abilities":
                    ListAbilities();
                    break;
                case "factions":
                    ListFactions();
                    break;
                default:
                    PrintError($"Невідомий тип даних: {args[0]}");
                    ShowHelp();
                    break;
            }
        }

        private void ListPlanets()
        {
            Console.WriteLine("\nПЛАНЕТИ:");
            Console.WriteLine(new string('─', 70));
            foreach (var planet in _context.Planets)
            {
                Console.WriteLine($"[{planet.Id}] {planet.Name} - {planet.Environment} (Складність: {planet.DifficultyLevel})");
                Console.WriteLine($"    {planet.Description}");
            }
        }

        private void ListEquipment()
        {
            Console.WriteLine("\nЕКІПІРУВАННЯ:");
            Console.WriteLine(new string('─', 70));
            foreach (var item in _context.Equipment)
            {
                Console.WriteLine($"[{item.Id}] {item.Name} ({item.Type}) - Сила: {item.Power}, Рівень: {item.RequiredLevel}");
            }
        }

        private void ListAbilities()
        {
            Console.WriteLine("\nЗДІБНОСТІ:");
            Console.WriteLine(new string('─', 70));
            foreach (var ability in _context.Abilities)
            {
                Console.WriteLine($"[{ability.Id}] {ability.Name} - Шкода: {ability.Damage}, Мана: {ability.ManaCost}");
                Console.WriteLine($"    {ability.Description}");
            }
        }

        private void ListFactions()
        {
            Console.WriteLine("\nФРАКЦІЇ:");
            Console.WriteLine(new string('─', 70));
            foreach (var faction in _context.AccountTypes)
            {
                Console.WriteLine($"[{faction.Id}] {faction.Name}");
                Console.WriteLine($"    {faction.Description}");
                Console.WriteLine($"    Бонус атаки: +{faction.AttackBonus}, Бонус захисту: +{faction.DefenseBonus}");
            }
        }

        protected override string GetUsage()
        {
            return "list <type>";
        }

        protected override void ShowExamples()
        {
            Console.WriteLine("\nДоступні типи: planets, equipment, abilities, factions");
            Console.WriteLine("\nПриклади:");
            Console.WriteLine("  list planets");
            Console.WriteLine("  list equipment");
        }
    }
}