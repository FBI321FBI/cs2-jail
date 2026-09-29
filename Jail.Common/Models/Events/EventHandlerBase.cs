using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Events;

namespace Jail.Common.Models.Events;

/// <summary>
/// Представляет базовый класс для обработчика события.
/// </summary>
public abstract class EventHandlerBase<T> where T : GameEvent
{
	#region Data
	#region Context
	/// <summary>
	/// Представляет контекст дополнительного действия.
	/// </summary>
	/// <param name="OriginalAction">Действие.</param>
	/// <param name="HookMode"><see cref="HookMode"/>.</param>
	private record AdditionalActionContext(
		Action<T, GameEventInfo> OriginalAction,
		Action<T, GameEventInfo> WrappedAction,
		HookMode HookMode);
	#endregion

	private Dictionary<Guid, AdditionalActionContext> _actions;
	private readonly object _lock = new();
	#endregion

	protected EventHandlerBase()
	{
		_actions = new();
	}

	/// <summary>
	/// Метод выполнения обработчика.
	/// </summary>
	/// <param name="event">Событие.</param>
	/// <param name="info"><see cref="GameEventInfo"/>.</param>
	public void Execute(T @event, GameEventInfo info)
	{
		List<AdditionalActionContext> actionsSnapshot;

		lock (_lock)
		{
			actionsSnapshot = _actions.Values.ToList();
		}

		foreach (var actionPre in actionsSnapshot.Where(x => x.HookMode == HookMode.Pre))
		{
			actionPre.WrappedAction(@event, info);
		}

		Handle(@event, info);

		foreach (var actionPost in actionsSnapshot.Where(x => x.HookMode == HookMode.Post))
		{
			actionPost.WrappedAction(@event, info);
		}
	}

	/// <summary>
	/// Добавляет дополнительное действие для события.
	/// </summary>
	/// <param name="action">Действие.</param>
	/// <param name="conditionDelete">Условие для удаления из доп. действий.</param>
	/// <param name="actionMode">Когда будет вызвано действие. По стандарту после основного обработчика.</param>
	/// <param name="conditionDeleteMode">Когда будет вызвана проверка на удаления действия.
	/// По стандарту после основного обработчика.</param>
	public void AddAdditionalEventAction(
		Action<T, GameEventInfo> action, 
		Func<bool> conditionDelete, 
		HookMode actionMode = HookMode.Post,
		HookMode conditionDeleteMode = HookMode.Post)
	{
		var id = Guid.NewGuid();

		Action<T, GameEventInfo> actionWrap = (@event, info) =>
		{
			if (conditionDeleteMode == HookMode.Pre)
			{
				if (conditionDelete())
				{
					RemoveActionById(id);
				}
				else
				{
					action(@event, info);
				}
			}
			else
			{
				action(@event, info);
				if (conditionDelete())
				{
					RemoveActionById(id);
				}
			}
		};

		var actionContext = new AdditionalActionContext(action, actionWrap, actionMode);

		lock (_lock)
		{
			_actions.Add(id, actionContext);
		}
	}

	/// <summary>
	/// Удаление дополнительного действия для события.
	/// </summary>
	/// <param name="action">Действие.</param>
	public void RemoveAdditionalEventAction(Action<T, GameEventInfo> action)
	{
		lock (_lock)
		{
			var targetPair = _actions.FirstOrDefault(x => x.Value.OriginalAction == action);
			if (!targetPair.Key.Equals(Guid.Empty))
			{
				_actions.Remove(targetPair.Key);
			}
		}
	}

	private void RemoveActionById(Guid id)
	{
		lock (_lock)
		{
			_actions.Remove(id);
		}
	}

	/// <summary>
	/// Обработка события.
	/// </summary>
	/// <param name="event">Событие.</param>
	/// <param name="info"><see cref="GameEventInfo"/>.</param>
	protected abstract void Handle(T @event, GameEventInfo info);
}
