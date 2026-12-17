using System;
using System.Runtime.InteropServices;

namespace Grpc.Net.Client.Internal;

internal static class Native
{
	internal enum NTSTATUS : uint
	{
		STATUS_SUCCESS = 0u
	}

	[StructLayout((LayoutKind)0, CharSet = CharSet.Unicode)]
	internal struct OSVERSIONINFOEX
	{
		public int OSVersionInfoSize;

		public int MajorVersion;

		public int MinorVersion;

		public int BuildNumber;

		public int PlatformId;

		public string CSDVersion;

		public ushort ServicePackMajor;

		public ushort ServicePackMinor;

		public short SuiteMask;

		public byte ProductType;

		public byte Reserved;
	}

	[PreserveSig]
	internal static extern NTSTATUS RtlGetVersion(ref OSVERSIONINFOEX versionInfo);

	[PreserveSig]
	private static extern int GetCurrentApplicationUserModelId(ref uint applicationUserModelIdLength, byte[] applicationUserModelId);

	internal static void DetectWindowsVersion(out Version version, out bool isWindowsServer)
	{
		version = null;
		isWindowsServer = default;
	}

	internal static bool IsUwp(string frameworkDescription, Version version)
	{
		return false;
	}
}
