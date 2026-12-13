namespace Jail.Contracts.Commands;

public class WardenCommands
{
	/// <summary>
	/// Встать на пост КМД.
	/// </summary>
	public const string WARDEN_COMMAND_COMMAND_NAME = "css_w";

	/// <summary>
	/// Вызывает меню надзирателя.
	/// </summary>
	public const string SHOW_WARDEN_MENU_COMMAND_NAME = "css_w_showwardenmenu";

	/// <summary>
	/// Передача поста КМД.
	/// </summary>
	public const string SUBMIT_POST_COMMAND_NAME = "css_w_submitpost";

	/// <summary>
	/// Продление раунда.
	/// </summary>
	public const string EXTEND_ROUND_COMMAND_NAME = "css_w_extendround";
}
