using CounterStrikeSharp.API.Core;
using Jail.Contracts.Enums;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс доступа к рингу.
/// </summary>
public interface IBoxingRing
{
	/// <summary>
	/// Статус ринга.
	/// </summary>
	BoxingRingStatus RingStatus { get; }

	/// <summary>
	/// Возвращает всех участников.
	/// </summary>
	IEnumerable<CCSPlayerController> GetAllParticipants();

	/// <summary>
	/// Возвращает всех живых участников.
	/// </summary>
	IEnumerable<CCSPlayerController> GetAliveParticipants();

	/// <summary>
	/// Закрывает ринг.
	/// </summary>
	/// <remarks>
	/// Выполнять обязательно, если этот ринг больше не понадобится.
	/// </remarks>
	void CloseRing();

	/// <summary>
	/// Отключает ринг.
	/// </summary>
	/// <remarks>
	/// Если ринг больше не нужен, то используйте метод CloseRing, вместо этого метода.
	/// </remarks>
	void DisableRing();

	/// <summary>
	/// Выключает ринг.
	/// </summary>
	void EnableRing();
}
