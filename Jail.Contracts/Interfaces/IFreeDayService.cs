using CounterStrikeSharp.API.Core;
using Jail.Contracts.Models;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс сервиса упарвления модулем ФД.
/// </summary>
public interface IFreeDayService
{
	/// <summary>
	/// Метод имметирующий выдачу общего ФД для террористов.
	/// </summary>
	void SetGeneralFreeDayForT();

	/// <summary>
	/// Метод имметирующий отмены общего ФД для террористов.
	/// </summary>
	void CancelGeneralFreeDayForT();

	/// <summary>
	/// Метод имметирующий выдачу ФД игроку.
	/// </summary>
	void GiveFreeDayForPlayer(CCSPlayerController player);

	/// <summary>
	/// Метод имметирующий снятие с игрока ФД.
	/// </summary>
	/// <param name="player"></param>
	void TakeFreeDayFromPlayer(CCSPlayerController player);

	/// <summary>
	/// Возвращает модель игрока с ФД.
	/// </summary>
	FreeDayPlayerModel? GetFreeDayPlayerModelByPlayer(CCSPlayerController player);

	/// <summary>
	/// Возвращает всех игроков с ФД.
	/// </summary>
	/// <returns></returns>
	IEnumerable<FreeDayPlayerModel> GetFreeDayPlayersModels();

	/// <summary>
	/// Имеет ли игрок ФД.
	/// </summary>
	bool IsPlayerHasFreeDay(CCSPlayerController player);

	/// <summary>
	/// Является ли общий ФД для Т активным.
	/// </summary>
	bool IsGeneralTFreeDayActive();
}
