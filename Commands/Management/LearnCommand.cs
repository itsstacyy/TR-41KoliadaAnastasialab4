using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для навчання гравця здібності
    /// </summary>
    public class LearnCommand : BaseCommand
    {
        private readonly IPlayerService _playerService;

        public override string Name => "learn";
        public override string Description => "Навчити гравця новій здібності";

        public LearnCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 2)
            {
                PrintError("Необхідно вказати ID гравця та ID здібності");
                ShowHelp();
                return;
            }

            if (!int.TryParse(args[0], out int playerId) || !int.TryParse(args[1], out int abilityId))
            {
                PrintError("ID повинні бути числами");
                return;
            }

            try
            {
                _playerService.LearnAbility(playerId, abilityId);
                PrintSuccess($"Гравець вивчив нову здібність!");
            }
            catch (Exception ex)
            {
                PrintError($"Помилка: {ex.Message}");
            }
        }

        protected override string GetUsage()
        {
            return "learn <player_id> <ability_id>";
        }
    }
}