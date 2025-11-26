using StarWarsSystem.Service.Views;

namespace StarWarsSystem.Service.Base
{
    public interface IPlayerService
    {
        PlayerDto? GetPlayerById(int id);
        PlayerDto? GetPlayerByName(string name);
        IEnumerable<PlayerDto> GetAllPlayers();
        IEnumerable<PlayerDto> GetPlayersByAccountType(string accountType);
        IEnumerable<PlayerDto> GetTopPlayers(int count);
        PlayerDto CreatePlayer(CreatePlayerDto dto);
        void EquipItem(int playerId, int equipmentId);
        void LearnAbility(int playerId, int abilityId);
    }
}