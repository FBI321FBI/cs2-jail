namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейс управления последним желанием.
/// </summary>
public interface ILastRequestService
{
	/// <summary>
	/// Проверка условий для игрового дня.
	/// </summary>
	/// <returns></returns>
	bool CheckLastRequestCondition();
}
