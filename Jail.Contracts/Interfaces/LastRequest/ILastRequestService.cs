using CounterStrikeSharp.API.Core;
using Jail.Contracts.Enums.LastRequest;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс управления последним желанием.
/// </summary>
public interface ILastRequestService
{
	/// <summary>
	/// Начать последнее желание.
	/// </summary>
	/// <param name="prisoner">Заключённый.</param>
	/// <param name="guard">Охранник.</param>
	/// <param name="lastRequestType">Последнее желание.</param>
	ILastRequest StartLastRequest(
		CCSPlayerController prisoner,
		CCSPlayerController guard,
		LastRequestType lastRequestType);

	/// <summary>
	/// Остановить все LR.
	/// </summary>
	void FinishAll();

	/// <summary>
	/// Проверка условий для игрового дня.
	/// </summary>
	/// <returns>true, если условия положительные, false иначе.</returns>
	bool CanActivateLastRequest();

	bool TryActivateLastRequest();
}
