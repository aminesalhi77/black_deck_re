namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class Service
{
	private static IConsoleService _consoleService; //Field offset: 0x0
	private static IDebugPanelService _debugPanelService; //Field offset: 0x8
	private static IDebugTriggerService _debugTriggerService; //Field offset: 0x10
	private static IPinnedUIService _pinnedUiService; //Field offset: 0x18
	private static IDebugCameraService _debugCameraService; //Field offset: 0x20
	private static IOptionsService _optionsService; //Field offset: 0x28
	private static IDockConsoleService _dockConsoleService; //Field offset: 0x30

	public static IConsoleService Console
	{
		 get { } //Length: 180
	}

	public static IDebugCameraService DebugCamera
	{
		 get { } //Length: 176
	}

	public static IDockConsoleService DockConsole
	{
		 get { } //Length: 176
	}

	public static IOptionsService Options
	{
		 get { } //Length: 176
	}

	public static IDebugPanelService Panel
	{
		 get { } //Length: 176
	}

	public static IPinnedUIService PinnedUI
	{
		 get { } //Length: 176
	}

	public static IDebugTriggerService Trigger
	{
		 get { } //Length: 176
	}

	public static IConsoleService get_Console() { }

	public static IDebugCameraService get_DebugCamera() { }

	public static IDockConsoleService get_DockConsole() { }

	public static IOptionsService get_Options() { }

	public static IDebugPanelService get_Panel() { }

	public static IPinnedUIService get_PinnedUI() { }

	public static IDebugTriggerService get_Trigger() { }

}

