using StarWarsSystem.Commands.Base;
using StarWarsSystem.Service.Base;

namespace StarWarsSystem.Commands
{
    /// <summary>
    /// Команда для екіпірування гравця
    /// </summary>
    public class EquipCommand : BaseCommand
    {
        private readonly IPlayerService _playerService;

        public override string Name => "equip";
        public override string Description => "Надати екіпірування гравцю";

        public EquipCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public override void Execute(string[] args)
        {
            if (args.Length < 2)
            {
                PrintError("Необхідно вказати ID гравця та ID екіпірування");
                ShowHelp();
                return;
            }

            if (!int.TryParse(args[0], out int playerId) || !int.TryParse(args[1], out int equipId))
            {
                PrintError("ID повинні бути числами");
                return;
            }

            try
            {
                _playerService.EquipItem(playerId, equipId);
                PrintSuccess($"Екіпірування додано гравцю!");
            }
            catch (Exception ex)
            {
                PrintError($"Помилка: {ex.Message}");
            }
        }

        protected override string GetUsage()
        {
            return "equip <player_id> <equipment_id>";
        }
    }
}