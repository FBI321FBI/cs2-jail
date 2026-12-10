using CounterStrikeSharp.API.Core;

namespace Jail.Contracts.Interfaces;

/// <summary>
/// Интерфейс взаимодействия с возможностями плагина Warden.
/// </summary>
public interface IWardenService
{
	/// <summary>
	/// Возвращает имя КМД, если он есть, иначе возвращает строку "КМД".
	/// </summary>
	/// <returns></returns>
	string GetWardenNameOrKmdString();

	/// <summary>
	/// Является ли игрок КМД.
	/// </summary>
	/// <param name="player">Игрок.</param>
	/// <returns>true, если игрок надзиратель и false, если нет.</returns>
	bool IsPlayerWarden(CCSPlayerController player);

	/// <summary>
	/// Устанавливает игрока на роль КМД.
	/// </summary>
	/// <remarks>Не имитирует назначения игрока на пост КМД.</remarks>
	/// <param name="player">Игрок.</param>
	void SetWardenAndGiveRole(CCSPlayerController player);

	/// <summary>
	/// Удаляет текущего КМД с роли КМД и устанавливает значение null.
	/// </summary>
	/// <remarks>Не имитирует снятие с поста.</remarks>
	void RemoveCurrentWardenRoleAndSetNull();

	/// <summary>
	/// Занят ли пост КМД.
	/// </summary>
	/// <returns>true, если занят и false, если нет.</returns>
	bool IsWardenExist();

	/// <summary>
	/// Возвращает текущего КМД.
	/// </summary>
	CCSPlayerController? GetWarden();

	/// <summary>
	/// Устанавливает скин КМД игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void SetWardenSkin(CCSPlayerController player);

	/// <summary>
	/// Снимает скин КМД игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void RemoveWardenSkin(CCSPlayerController player);

	/// <summary>
	/// Метод имитирующий снятие с поста КМД.
	/// </summary>
	/// <remarks>
	/// Снятие с поста, закрытие меню КМД и т.п.
	/// </remarks>
	void LeavePost();

	/// <summary>
	/// Метод имитирующий смерть КМД.
	/// </summary>
	/// <remarks>
	/// Снятие с поста, закрытие меню КМД и т.п.
	/// </remarks>
	void WardenDeath();

	/// <summary>
	/// Передача поста КМД другому игроку.
	/// </summary>
	/// <param name="player">Игрок.</param>
	void SubmitPost(CCSPlayerController player);

	/// <summary>
	/// Метод иммитирующий становления игрока на пост КМД.
	/// </summary>
	/// <param name="player"></param>
	void TakePost(CCSPlayerController player);

	/// <summary>
	/// Отключает взятие поста.
	/// </summary>
	void DisableTakingPost();

	/// <summary>
	/// Включает взятие поста.
	/// </summary>
	void EnableTakingPost();

	/// <summary>
	/// Разрешено ли брать пост.
	/// </summary>
	bool IsTakingPostAllowed();
}
