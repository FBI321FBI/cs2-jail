using System.Collections.Concurrent;
using System.Drawing;
using CounterStrikeSharp.API.Core;

namespace Jail.Contracts.Interfaces;

public interface IColoringService
{
	/// <summary>
	/// Устанавливает цвет игроку и добавляет его к окрашенным.
	/// </summary>
	/// <param name="player">Игрок.</param>
	/// <param name="color">Цвет.</param>
	void SetColorForPlayer(CCSPlayerController player, Color color);

	/// <summary>
	/// Устанавливает допустимый рандомный цвет игроку и добавляет его к окрашенным.
	/// </summary>
	/// <param name="player"></param>
	void SetRandomColorForPlayer(CCSPlayerController player);

	/// <summary>
	/// Удаляет стандартный цвет окрашенному игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void SetDefaultColorForColoringPlayer(CCSPlayerController player);

	/// <summary>
	/// Устанавливает стандартный цвет всем окрашенным игрокам.
	/// </summary>
	void SetDefaultColorForAllColoringPlayers();

	/// <summary>
	/// Являится ли игрок окрашенным.
	/// </summary>
	/// <param name="player">Игрок.</param>
	bool IsPlayerColoring(CCSPlayerController player);

	/// <summary>
	/// Возвращает названия доступных цветов для рандома. 
	/// </summary>
	string[] GetAvailableRandomColorNames();

	/// <summary>
	/// Возвращает названия доступных цветов. 
	/// </summary>
	string[] GetAvailableColorNames();

	/// <summary>
	/// Возвращает всех окрашенных игроков.
	/// </summary>
	ConcurrentDictionary<CCSPlayerController, Color> GetAllColoringPlayers();
}
