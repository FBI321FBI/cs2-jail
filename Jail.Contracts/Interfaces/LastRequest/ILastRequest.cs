using CounterStrikeSharp.API.Core;
using Jail.Contracts.Enums.LastRequest;

namespace Jail.Contracts.Interfaces;

public interface ILastRequest
{
	/// <summary>
	/// Название последнего желания.
	/// </summary>
	string Name { get; }

	/// <summary>
	/// Событие о завершении последнего желания.
	/// </summary>
	event Action<ILastRequest>? Completed;

	/// <summary>
	/// Статус LR.
	/// </summary>
	LastRequestStatus Status { get; }

	/// <summary>
	/// Старт последнего желания.
	/// </summary>
	/// <param name="prisoner">Заключённый.</param>
	/// <param name="guard">Охранник.</param>
	void Start(CCSPlayerController prisoner, CCSPlayerController guard);

	/// <summary>
	/// Закончить последнее желание.
	/// </summary>
	void Finish();
}
