namespace System.Diagnostics;

[ComVisible(True)]
public sealed class Debugger
{
	public static readonly string DefaultCategory; //Field offset: 0x0

	public static bool IsAttached
	{
		 get { } //Length: 76
	}

	private static Debugger() { }

	public static void Break() { }

	public static bool get_IsAttached() { }

	private static bool IsAttached_internal() { }

	public static void NotifyOfCrossThreadDependency() { }

}

