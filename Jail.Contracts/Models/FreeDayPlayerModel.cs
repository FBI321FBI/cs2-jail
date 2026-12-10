using CounterStrikeSharp.API.Core;

namespace Jail.Contracts.Models;

/// <summary>
/// Представляет модель игрока с ФД.
/// </summary>
public class FreeDayPlayerModel
{
	public CCSPlayerController Player
	{
		get;
		set;
	} = null!;
}
