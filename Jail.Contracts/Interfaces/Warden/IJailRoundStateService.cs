using Jail.Contracts.Enums;

namespace Jail.Contracts.Interfaces.Warden;

/// <summary>
/// Интерфейс сервиса управления состояния Jail раунда.
/// </summary>
public interface IJailRoundStateService
{
	JailRoundMode CurrentMode { get; }

	void SetCurrentMode(JailRoundMode mode);
}
