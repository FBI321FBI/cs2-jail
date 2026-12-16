using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;
using Jail.Common.Models;

namespace Jail.Common.Extensions;

/// <summary>
/// Представляет расширения для <see cref="CCSPlayerController"/>
/// </summary>
public static class CCSPlayerControllerExtensions
{
	/// <summary>
	/// Выполняет <see cref="CssCommand"/> в формате say.
	/// </summary>
	/// <param name="controller"><see cref="CCSPlayerController"/>.</param>
	/// <param name="command"><see cref="CssCommand"/>.</param>
	public static void ExecuteClientCommandFromServer(this CCSPlayerController player, CssCommand command)
	{
		player.ExecuteClientCommandFromServer(command.SayCommand);
	}

	/// <summary>
	/// Проверка на активное меню у игрока.
	/// </summary>
	/// <typeparam name="T">Меню.</typeparam>
	/// <returns>true, если меню активно и false, если нет.</returns>
	public static bool IsActiveMenu<T>(this CCSPlayerController player)
	{
		var activeMenu = MenuManager.GetActiveMenu(player);
		var baseMenuInstance = activeMenu as BaseMenuInstance;
		if (baseMenuInstance?.Menu is T)
		{
			return true;
		}

		return false;
	}

	/// <summary>
	/// Очистить всё оружие, кроме ножа.
	/// </summary>
	/// <param name="player">Игрок.</param>
	public static void StripAllExceptKnife(this CCSPlayerController player)
	{
		if (!player.IsValid || !player.PawnIsAlive)
			return;

		var pawn = player.PlayerPawn.Value;
		var weaponServices = pawn?.WeaponServices;
		if (weaponServices is null)
			return;

		foreach (var weaponHandle in weaponServices.MyWeapons)
		{
			var weapon = weaponHandle.Value;
			if (weapon is null || !weapon.IsValid)
				continue;

			if (weapon.DesignerName.Contains("knife", StringComparison.OrdinalIgnoreCase) ||
				weapon.DesignerName.Contains("bayonet", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			weapon.Remove();
		}

		player.ExecuteClientCommand("slot3");
	}

	/// <summary>
	/// Вылечить до максимального здоровья.
	/// </summary>
	/// <param name="player">Игрок.</param>
	public static void HealToMaxHealth(this CCSPlayerController player)
	{
		if (!player.IsValid || !player.PawnIsAlive)
			return;

		var pawn = player.PlayerPawn.Value;
		if (pawn is null || !pawn.IsValid)
			return;

		var maxHealth = pawn.MaxHealth > 0 ? pawn.MaxHealth : 100;

		pawn.Health = maxHealth;
		Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
	}
}
