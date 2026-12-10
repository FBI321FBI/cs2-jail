using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Представляет интерфейся сервиса для взаимодействия с меню КМД.
/// </summary>
public interface IWardenMenuService
{
	/// <summary>
	/// Закрывает меню КМД игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void CloseWardenMenu(CCSPlayerController player);

	/// <summary>
	/// Отображает меню КМД игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void ShowWardenMenu(CCSPlayerController player);

	/// <summary>
	/// Добавляет пункт в меню КМД.
	/// </summary>
	void AddWardenMenuOption(string uniqueName, ChatMenuOption option);

	/// <summary>
	/// Добавляет пункт в меню КМД.
	/// </summary>
	void AddWardenMenuOption(string uniqueName, Func<ChatMenuOption> option);

	/// <summary>
	/// Удаляет пункт в меню по уникальному названию опции.
	/// </summary>
	/// <param name="uniqueName"></param>
	void RemoveWardenMenuOptionByUniqueName(string uniqueName);

	/// <summary>
	/// Получить пункт в меню по уникальному названию опции.
	/// </summary>
	/// <param name="uniqueName"></param>
	/// <returns>Пункт в варден-меню</returns>
	ChatMenuOption GetChatMenuOptionByUniqueName(string uniqueName);

	/// <summary>
	/// Возвращает уникальные имена пунктов в меню КМД.
	/// </summary>
	string[] GetUniqueNamesMenuPoints();
}
