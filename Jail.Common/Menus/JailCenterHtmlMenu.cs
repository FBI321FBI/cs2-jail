using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;
using System.Text;

namespace Jail.Common.Menus;

public class JailCenterHtmlMenu : CenterHtmlMenu
{
	private readonly BasePlugin? _plugin;

	public Action<CCSPlayerController>? BackAction { get; set; }

	public string BackButtonText { get; set; } = "Back";

	public JailCenterHtmlMenu(string title, BasePlugin plugin) : base(title, plugin)
	{
		_plugin = plugin;
	}

	[Obsolete("Use the constructor that takes a BasePlugin")]
	public JailCenterHtmlMenu(string title) : base(title)
	{
	}

	public override void Open(CCSPlayerController player)
	{
		if (_plugin == null)
		{
			throw new InvalidOperationException("This method is unsupported with the CenterHtmlMenu constructor used. " +
												"Please provide a BasePlugin in the constructor.");
		}

		MenuManager.CloseActiveMenu(player);
		MenuManager.GetActiveMenus()[player.Handle] = new JailCenterHtmlMenuInstance(_plugin, player, this);
		MenuManager.GetActiveMenu(player)?.Display();
	}
}

internal class JailCenterHtmlMenuInstance : CenterHtmlMenuInstance, IMenuInstance
{
	private readonly JailCenterHtmlMenu _customMenu;
	public override int NumPerPage => 6;
	protected override int MenuItemsPerPage => NumPerPage;

	public JailCenterHtmlMenuInstance(BasePlugin plugin, CCSPlayerController player, JailCenterHtmlMenu menu) : base(plugin, player, menu)
	{
		_customMenu = menu;
	}

	public override void Display()
	{
		if (MenuManager.GetActiveMenu(Player) != this)
		{
			Reset();
			return;
		}

		if (Menu is not JailCenterHtmlMenu customMenu)
		{
			base.Display();
			return;
		}

		var builder = new StringBuilder();
		builder.Append($"<b><font color='{customMenu.TitleColor}'>{customMenu.Title}</font></b>");
		builder.AppendLine("<br>");

		var keyOffset = 1;

		for (var i = CurrentOffset; i < Math.Min(CurrentOffset + MenuItemsPerPage, customMenu.MenuOptions.Count); i++)
		{
			var option = customMenu.MenuOptions[i];
			string color = option.Disabled ? customMenu.DisabledColor : customMenu.EnabledColor;
			builder.Append($"<font color='{color}'>!{keyOffset++}</font> {option.Text}");
			builder.AppendLine("<br>");
		}

		var controlButtons = new List<string>();

		if (Page > 0)
		{
			controlButtons.Add($"<font color='{customMenu.PrevPageColor}'>!7</font> &#60;- {Application.Localizer["menu.button.previous"]}");
		}
		else if (customMenu.BackAction != null)
		{
			string backText = !string.IsNullOrEmpty(customMenu.BackButtonText) ? customMenu.BackButtonText : Application.Localizer["menu.button.previous"];
			controlButtons.Add($"<font color='{customMenu.PrevPageColor}'>!7</font> &#60;- {backText}");
		}

		if (HasNextButton)
		{
			controlButtons.Add($"<font color='{customMenu.NextPageColor}'>!8</font> -> {Application.Localizer["menu.button.next"]}");
		}

		if (customMenu.ExitButton)
		{
			controlButtons.Add($"<font color='{customMenu.CloseColor}'>!9</font> -> {Application.Localizer["menu.button.close"]}");
		}

		if (controlButtons.Count > 0)
		{
			builder.Append(string.Join(" | ", controlButtons));
		}

		var currentPageText = builder.ToString();
		Player.PrintToCenterHtml(currentPageText);
	}

	void IMenuInstance.OnKeyPress(CCSPlayerController player, int key)
	{
		if (player.Handle != Player.Handle) return;

		if (key == 7 && Page == 0 && _customMenu.BackAction != null)
		{
			_customMenu.BackAction(Player);
			return;
		}

		base.OnKeyPress(player, key);
	}
}
