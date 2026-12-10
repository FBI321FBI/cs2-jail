namespace Jail.Contracts.Interfaces;

public interface INoBlockService
{
	/// <summary>
	/// Включает столкновения между игроками.
	/// </summary>
	/// <param name="delay">Задержка для расхода игроков.</param>
	public void EnableNoBlock(int delay);

	/// <summary>
	/// Отключает столкновения между игроками.
	/// </summary>
	public void DisableNoBlock();
}
