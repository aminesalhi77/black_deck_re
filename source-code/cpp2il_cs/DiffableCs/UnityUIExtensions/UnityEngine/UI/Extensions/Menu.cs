namespace UnityEngine.UI.Extensions;

public abstract class Menu : MonoBehaviour
{
	[Tooltip("Destroy the Game Object when menu is closed (reduces memory usage)")]
	public bool DestroyWhenClosed; //Field offset: 0x20
	[Tooltip("Disable menus that are under this one in the stack")]
	public bool DisableMenusUnderneath; //Field offset: 0x21

	protected Menu() { }

	public abstract void OnBackPressed() { }

}

