using CounterStrikeSharp.API.Core;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс управления боксом.
/// </summary>
public interface IBoxingService
{
	/// <summary>
	/// Получить ринги.
	/// </summary>
	IEnumerable<IBoxingRing> GetRings();

	/// <summary>
	/// Закрывает и удаляет все ринги.
	/// </summary>
	void CloseAllRings();

	/// <summary>
	/// Включает бокс для всех Т игроков.
	/// </summary>
	void EnableBoxingForAllT();

	/// <summary>
	/// Включает бокс для игроков в списке.
	/// </summary>
	/// <param name="players">Участник.</param>
	void EnableBoxingForPlayers(IEnumerable<CCSPlayerController> players);

	/// <summary>
	/// Включает бокс до кол-ва смертей.
	/// </summary>
	void EnableDeathLimitedBoxingBetweenPlayers(IEnumerable<CCSPlayerController> players, uint deathsCount);
}
