using System.Runtime.InteropServices;

namespace System.Diagnostics;

[ComVisible(true)]
public sealed class Debugger
{
	public static readonly string DefaultCategory;

	public static bool IsAttached => false;

	private static bool IsAttached_internal()
	{
		return false;
	}

	public static void Break()
	{
	}

	public static void NotifyOfCrossThreadDependency()
	{
	}
}
