namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс сервиса распрыжки.
/// </summary>
public interface IBhopService
{
	/// <summary>
	/// Возвращает флаг включения распрыжки.
	/// </summary>
	/// <returns>true, если включена и false, если не включена.</returns>
	bool IsBhopEnabled();

	/// <summary>
	/// Включает распрыжку.
	/// </summary>
	void EnableBhop();

	/// <summary>
	/// Отключает распрыжку.
	/// </summary>
	void DisableBhop();
}
