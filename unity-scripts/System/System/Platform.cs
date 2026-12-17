using System.Runtime.InteropServices;

namespace System;

internal static class Platform
{
	private static bool checkedOS;

	private static bool isMacOS;

	private static bool isAix;

	private static bool isIBMi;

	private static bool isFreeBSD;

	private static bool isOpenBSD;

	public static bool IsMacOS => false;

	public static bool IsFreeBSD => false;

	public static bool IsOpenBSD => false;

	public static bool IsIBMi => false;

	public static bool IsAix => false;

	[PreserveSig]
	private static extern int uname(IntPtr buf);

	private static void CheckOS()
	{
	}
}
